using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using Resend;
using Rotativa.AspNetCore;
using SamsungV1.Data;
using Sistema.AccesoDatos.Data.Repository.IRepository;
using Sistema.Models;
using Sistema.Models.ViewModels;
using System.Text.Json;
using VentaModel = Sistema.Models.Venta;

namespace SamsungV1.Areas.Venta.Controllers
{
    [Area("Venta")]
    [Authorize(Roles = "Admin, Venta")]
    public class VentasController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IContenedorTrabajo _contenedorTrabajo;
        private readonly ApplicationDbContext _context;
        private readonly IResend _resend;
        private readonly IConfiguration _configuration;

        public VentasController(
            IContenedorTrabajo contenedorTrabajo,
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IResend resend,
            IConfiguration configuration)
        {
            _contenedorTrabajo = contenedorTrabajo;
            _context = context;
            _userManager = userManager;
            _resend = resend;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction(nameof(Create));
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var usuario = await _userManager.GetUserAsync(User);

            //  tipos de movimiento
            var tiposMovimiento = _contenedorTrabajo.TipoMovimientoI.GetListaTiposMovimiento();
            var tiposSalida = tiposMovimiento.Where(t => t.Text.ToLower().Contains("venta") || t.Text.ToLower().Contains("venta")).ToList();

            VentaVM ventaVM = new VentaVM()
            {
                Venta = new VentaModel(),
                ClientesLista = _contenedorTrabajo.Cliente.GetAllClientes(),
                MetodosPagoLista = _contenedorTrabajo.MetodosPago.GetAllMetodosPago(),
                ListaTiposMovimiento = tiposSalida, 
                Clientes = _contenedorTrabajo.Cliente.GetAll(),
                Productos = _contenedorTrabajo.Producto.GetAll(
                            //filter: p => p.estado == "activo",
                        includeProperties: "Categoria")
            };

            ventaVM.Venta.Fecha = DateTime.Now.ToString();

            if (usuario != null)
            {
                ventaVM.Venta.Id_usuario = usuario.Id;
            }

            return View(ventaVM);
        }
        //lo de la factura  para mandar 
        public async Task<IActionResult> SendF(int id)
        {
            try
            {
                // Obtener factura
                var factura = _context.Facturas.Find(id);
                if (factura == null)
                    return NotFound();

                var venta = _context.Ventas.FirstOrDefault(v => v.Id_venta == factura.Id_venta);
                var cliente = _context.Cliente.FirstOrDefault(c => c.Id_cliente == factura.Id_cliente);
                var usuario = _context.ApplicationUsers.FirstOrDefault(u => u.Id == factura.Id_usuario);

                //detalles de productos
                var detalles = (from detalle in _context.DetallesVenta
                                join producto in _context.Producto on detalle.Id_producto equals producto.id_producto
                                where detalle.Id_venta == factura.Id_venta
                                select new
                                {
                                    Producto = producto.nombre,
                                    Cantidad = detalle.Cantidad,
                                    PrecioUnitario = detalle.Precio_unitario,
                                    Subtotal = detalle.Cantidad * detalle.Precio_unitario
                                }).ToList();

                // Crear modelo vista
                var model = new
                {
                    Numero = factura.Numero,
                    FechaEmision = factura.Fecha_emision.ToString(),
                    Cliente = cliente?.nombre ?? "Sin cliente",
                    Usuario = usuario?.UserName ?? "Sin usuario",
                    Total = venta?.Total ?? 0,
                    Detalles = detalles
                };


                var htmlCorreo = $@"
        <html>
            <body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; color: #333;'>
                <div style='text-align: center; margin-bottom: 20px;'>
                    <h1 style='color: #1a73e8;'>Samsung Store</h1>
                    <div style='border-top: 1px solid #eee; border-bottom: 1px solid #eee; padding: 10px;'>
                        <h2>Factura #{model.Numero}</h2>
                    </div>
                </div>
        
                <div style='margin-bottom: 20px;'>
                    <table style='width: 100%; border-spacing: 0; font-size: 14px;'>
                        <tr>
                            <td><strong>Fecha:</strong></td>
                            <td>{model.FechaEmision}</td>
                        </tr>
                        <tr>
                            <td><strong>Cliente:</strong></td>
                            <td>{model.Cliente}</td>
                        </tr>
                        <tr>
                            <td><strong>Vendedor:</strong></td>
                            <td>{model.Usuario}</td>
                        </tr>
                    </table>
                </div>
        
                <table style='width: 100%; border-collapse: collapse; font-size: 14px;'>
                    <tr style='background-color: #f5f5f5;'>
                        <th style='padding: 8px; text-align: left;'>Producto</th>
                        <th style='padding: 8px; text-align: center;'>Cant.</th>
                        <th style='padding: 8px; text-align: right;'>Precio</th>
                        <th style='padding: 8px; text-align: right;'>Subtotal</th>
                    </tr>";

                foreach (var item in model.Detalles)
                {
                    htmlCorreo += $@"
                    <tr style='border-bottom: 1px solid #eee;'>
                        <td style='padding: 8px;'>{item.Producto}</td>
                        <td style='padding: 8px; text-align: center;'>{item.Cantidad}</td>
                        <td style='padding: 8px; text-align: right;'>${string.Format("{0:0.00}", item.PrecioUnitario)}</td>
                        <td style='padding: 8px; text-align: right;'>${string.Format("{0:0.00}", item.Subtotal)}</td>
                    </tr>";
                }

                htmlCorreo += $@"
                </table>
        
                <div style='text-align: right; margin-top: 20px;'>
                    <strong style='font-size: 16px;'>Total: ${string.Format("{0:0.00}", model.Total)}</strong>
                </div>
        
                <div style='margin-top: 30px; color: #666; font-size: 13px;'>
                    <p>Gracias por su compra en Samsung Store.</p>
                    <p>Para cualquier consulta, contáctenos al (503) 2222-3333.</p>
                </div>
        
                <div style='text-align: center; margin-top: 30px; font-size: 12px; color: #999;'>
                    <p>Samsung Store &copy; 2025</p>
                </div>
            </body>
        </html>";



                var message = new EmailMessage();
                message.From = "Samsung Store <onboarding@resend.dev>";
                message.To.Add(_configuration["Email:Destinatario"] ?? throw new InvalidOperationException("Email destinatario no configurado."));
                message.Subject = "Factura electrónica - Samsung Store";
                message.HtmlBody = htmlCorreo;
                await _resend.EmailSendAsync(message);



                return new ViewAsPdf("~/Views/Shared/_FacturaPDF.cshtml", model)
                {
                    FileName = $"Factura_{factura.Numero}.pdf",
                    PageSize = Rotativa.AspNetCore.Options.Size.A4,
                    PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                    PageMargins = { Left = 10, Right = 10, Top = 10, Bottom = 10 }
                };
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al generar PDF: {ex.Message}");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VentaVM ventaVM)
        {
            if (!ModelState.IsValid)
            {
                RecargarListas(ventaVM);
                return View(ventaVM);
            }

            // Validar tipo de movimiento
            if (ventaVM.IdTipoMovimientoSeleccionado <= 0)
            {
                ModelState.AddModelError("IdTipoMovimientoSeleccionado", "Debe seleccionar un tipo de movimiento para la salida de inventario");
                RecargarListas(ventaVM);
                return View(ventaVM);
            }

            // estado
            var tipoMovimiento = _contenedorTrabajo.TipoMovimientoI.Get(ventaVM.IdTipoMovimientoSeleccionado);
            if (tipoMovimiento == null || tipoMovimiento.estado != "activo")
            {
                ModelState.AddModelError("IdTipoMovimientoSeleccionado", "El tipo de movimiento seleccionado no es válido o está inactivo");
                RecargarListas(ventaVM);
                return View(ventaVM);
            }

            // productos seleccionados
            if (ventaVM.ProductosSeleccionados == null || ventaVM.ProductosSeleccionados.Count == 0)
            {
                ModelState.AddModelError("", "Debe seleccionar al menos un producto para crear la venta");
                RecargarListas(ventaVM);
                return View(ventaVM);
            }

            //  cliente
            if (ventaVM.Venta.Id_cliente <= 0)
            {
                ModelState.AddModelError("Venta.Id_cliente", "Debe seleccionar un cliente");
                RecargarListas(ventaVM);
                return View(ventaVM);
            }

            try
            {
                
                var usuarioActual = await _userManager.GetUserAsync(User);
                if (usuarioActual == null)
                {
                    ModelState.AddModelError("", "No se pudo obtener el usuario actual");
                    RecargarListas(ventaVM);
                    return View(ventaVM);
                }

               
                ventaVM.Venta.Id_usuario = usuarioActual.Id;
                ventaVM.Venta.Fecha = DateTime.Now.ToString();

                using (var transaction = _context.Database.BeginTransaction())
                {
                    try
                    {
                        //  Guardar la venta
                        _contenedorTrabajo.Venta.Add(ventaVM.Venta);
                        _contenedorTrabajo.save();
                        int idVenta = ventaVM.Venta.Id_venta;

                        // 
                        foreach (var detalle in ventaVM.ProductosSeleccionados)
                        {
                            var producto = _contenedorTrabajo.Producto.Get(detalle.Id);

                            if (producto == null)
                            {
                                ModelState.AddModelError("", $"El producto con ID {detalle.Id} no existe.");
                                RecargarListas(ventaVM);
                                return View(ventaVM);
                            }

                           
                            if (producto.estado != "activo")
                            {
                                ModelState.AddModelError("", $"El producto '{producto.nombre}' no está activo y no puede ser vendido.");
                                RecargarListas(ventaVM);
                                return View(ventaVM);
                            }
                            var detalleVenta = new DetalleVenta
                            {
                                Id_venta = idVenta,
                                Id_producto = detalle.Id,
                                Cantidad = detalle.Cantidad,
                                Precio_unitario = detalle.Precio
                            };

                            _contenedorTrabajo.DetalleVenta.Add(detalleVenta);

                            // 
                            var inventario = _contenedorTrabajo.InventarioActual.GetFirstOrderDefault(
                                filter: i => i.id_producto == detalle.Id
                            );

                            if (inventario == null)
                            {
                                throw new Exception($"No se encontró inventario para el producto: {detalle.Nombre}");
                            }

                            if (inventario.cantidad_disponible < detalle.Cantidad)
                            {
                                throw new Exception($"Stock insuficiente para el producto: {detalle.Nombre}. Stock actual: {inventario.cantidad_disponible}");
                            }

                            // Reducir inventario
                            inventario.cantidad_disponible -= detalle.Cantidad;
                            inventario.ultima_actualizacion = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            _contenedorTrabajo.InventarioActual.Update(inventario);

                            var movimiento = new MovimientoInventario
                            {
                                id_producto = detalle.Id,
                                cantidad = detalle.Cantidad,
                                id_tipo_movimiento = ventaVM.IdTipoMovimientoSeleccionado,
                                fecha_movimiento = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                motivo = $"Venta #{idVenta}",
                                id_usuario = usuarioActual.Id
                            };

                            _contenedorTrabajo.MovimientoInventario.Add(movimiento);
                        }

                        var numeroFactura = GenerarNumeroFacturaAleatorio();
                        var factura = new Factura
                        {
                            Numero = numeroFactura,
                            Id_venta = idVenta,
                            Id_cliente = ventaVM.Venta.Id_cliente,
                            Fecha_emision = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            Id_usuario = usuarioActual.Id
                        };

                        _context.Facturas.Add(factura);

                        _contenedorTrabajo.save();
                        transaction.Commit();

                        await SendF(id: factura.Id_factura);
                        


                        TempData["Success"] = "Venta registrada correctamente";
                        return RedirectToAction("Index");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        ModelState.AddModelError("", $"Error al guardar: {ex.Message}");
                        RecargarListas(ventaVM);
                        return View(ventaVM);
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                RecargarListas(ventaVM);
                return View(ventaVM);
            }
        }
        private string GenerarNumeroFacturaAleatorio()
        {
            
            Random random = new Random();
            int numeroAleatorio = random.Next(10000000, 99999999);

            
            while (_context.Facturas.Any(f => f.Numero == numeroAleatorio.ToString()))
            {
                numeroAleatorio = random.Next(10000000, 99999999);
            }

            return numeroAleatorio.ToString();
        }

        private void RecargarListas(VentaVM ventaVM)
        {
            ventaVM.ClientesLista = _contenedorTrabajo.Cliente.GetAllClientes();
            ventaVM.MetodosPagoLista = _contenedorTrabajo.MetodosPago.GetAllMetodosPago();

            // 
            var tiposMovimiento = _contenedorTrabajo.TipoMovimientoI.GetListaTiposMovimiento();
            var tiposSalida = tiposMovimiento.Where(t => t.Text.ToLower().Contains("salida") ||
                                                       t.Text.ToLower().Contains("venta")).ToList();
            ventaVM.ListaTiposMovimiento = tiposSalida;

            // 
            ventaVM.Clientes = _contenedorTrabajo.Cliente.GetAll();
            ventaVM.Productos = _contenedorTrabajo.Producto.GetAll(includeProperties: "Categoria");
        }

        #region llamadas a la api
        [HttpGet]
        public IActionResult GetAll()
        {
            var productos = _contenedorTrabajo.Producto.GetAll(
                filter: p => p.estado == "activo",
                includeProperties: "Categoria");

            var inventarios = _contenedorTrabajo.InventarioActual.GetAll()
                .ToDictionary(i => i.id_producto);

            var resultados = productos.Select(p => {
                inventarios.TryGetValue(p.id_producto, out var inventario);

                return new
                {
                    p.id_producto,
                    p.nombre,
                    p.modelo,
                    p.precio,
                    p.ruta_imagen,
                    p.estado,
                    categoria = p.Categoria?.nombre,
                    tiene_stock = inventario != null,
                    stock_disponible = inventario?.cantidad_disponible ?? 0,
                    stock_minimo = inventario?.stock_minimo ?? 0 
                };
            });

            return Json(new { data = resultados });
        }


        #endregion
    }
}
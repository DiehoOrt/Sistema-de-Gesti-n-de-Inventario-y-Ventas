using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Resend;
using SamsungV1.Data;
using Sistema.AccesoDatos.Data.Repository.IRepository;


namespace SamsungV1.Areas.Venta.Controllers
{
    [Area("Venta")]
    [Authorize(Roles = "Admin, Venta")]
    public class facturasController : Controller
    {
        private readonly IContenedorTrabajo _contenedorTrabajo;
        private readonly ApplicationDbContext _context;
        private readonly IResend _resend;

        public facturasController(IContenedorTrabajo contenedorTrabajo, ApplicationDbContext context, IResend resend)
        {
            _contenedorTrabajo = contenedorTrabajo;
            _context = context;
            _resend = resend;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GenerarPDF(int id, string auto = null)
        {
            try
            {
                
                var factura = _context.Facturas.Find(id);
                if (factura == null) return NotFound();

                var venta = _context.Ventas.FirstOrDefault(v => v.Id_venta == factura.Id_venta);
                var cliente = _context.Cliente.FirstOrDefault(c => c.Id_cliente == factura.Id_cliente);
                var usuario = _context.ApplicationUsers.FirstOrDefault(u => u.Id == factura.Id_usuario);

             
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

                var model = new
                {
                    Numero = factura.Numero,
                    FechaEmision = factura.Fecha_emision.ToString(),
                    Cliente = cliente?.nombre ?? "Sin cliente",
                    Usuario = usuario?.UserName ?? "Sin usuario",
                    Total = venta?.Total ?? 0,
                    Detalles = detalles
                };

                ViewBag.Auto = auto;

                return View("_FacturaPDF", model);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        #region llamadas API
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var result = new List<object>();
                var facturas = _context.Facturas.ToList();

                foreach (var factura in facturas)
                {
                    var venta = _context.Ventas.FirstOrDefault(v => v.Id_venta == factura.Id_venta);
                    var cliente = _context.Cliente.FirstOrDefault(c => c.Id_cliente == factura.Id_cliente);
                    var usuario = _context.ApplicationUsers.FirstOrDefault(u => u.Id == factura.Id_usuario);

                    var detalles = (from detalle in _context.DetallesVenta
                                    join producto in _context.Producto on detalle.Id_producto equals producto.id_producto
                                    where detalle.Id_venta == factura.Id_venta
                                    select new
                                    {
                                        nombre_producto = producto.nombre,
                                        cantidad = detalle.Cantidad,
                                        precio = detalle.Precio_unitario
                                    }).ToList();

                    string resumenProductos = string.Join(", ", detalles.Select(d => d.nombre_producto));
                    string resumenCantidades = string.Join(", ", detalles.Select(d => d.cantidad.ToString()));

                    result.Add(new
                    {
                        id_factura = factura.Id_factura,
                        numero = factura.Numero,
                        id_venta = factura.Id_venta,
                        id_cliente = factura.Id_cliente,
                        cliente = cliente?.nombre ?? "Sin cliente",
                        fecha_emision = factura.Fecha_emision,
                        id_usuario = factura.Id_usuario,
                        usuario = usuario?.UserName ?? "Sin usuario",
                        subtotal = venta?.Subtotal ?? 0,
                        total = venta?.Total ?? 0,
                        productos = resumenProductos,
                        cantidades = resumenCantidades
                    });
                }

                return Json(new { data = result });
            }
            catch (System.Exception ex)
            {
                return Json(new { error = ex.Message, data = new object[] { } });
            }
        }
        #endregion
    }
}
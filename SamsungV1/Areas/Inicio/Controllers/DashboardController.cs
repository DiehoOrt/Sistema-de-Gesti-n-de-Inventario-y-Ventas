using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SamsungV1.Data;
using Sistema.AccesoDatos.Data.Repository.IRepository;
using System.Globalization;

namespace SamsungV1.Areas.Inicio.Controllers
{
    [Area("Inicio")]
    public class DashboardController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IContenedorTrabajo _contenedorTrabajo;
        private readonly ApplicationDbContext _context;

        public DashboardController(IContenedorTrabajo contenedorTrabajo, ApplicationDbContext context, IConfiguration configuration)
        {
            _contenedorTrabajo = contenedorTrabajo;
            _context = context;
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public JsonResult VentasMes()
        {

            //localhost
            try
            {
                List<object> chartData = new List<object>();
                string connectionString = _configuration.GetConnectionString("ConexionSQL");
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(@"
            SET LANGUAGE Spanish;
            SELECT 
                YEAR(v.Fecha) AS Anio,
                MONTH(v.Fecha) AS Mes,
                COUNT(v.Id_venta) AS NumeroVentas,
                SUM(v.Total) AS TotalVentas
            FROM Ventas v
            GROUP BY YEAR(v.Fecha), MONTH(v.Fecha)
            ORDER BY Anio DESC, Mes DESC;", connection);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    while (reader.Read())
                    {
                        chartData.Add(new
                        {
                            anio = reader["Anio"],
                            mes = reader["Mes"],
                            numeroVentas = reader["NumeroVentas"],
                            totalVentas = reader["TotalVentas"]
                        });
                    }
                }
                return Json(chartData);
            }
            catch (System.Exception ex)
            {
                return Json(new { error = ex.Message, chartData = new object[] { } });
            }
        }

        [HttpGet]
        public JsonResult TopProductos()
        {
            List<object> chartData = new List<object>();
            string connectionString = _configuration.GetConnectionString("ConexionSQL");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(@"
                    SELECT 
                        p.id_producto,
                        p.modelo,
                        p.nombre,
                        SUM(dv.Cantidad) AS UnidadesVendidas,
                        SUM(dv.Cantidad * dv.Precio_unitario) AS TotalVendido
                    FROM [DetallesVenta] dv
                    JOIN [Producto] p ON dv.Id_producto = p.id_producto
                    GROUP BY p.id_producto, p.modelo, p.nombre
                    ORDER BY UnidadesVendidas DESC
                    OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY;", connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    chartData.Add(new
                    {
                        idProducto = reader["id_producto"],
                        modelo = reader["modelo"],
                        nombre = reader["nombre"],
                        unidadesVendidas = reader["UnidadesVendidas"],
                        totalVendido = reader["TotalVendido"]
                    });
                }
            }

            return Json(chartData);
        }

        [HttpGet]
        public JsonResult MargenGa_Producto()
        {
            List<object> chartData = new List<object>();
            string connectionString = _configuration.GetConnectionString("ConexionSQL");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(@"
                    SELECT 
                        p.id_producto,
                        p.modelo,
                        p.nombre,
                        p.precio AS PrecioVenta,
                        p.costo,
                        p.precio - p.costo AS GananciaPorUnidad,
                        ((p.precio - p.costo) / p.costo) * 100 AS MargenPorcentaje
                    FROM [Producto] p
                    WHERE p.estado = 'activo'
                    ORDER BY MargenPorcentaje DESC;", connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    chartData.Add(new
                    {
                        idProducto = reader["id_producto"],
                        modelo = reader["modelo"],
                        nombre = reader["nombre"],
                        precioVenta = reader["PrecioVenta"],
                        costo = reader["costo"],
                        gananciaPorUnidad = reader["GananciaPorUnidad"],
                        margenPorcentaje = reader["MargenPorcentaje"]
                    });
                }
            }

            return Json(chartData);
        }

        [HttpGet]
        public JsonResult Ventas_Vendedor()
        {
            List<object> chartData = new List<object>();
            string connectionString = _configuration.GetConnectionString("ConexionSQL");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(@"
                    SET LANGUAGE Spanish
                     SELECT 
                        u.Id,
                        u.Nombre AS NombreVendedor,
                        COUNT(v.Id_venta) AS NumeroVentas,
                        SUM(v.Total) AS TotalVendido
                    FROM [Ventas] v
                    JOIN [AspNetUsers] u ON v.Id_usuario = u.Id
                    WHERE TRY_CONVERT(datetime, v.Fecha, 101) IS NOT NULL
                      AND TRY_CONVERT(datetime, v.Fecha, 101) >= DATEADD(MONTH, -3, GETDATE())
                    GROUP BY u.Id, u.Nombre
                    ORDER BY TotalVendido DESC;", connection);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    chartData.Add(new
                    {
                        id = reader["Id"],
                        nombreVendedor = reader["NombreVendedor"],
                        numeroVentas = reader["NumeroVentas"],
                        totalVendido = reader["TotalVendido"]
                    });
                }
            }

            return Json(chartData);
        }
    }
}


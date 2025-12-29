using CocaCola_BI_Dashboard.Data;
using CocaCola_BI_Dashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Necesario para las listas desplegables
using Microsoft.EntityFrameworkCore; // Necesario para .Include()
using System.Diagnostics;

namespace CocaCola_BI_Dashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. DASHBOARD PRINCIPAL (Con Gráficos)
        // ==========================================
        public IActionResult Index()
        {
            var resumenAnual = _context.FactVentas
                .Include(v => v.Tiempo)
                .GroupBy(v => v.Tiempo.Anio)
                .Select(g => new
                {
                    Anio = g.Key,
                    TotalDinero = g.Sum(x => x.IngresoTotal),
                    TotalCantidad = g.Sum(x => x.CantidadVendida)
                })
                .OrderBy(x => x.Anio)
                .ToList();

            ViewBag.GranTotalDinero = resumenAnual.Sum(x => x.TotalDinero);
            ViewBag.GranTotalCantidad = resumenAnual.Sum(x => x.TotalCantidad);

            var data2025 = resumenAnual.FirstOrDefault(x => x.Anio == 2025);
            ViewBag.Venta2025 = data2025 != null ? data2025.TotalDinero : 0;

            var topProductos = _context.FactVentas
                .Include(v => v.Producto)
                .GroupBy(v => v.Producto.Nombre)
                .Select(g => new
                {
                    NombreProducto = g.Key,
                    VentaTotal = g.Sum(x => x.IngresoTotal),
                    EsSaludable = g.First().Producto.EsSaludable
                })
                .OrderByDescending(x => x.VentaTotal)
                .Take(5)
                .ToList();

            ViewBag.ChartLabels = resumenAnual.Select(x => x.Anio.ToString()).ToArray();
            ViewBag.ChartData = resumenAnual.Select(x => x.TotalDinero).ToArray();

            var ventasPorCategoria = _context.FactVentas
                .Include(v => v.Producto)
                .GroupBy(v => v.Producto.Categoria)
                .Select(g => new { Categoria = g.Key, Total = g.Sum(x => x.IngresoTotal) })
                .ToList();

            ViewBag.CatLabels = ventasPorCategoria.Select(x => x.Categoria).ToArray();
            ViewBag.CatData = ventasPorCategoria.Select(x => x.Total).ToArray();

            ViewBag.ResumenAnual = resumenAnual;
            ViewBag.TopProductos = topProductos;

            ViewData["ProductoId"] = new SelectList(_context.DimProductos, "Id", "Nombre");
            ViewData["CanalId"] = new SelectList(_context.DimCanales, "Id", "NombreCanal");
            ViewData["ClienteId"] = new SelectList(_context.DimClientes, "Id", "Segmento");
            ViewData["ProveedorId"] = new SelectList(_context.DimProveedores, "Id", "Nombre");
            ViewData["TiempoId"] = new SelectList(_context.DimTiempos, "Id", "Anio");

            return View();
        }

        // ==========================================
        // 2. MOSTRAR FORMULARIO DE REGISTRO (GET)
        // ==========================================
        public IActionResult Create()
        {
            ViewData["ProductoId"] = new SelectList(_context.DimProductos, "Id", "Nombre");
            ViewData["CanalId"] = new SelectList(_context.DimCanales, "Id", "NombreCanal");
            ViewData["ClienteId"] = new SelectList(_context.DimClientes, "Id", "Segmento");
            ViewData["ProveedorId"] = new SelectList(_context.DimProveedores, "Id", "Nombre");
            ViewData["TiempoId"] = new SelectList(_context.DimTiempos, "Id", "Anio"); 
            return View();
        }

        // ==========================================
        // 3. GUARDAR LA VENTA (POST)
        // ==========================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FactVenta venta)
        {
            if (ModelState.IsValid)
            {
                _context.Add(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); 
            }

            ViewData["ProductoId"] = new SelectList(_context.DimProductos, "Id", "Nombre", venta.ProductoId);
            ViewData["CanalId"] = new SelectList(_context.DimCanales, "Id", "NombreCanal", venta.CanalId);
            ViewData["ClienteId"] = new SelectList(_context.DimClientes, "Id", "Segmento", venta.ClienteId);
            ViewData["ProveedorId"] = new SelectList(_context.DimProveedores, "Id", "Nombre", venta.ProveedorId);
            ViewData["TiempoId"] = new SelectList(_context.DimTiempos, "Id", "Anio", venta.TiempoId);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
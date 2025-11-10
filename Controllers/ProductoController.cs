using CRUD.Data;
using CRUD.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Controllers
{
    public class ProductoController : Controller
    {
        public readonly ApplicationDbContext _context;

        public ProductoController(ApplicationDbContext context)
        {
            _context = context;
        }
        // Metodo Get

        public ActionResult Index()
        {
            IEnumerable<Producto> listaProducto = _context.Productos;
            return View(listaProducto);
        }

        // Metodo get crear

        public ActionResult Create()
        {
            return View();
        }

        // Metodo post crear
        [HttpPost]

        public IActionResult Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Productos.Add(producto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(producto);
        }
        // Metodo get editar
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var producto = _context.Productos.Find(id);

            if (producto == null)
            {

                return NotFound();
            }
            return View(producto);
        }

        // Metodo post edit

        [HttpPost]
        public IActionResult Edit(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Productos.Update(producto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View();


        }

        // Metodo get eliminar
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var producto = _context.Productos.Find(id);
            if (producto == null)
            {
                return NotFound();
            }
            return View();
        }
        // Metodo post eliminar
        [HttpPost]
        public IActionResult DeleteProducto(int? id)
        {
            var producto = _context.Productos.Find(id);
            if (producto == null)
            {
                return NotFound();
            }
            _context.Productos.Remove(producto);
            _context.SaveChanges();
            return RedirectToAction("Index");

        }
    }
}

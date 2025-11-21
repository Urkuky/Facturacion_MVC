using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using Facturacion_MVC.Models;

namespace Facturacion_MVC.Controllers
{
    public class ProductosController : Controller
    {
        // GET: Productos
        public ActionResult Index()
        {
            using (var db = new DBFACTURAS2())
            {
                //categoría para mostrar su nombre
                var productos = db.TBLPRODUCTO
                                  .Include(p => p.TBLCATEGORIA_PROD)
                                  .ToList();
                return View(productos);
            }
        }

        // GET: Productos/Nuevo
        public ActionResult Nuevo()
        {
            using (var db = new DBFACTURAS2())
            {
                var categorias = db.TBLCATEGORIA_PROD
                                   .AsNoTracking()
                                   .ToList(); // ✅ materializa
                ViewBag.IdCategoria = new SelectList(categorias, "IdCategoria", "StrDescripcion");
            }
            return View(new TBLPRODUCTO()); // con modelo para DropDownListFor
        }

        // POST: Productos/Nuevo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Nuevo(TBLPRODUCTO model)
        {
            if (!ModelState.IsValid)
            {
                using (var db = new DBFACTURAS2())
                {
                    var categorias = db.TBLCATEGORIA_PROD
                                       .AsNoTracking()
                                       .ToList();
                    ViewBag.IdCategoria = new SelectList(categorias, "IdCategoria", "StrDescripcion", model.IdCategoria);
                }
                return View(model);
            }

            using (var db = new DBFACTURAS2())
            {
                model.DtmFechaModifica = DateTime.Now;
                model.StrUsuarioModifica = "Andres";
                db.TBLPRODUCTO.Add(model);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }


        public ActionResult Editar(int id)
        {
            using (var db = new DBFACTURAS2())
            {
                var producto = db.TBLPRODUCTO
                                 .Include(p => p.TBLCATEGORIA_PROD)
                                 .FirstOrDefault(p => p.IdProducto == id);

                if (producto == null) return HttpNotFound();

                var categorias = db.TBLCATEGORIA_PROD
                                   .AsNoTracking()
                                   .ToList(); // ✅ materializamos
                ViewBag.IdCategoria = new SelectList(categorias, "IdCategoria", "StrDescripcion", producto.IdCategoria);

                return View(producto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(TBLPRODUCTO model)
        {
            if (!ModelState.IsValid)
            {
                using (var db = new DBFACTURAS2())
                {
                    var categorias = db.TBLCATEGORIA_PROD
                                       .AsNoTracking()
                                       .ToList();
                    ViewBag.IdCategoria = new SelectList(categorias, "IdCategoria", "StrDescripcion", model.IdCategoria);
                }
                return View(model);
            }

            using (var db = new DBFACTURAS2())
            {
                var producto = db.TBLPRODUCTO.Find(model.IdProducto);
                if (producto == null) return HttpNotFound();

                producto.StrNombre = model.StrNombre;
                producto.StrCodigo = model.StrCodigo;
                producto.NumPrecioCompra = model.NumPrecioCompra;
                producto.NumPrecioVenta = model.NumPrecioVenta;
                producto.IdCategoria = model.IdCategoria;
                producto.StrDetalle = model.StrDetalle;
                producto.strFoto = model.strFoto;
                producto.NumStock = model.NumStock;
                producto.DtmFechaModifica = DateTime.Now;
                producto.StrUsuarioModifica = "Andres";

                db.Entry(producto).State = EntityState.Modified;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: Productos/Borrar/5
        public ActionResult Borrar(int id)
        {
            using (var db = new DBFACTURAS2())
            {
                var producto = db.TBLPRODUCTO
                                 .Include(p => p.TBLCATEGORIA_PROD)
                                 .FirstOrDefault(p => p.IdProducto == id);

                if (producto == null) return HttpNotFound();
                return View(producto);
            }
        }

        // POST: Productos/Borrar/5
        [HttpPost, ActionName("Borrar")]
        [ValidateAntiForgeryToken]
        public ActionResult BorrarConfirmado(int id)
        {
            using (var db = new DBFACTURAS2())
            {
                var producto = db.TBLPRODUCTO.Find(id);
                if (producto == null) return HttpNotFound();

                db.TBLPRODUCTO.Remove(producto);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
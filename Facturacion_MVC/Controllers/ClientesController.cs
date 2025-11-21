using Facturacion_MVC.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Facturacion_MVC.Controllers
{
    public class ClientesController : Controller
    {
        // GET: Clientes
        public ActionResult Index()
        {
            using (var db = new DBFACTURAS2())
            {
                var clientes = db.TBLCLIENTES.ToList();
                return View(clientes);
            }
        }

        // GET: Clientes/Nuevo
        public ActionResult Nuevo()
        {
            return View();
        }

        // POST: Clientes/Nuevo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Nuevo(TBLCLIENTES model)
        {
            if (!ModelState.IsValid) return View(model);

            using (var db = new DBFACTURAS2())
            {
                model.DtmFechaModifica = System.DateTime.Now;
                model.StrUsuarioModifica = "Andres"; // o usuario actual
                db.TBLCLIENTES.Add(model);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: Clientes/Editar/5
        public ActionResult Editar(int id)
        {
            using (var db = new DBFACTURAS2())
            {
                var cliente = db.TBLCLIENTES.Find(id);
                if (cliente == null) return HttpNotFound();
                return View(cliente);
            }
        }

        // POST: Clientes/Editar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Editar(TBLCLIENTES model)
        {
            if (!ModelState.IsValid) return View(model);

            using (var db = new DBFACTURAS2())
            {
                var cliente = db.TBLCLIENTES.Find(model.IdCliente);
                if (cliente == null) return HttpNotFound();

                cliente.StrNombre = model.StrNombre;
                cliente.NumDocumento = model.NumDocumento;
                cliente.StrDireccion = model.StrDireccion;
                cliente.StrTelefono = model.StrTelefono;
                cliente.StrEmail = model.StrEmail;
                cliente.DtmFechaModifica = System.DateTime.Now;
                cliente.StrUsuarioModifica = "Andres";

                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: Clientes/Borrar/5
        public ActionResult Borrar(int id)
        {
            using (var db = new DBFACTURAS2())
            {
                var cliente = db.TBLCLIENTES.Find(id);
                if (cliente == null) return HttpNotFound();
                return View(cliente);
            }
        }

        // POST: Clientes/Borrar/5
        [HttpPost, ActionName("Borrar")]
        [ValidateAntiForgeryToken]
        public ActionResult BorrarConfirmado(int id)
        {
            using (var db = new DBFACTURAS2())
            {
                var cliente = db.TBLCLIENTES.Find(id);
                if (cliente == null) return HttpNotFound();
                db.TBLCLIENTES.Remove(cliente);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }


        


    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Facturacion_MVC.Models;
using System.Data.Entity;

namespace Facturacion_MVC.Controllers
{
    public class TBLempleadoController : Controller
    {
        // GET: TBLempleado
        public ActionResult Index()
        {
            DBFACTURAS2 db = new DBFACTURAS2();

            var empleados = db.TBLEMPLEADO;

            return View(empleados.ToList());
        }

        public ActionResult Nuevo()
        {
            DBFACTURAS2 db = new DBFACTURAS2();
            ViewBag.IdRolEmpleado = new SelectList(db.TBLROLES, "IdRolEmpleado", "StrDescripcion");
            return View();
        }


        [HttpPost]
        public ActionResult Nuevo(FormCollection collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    DBFACTURAS2 db = new DBFACTURAS2();
                    var NuevoDatos = new TBLEMPLEADO();

                    NuevoDatos.strNombre = collection["strNombre"];
                    NuevoDatos.NumDocumento = long.Parse(collection["NumDocumento"]);
                    NuevoDatos.StrDireccion = collection["StrDireccion"];
                    NuevoDatos.StrTelefono = collection["StrTelefono"];
                    NuevoDatos.StrEmail = collection["StrEmail"];
                    NuevoDatos.IdRolEmpleado = int.Parse(collection["IdRolEmpleado"]);
                    NuevoDatos.DtmIngreso = DateTime.Parse(collection["DtmIngreso"]);
                    NuevoDatos.strDatosAdicionales = collection["strDatosAdicionales"];
                    NuevoDatos.DtmFechaModifica = DateTime.Now.Date;
                    NuevoDatos.StrUsuarioModifico = "Andres";
                    db.TBLEMPLEADO.Add(NuevoDatos);
                    db.SaveChanges();

                    return RedirectToAction("Index", "TBLempleado");

                }
                return View(collection);
            }



            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        public ActionResult Editar(int id)
        {
            DBFACTURAS2 db = new DBFACTURAS2();
            var DatoEmpleado = db.TBLEMPLEADO.Find(id);

            DBFACTURAS2 db2 = new DBFACTURAS2();
            ViewBag.IdRolEmpleado = new SelectList(db2.TBLROLES, "IdRolEmpleado", "StrDescripcion", DatoEmpleado.IdRolEmpleado);
            return View(DatoEmpleado);
        }

        [HttpPost]
        public ActionResult Editar(TBLEMPLEADO model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    using (DBFACTURAS2 db = new DBFACTURAS2())
                    {
                        var Datosmod = db.TBLEMPLEADO.Find(model.IdEmpleado);
                        Datosmod.strNombre = model.strNombre;
                        Datosmod.NumDocumento = model.NumDocumento;
                        Datosmod.StrDireccion = model.StrDireccion;
                        Datosmod.StrTelefono = model.StrTelefono;
                        Datosmod.StrEmail = model.StrEmail;
                        Datosmod.IdRolEmpleado = model.IdRolEmpleado;
                        Datosmod.DtmIngreso = model.DtmIngreso;
                        Datosmod.DtmRetiro = model.DtmRetiro;
                        Datosmod.strDatosAdicionales = model.strDatosAdicionales;
                        Datosmod.DtmFechaModifica = DateTime.Now.Date;
                        Datosmod.StrUsuarioModifico = "Andres";

                        db.Entry(Datosmod).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();

                    }
                    return Redirect("/TBLempleado/Index");
                }
                return View(model);

            }

            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public ActionResult Borrar(int id)
        {
            using (var db = new DBFACTURAS2())
            {
                // Incluimos la relación con Roles
                var empleado = db.TBLEMPLEADO
                                 .Include(e => e.TBLROLES) // propiedad de navegación
                                 .FirstOrDefault(e => e.IdEmpleado == id);

                if (empleado == null) return HttpNotFound();
                return View(empleado);
            }
        }

        [HttpPost, ActionName("Borrar")]
        [ValidateAntiForgeryToken]
        public ActionResult BorrarConfirmado(int id)
        {
            using (var db = new DBFACTURAS2())
            {
                var empleado = db.TBLEMPLEADO.Find(id);
                if (empleado == null) return HttpNotFound();

                db.TBLEMPLEADO.Remove(empleado);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

    }
}   
using _3A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _3A.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }



        public ActionResult LogIn()
        {
            ViewBag.Message = "Inicia Sesion para continuar";
            ViewBag.Count = 10;
            return View();
        }

        [HttpPost]
        public ActionResult LogIn(User user)
        {
            List<User> users = new List<User>();
            db_model db = new db_model();

            users = db.Users.ToList();

            if (users.Any(x => x.Email == user.Email && x.Password == user.Password))
            {
                user = users.FirstOrDefault(x => x.Email == user.Email && x.Password == user.Password);
                ViewBag.Response = "Inicio de sesion exitoso.";



            }
            else
            {

                ViewBag.Response = "Error en correo o contraseña.";
            }

            return View(user);
        }

        public ActionResult Register()
        {
            ViewBag.Message = "Crea una cuenta para continuar";
            return View();
        }
        [HttpPost]
        public ActionResult Register(User user)
        {
            db_model db = new db_model();

            if (ModelState.IsValid)
            {
                db.Users.Add(user);

                db.SaveChanges();

                return RedirectToAction("LogIn", "Home");
            }
            else
            {
                return View(user);
            }

        }
    }
}
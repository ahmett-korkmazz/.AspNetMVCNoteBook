using Asp.NetFrameworkNoteBook.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace Asp.NetFrameworkNoteBook.Controllers
{
    public class HomeController : Controller
    {

        UyeContext db = new UyeContext();
        public ActionResult Index()
        {
            ViewBag.ShowLayout = false;
            return View();
        }
        [HttpPost]
        public ActionResult Login(string Email, string Password, bool RememberMe = true)
        {
            var user = db.Uyeler.FirstOrDefault(u => u.Email == Email && u.Password == Password);
            if (user != null)
            {
                Session["deger"] = "Admin";
                Session["Guid"] = Guid.NewGuid().ToString();
                Session["email"] = user.Email;
                Session["emailalt"] = user;
                Session["UserID"] = user.ID;
                FormsAuthentication.SetAuthCookie(user.Email, RememberMe);
                TempData["Mesaj"] = @"<div class='alert alert-succes'>giriş Başarılı</div>";
                return RedirectToAction("Index", "Noot");

            }
            return View("Index");
        }
        public ActionResult UserCreate()
        {
            ViewBag.ShowLayout = false;
            return View();
        }
        [HttpPost]
        public ActionResult UserCreate(Uye uye)
        {
            if (ModelState.IsValid)
            {
                db.Uyeler.Add(uye);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(uye);
        }
    }
}
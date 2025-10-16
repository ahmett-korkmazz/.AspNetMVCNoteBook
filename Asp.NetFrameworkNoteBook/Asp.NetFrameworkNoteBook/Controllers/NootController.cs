using Asp.NetFrameworkNoteBook.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Asp.NetFrameworkNoteBook.Controllers
{
    public class NootController : Controller
    {
        UyeContext db = new UyeContext();
        // GET: Noot
        public ActionResult Index(Noot not)
        {
            ViewBag.ShowLayout = true;
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Index", "Home"); // Giriş yapılmadıysa login sayfasına yönlendir
            }

            int userId = Convert.ToInt32(Session["UserID"]);

            // Sadece giriş yapan kullanıcının notlarını çekiyoruz:
            var kullaniciNotlari = db.Noots
                                     .Where(n => n.UserNameID == userId)
                                     .OrderByDescending(n => n.Date) // En yeni not en üstte
                                     .ToList();

            return View(kullaniciNotlari);
        }
        [HttpPost]
        public ActionResult Index(string search)
        {
            var noots = db.Noots.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                noots = noots.Where(n => n.NootStr.Contains(search));
            }

            return View(noots);
        }
        public ActionResult NootCreate()
        {
            ViewBag.ShowLayout = true;
            return View();
        }
        [HttpPost]
        public ActionResult NootCreate(Noot not)
        {
            if (ModelState.IsValid)
            {
                if (Session["UserID"] != null)
                {
                    not.UserNameID = Convert.ToInt32(Session["UserID"]);
                }
                db.Noots.Add(not);
                not.Date = DateTime.Now;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(not);
        }
        public ActionResult NootEdit(int? id)
        {
            ViewBag.ShowLayout = true;
            if (id == null)
            {
                return HttpNotFound();
            }
            Noot noot = db.Noots.Find(id);
            if (noot == null)
            {
                return HttpNotFound();
            }

            return View(noot);
        }
        [HttpPost]
        public ActionResult NootEdit(int? id, Noot noot)
        {
            if (ModelState.IsValid)
            {
                db.Entry(noot).State = System.Data.Entity.EntityState.Modified;
                if (Session["UserID"] != null)
                {
                    noot.UserNameID = Convert.ToInt32(Session["UserID"]);
                }
                noot.Date = DateTime.Now;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(noot);
        }
        public ActionResult NootDelete(int? id)
        {
            ViewBag.ShowLayout = true;
            if (id == null)
            {
                return HttpNotFound();
            }
            Noot noot = db.Noots.Find(id);
            if (noot == null)
                return HttpNotFound();

            return View(noot);
        }
        [HttpPost]
        public ActionResult NootDelete(int? id, Noot noot2)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Noot noot = db.Noots.Find(id);
            if (noot == null)
                return HttpNotFound();
            db.Entry(noot).State = System.Data.Entity.EntityState.Deleted;
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
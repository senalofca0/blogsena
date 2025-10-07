using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;  // Session için gerekli
using proje.Models;  // Kendi projenin namespace'i ile değiştir
using System.Linq;
using System;

namespace proje.Controllers  // Kendi projenin namespace'i ile değiştir
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        // Örnek admin bilgileri - gerçek projede veritabanı kullanılabilir
        private const string AdminUsername = "admin";
        private const string AdminPassword = "12345";

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // --- GİRİŞ İŞLEMLERİ ---

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == AdminUsername && password == AdminPassword)
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Index");
            }
            ViewBag.Error = "Kullanıcı adı veya şifre yanlış!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("Login");
        }

        // --- YETKİ KONTROLÜ METODU ---

        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }

        // --- ADMİN PANELİ ---

        public IActionResult Index()
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            var candidates = _context.Candidates.ToList();
            return View(candidates);
        }

        public IActionResult Edit(int? id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            if (id == null)
                return NotFound();

            var candidate = _context.Candidates.Find(id);
            if (candidate == null)
                return NotFound();

            return View(candidate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Candidate candidate)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            if (id != candidate.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(candidate);
                    _context.SaveChanges();
                }
                catch (Exception)
                {
                    if (!_context.Candidates.Any(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(candidate);
        }

        public IActionResult Delete(int? id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            if (id == null)
                return NotFound();

            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == id);
            if (candidate == null)
                return NotFound();

            return View(candidate);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsAdminLoggedIn())
                return RedirectToAction("Login");

            var candidate = _context.Candidates.Find(id);
            if (candidate != null)
            {
                _context.Candidates.Remove(candidate);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}



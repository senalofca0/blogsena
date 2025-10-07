using Microsoft.AspNetCore.Mvc;
using proje.Models;

namespace proje.Controllers
{
    public class CourseController : Controller
    {
        private readonly AppDbContext _context;

        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = Repository.Applications;
            return View(model);
        }

        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Apply(Candidate candidate)
        {
            if (ModelState.IsValid)
            {
                _context.Candidates.Add(candidate);
                _context.SaveChanges();

                return View("Feedback", candidate); // Başarı sayfasını ve modeli döndür
            }

            return View(candidate); // Model geçerli değilse formu tekrar göster
        }

        // Feedback action metodunu güncelledik, artık model bekliyor
        public IActionResult Feedback(Candidate candidate)
        {
            if (candidate == null)
            {
                return RedirectToAction("Apply"); // Eğer model yoksa başvuru sayfasına dön
            }
            return View(candidate);
        }
    }
}



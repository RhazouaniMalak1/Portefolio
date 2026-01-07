
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Web_RM.Data; 
using Web_RM.Models;
using System.Linq; 




namespace Web_RM.Controllers
{
    public class EntreprisesController : Controller
    {
        private readonly ApplicationDbContext _context;

       
        public EntreprisesController(ApplicationDbContext context)
        {
            _context = context;
        }
        public ActionResult Index()
        {
            var entreprises = _context.Entrepises.ToList();
            return View(entreprises);
        }

        
        public ActionResult Details(int id)
        {
            return View();
        }

       
        public ActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        
        public ActionResult Edit(int id)
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int id)
        {
            return View();
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

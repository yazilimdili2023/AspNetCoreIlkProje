using System.Diagnostics;
using AspNetIlkProje.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspNetIlkProje.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            //var habeler = Haber.Haberler.ToList();
            ////ViewBag.Haberler = habeler;
            //ViewBag.ToplamHaber = habeler.Count;
            //ViewBag.SonHaber = habeler.Average(h => h.Id);
            var habeler = new HaberViewModel
            {
                Haberler = Haber.Haberler.ToList(),
                Urunler = Urun.urunler.ToList(),
                ToplamHaber = Haber.Haberler.Count
            };


            return View(habeler);
        }

        public IActionResult About()
        {

            return View();
        }    
        
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

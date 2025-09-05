using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RestaurangLunaMvc.Models;
using RestaurangLunaMvc.ViewModel.Menu;

namespace RestaurangLunaMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory clientFactory)
        {
            _logger = logger;
            _httpClient = clientFactory.CreateClient("LunaApi");
        }

        public async Task<IActionResult> Index()
        {
            var menuItems = await _httpClient.GetFromJsonAsync<List<MenuItemPicVm>>("Menu/popular");

            var model = new LandingPageVm
            {
                homePageDishes = menuItems ?? new List<MenuItemPicVm>()
            };

            return View(model);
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

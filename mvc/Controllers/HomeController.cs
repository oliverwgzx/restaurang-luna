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

        public async Task<IActionResult> Index(string message)
        {

            _logger.LogInformation("HomeController.Index called with message: {Message}", message);

            // If we're already showing error message, don't try API again
            if (message == "api-unavailable")
            {
                ViewBag.ErrorMessage = "The external service is currently unavailable. Please try again later.";
                ViewBag.MessageType = "warning";

                var emptyModel = new LandingPageVm { homePageDishes = new List<MenuItemPicVm>() };
                return View(emptyModel);
            }

            try
            {
                _logger.LogInformation("Making API call to get menu items...");
                var menuItems = await _httpClient.GetFromJsonAsync<List<MenuItemPicVm>>("Menu/popular");
                var model = new LandingPageVm { homePageDishes = menuItems ?? new List<MenuItemPicVm>() };
                return View(model);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "API call failed, manually redirecting");
                return Redirect("/Home/Index?message=api-unavailable");
            }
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

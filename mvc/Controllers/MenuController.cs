using Microsoft.AspNetCore.Mvc;
using RestaurangLunaMvc.ViewModel.Menu;

namespace RestaurangLunaMvc.Controllers
{
    public class MenuController : Controller
    {
        private readonly HttpClient _httpClient;
        public MenuController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("LunaApi");
        }
        public async Task<IActionResult> Index()
        {
            var menuItems = await _httpClient.GetFromJsonAsync<List<GetMenuListVm>>("Menu");

            return View("Index", menuItems);
        }
    }
}

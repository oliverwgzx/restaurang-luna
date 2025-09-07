using Microsoft.AspNetCore.Mvc;
using RestaurangLunaMvc.ViewModel.Menu;
using System.Net.Http.Json;

namespace RestaurangLunaMvc.Controllers
{
    public class MenuController : Controller
    {
        private readonly HttpClient _httpClient;
        public MenuController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("LunaApi");
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var menuItems = await _httpClient.GetFromJsonAsync<List<GetMenuListVm>>("Menu");

            return View("Index", menuItems);
        }
        public async Task<IActionResult> Create()
        {
            return View(new CreateMenuItemVM());
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateMenuItemVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var resposne = await _httpClient.PostAsJsonAsync("Menu", vm);

            if (!resposne.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Could not create menu item");
                return View(vm);
            }

            return RedirectToAction(("Index"));
        }
        [HttpGet]
        public async Task<ActionResult> Patch(int id)
        {
            var response = await _httpClient.GetAsync($"Menu/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var dto = await response.Content.ReadFromJsonAsync<CreateMenuItemVM>();

            var vm = new PatchMenuItemVm
            {
                MenuItem = dto.MenuItem,
                Price = dto.Price,
                Description = dto.Description,
                IsPopular = dto.IsPopular,
                PictureUrl = dto.PictureUrl
            };

            ViewBag.Id = dto.Id;
            return View (vm)
        }
    }
}

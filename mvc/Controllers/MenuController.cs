using Microsoft.AspNetCore.Mvc;
using RestaurangLunaMvc.ViewModel.Menu;

namespace RestaurangLunaMvc.Controllers
{
    public class MenuController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<MenuController> _logger;

        public MenuController(IHttpClientFactory clientFactory, ILogger<MenuController> logger)
        {
            _httpClient = clientFactory.CreateClient("LunaApi");
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            try
            {
                var menuItems = await _httpClient.GetFromJsonAsync<List<GetMenuListVm>>("Menu", ct);
                return View(menuItems ?? new List<GetMenuListVm>());
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not load the menu from the API");
                TempData["ErrorMessage"] = "Kunde inte hämta menyn. Försök igen om en stund.";
                ViewData["LoadFailed"] = true;
                return View(new List<GetMenuListVm>());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateMenuItemVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMenuItemVM vm, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            ForwardAuthToken();

            try
            {
                var response = await _httpClient.PostAsJsonAsync("Menu", vm, ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = $"{vm.MenuItem} har lagts till på menyn.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogWarning("API rejected new menu item with status {StatusCode}", (int)response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not create menu item");
            }

            ModelState.AddModelError(string.Empty, "Rätten kunde inte sparas. Försök igen om en stund.");
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var menuItem = await GetMenuItemAsync(id, ct);
            if (menuItem == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var patchModel = new PatchMenuItemVm
            {
                MenuId = menuItem.MenuId,
                MenuItem = menuItem.MenuItem,
                Price = menuItem.Price,
                Description = menuItem.Description,
                IsPopular = menuItem.IsPopular,
                PictureUrl = menuItem.PictureUrl
            };

            return View(patchModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PatchMenuItemVm model, CancellationToken ct)
        {
            if (id != model.MenuId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            ForwardAuthToken();

            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"Menu/{id}", model, ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = $"{model.MenuItem} har uppdaterats.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogWarning("API rejected update of menu item {MenuId} with status {StatusCode}", id, (int)response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not update menu item {MenuId}", id);
            }

            ModelState.AddModelError(string.Empty, "Ändringarna kunde inte sparas. Försök igen om en stund.");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var menuItem = await GetMenuItemAsync(id, ct);
            if (menuItem == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(menuItem);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirm(int id, CancellationToken ct)
        {
            ForwardAuthToken();

            try
            {
                var response = await _httpClient.DeleteAsync($"Menu/{id}", ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Rätten har tagits bort.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogWarning("API rejected deletion of menu item {MenuId} with status {StatusCode}", id, (int)response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not delete menu item {MenuId}", id);
            }

            TempData["ErrorMessage"] = "Rätten kunde inte tas bort. Försök igen om en stund.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Returns the dish, or null after setting an error message for the menu page.</summary>
        private async Task<GetMenuListVm?> GetMenuItemAsync(int id, CancellationToken ct)
        {
            try
            {
                var menuItem = await _httpClient.GetFromJsonAsync<GetMenuListVm>($"Menu/{id}", ct);
                if (menuItem != null)
                {
                    return menuItem;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not load menu item {MenuId}", id);
            }

            TempData["ErrorMessage"] = "Rätten kunde inte hittas.";
            return null;
        }

        // Token forwarding is unchanged here; it is replaced in the security fix for the shared cookie jar.
        private void ForwardAuthToken()
        {
            var authToken = Request.Cookies["AuthToken"];
            if (!string.IsNullOrEmpty(authToken))
            {
                _httpClient.DefaultRequestHeaders.Add("Cookie", $"AuthToken={authToken}");
            }
        }
    }
}

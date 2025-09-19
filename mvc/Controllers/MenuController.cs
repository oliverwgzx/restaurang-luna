using Microsoft.AspNetCore.Mvc;
using RestaurangLunaMvc.ViewModel.Menu;
using System.Net.Http.Json;
using System.Text;
using System.Web.Helpers;
using System.Text.Json;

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
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(CreateMenuItemVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var authToken = Request.Cookies["AuthToken"];
            if (!string.IsNullOrEmpty(authToken))
            {
                _httpClient.DefaultRequestHeaders.Add("Cookie", $"AuthToken={authToken}");
            }

            var resposne = await _httpClient.PostAsJsonAsync("Menu", vm);

            if (!resposne.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Could not create menu item");
                return View(vm);
            }

            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var menuItem = await _httpClient.GetFromJsonAsync<GetMenuListVm>(($"Menu/{id}"));

            if (menuItem == null)
            {
                return NotFound();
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
        public async Task<IActionResult> Edit(int id, PatchMenuItemVm model)
        {
            if (id != model.MenuId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var authToken = Request.Cookies["AuthToken"];
                if (!string.IsNullOrEmpty(authToken))
                {
                    _httpClient.DefaultRequestHeaders.Add("Cookie", $"AuthToken={authToken}");
                }

                var response = await _httpClient.PatchAsJsonAsync($"Menu/{id}", model);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Menu item was updated successfully";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Faild to update menu item: {errorContent}");

                    return View(model);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Could not update menu: {ex.Message}");
                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var menuItem = await _httpClient.GetFromJsonAsync<GetMenuListVm>($"Menu/{id}");

                if (menuItem == null)
                {
                    return NotFound();
                }

                return View(menuItem);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving menu item: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirm(int id)
        {
            try
            {
                var authToken = Request.Cookies["AuthToken"];
                if (!string.IsNullOrEmpty(authToken))
                {
                    _httpClient.DefaultRequestHeaders.Add("Cookie", $"AuthToken={authToken}");
                }

                var response = await _httpClient.DeleteAsync($"Menu/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Menu item deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete menu item.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting menu item: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

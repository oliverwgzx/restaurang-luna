using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RestaurangLunaMvc.ViewModel.Menu;
using RestaurangLunaMvc.ViewModel.Table;

namespace RestaurangLunaMvc.Controllers
{
    public class TableController : Controller
    {
        private readonly HttpClient _httpClient;
        public TableController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("LunaApi");
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tables = await _httpClient.GetFromJsonAsync<List<GetTableListVm>>("Table");
            return View("Index", tables);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(new CreateTableVm());
        }

        // POST: TableController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTableVm vm)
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

            var response = await _httpClient.PostAsJsonAsync("Table", vm);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(("Index"));
                
            }

            if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                ModelState.AddModelError(nameof(vm.TableNr), "That table number already exists.");
                return View(vm);
            }
            var details = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, $"Create failed: {details}");

            return RedirectToAction(("Index"));
        }
        [HttpGet]
        public async Task<ActionResult> Edit(int id)
        {
            var tables = await _httpClient.GetFromJsonAsync<GetTableListVm>(($"Table/{id}"));

            if (tables == null)
            {
                return NotFound();
            }

            var patchModel = new PatchTableVm
            {
                TableId = id,
                TableNr = tables.TableNr,
                Capacity = tables.Capacity
            };

            return View(patchModel);
        }

        // POST: TableController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PatchTableVm model)
        {
            if (id != model.TableId)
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

                var response = await _httpClient.PatchAsJsonAsync($"Table/{id}", model);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Table was updated successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", $"Failed to update table: {errorContent}");
                    return View(model); // Return view instead of redirecting
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Could not update table: {ex.Message}");
                return View(model); // Return view instead of redirecting
            }
        }

        // GET: TableController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var table = await _httpClient.GetFromJsonAsync<GetTableListVm>($"Table/{id}");

                if (table == null)
                {
                    return NotFound();
                }

                return View(table);
            }
            catch (HttpRequestException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving table: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: TableController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirm(int id)
        {
            try
            {
                var authToken = Request.Cookies["AuthToken"];
                if (!string.IsNullOrEmpty(authToken))
                {
                    _httpClient.DefaultRequestHeaders.Add("Cookie", $"AuthToken={authToken}");
                }

                var response = await _httpClient.DeleteAsync($"Table/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Table deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete table.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting table: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}

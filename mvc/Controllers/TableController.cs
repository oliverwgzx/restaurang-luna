using System.Net;
using Microsoft.AspNetCore.Mvc;
using RestaurangLunaMvc.ViewModel.Table;

namespace RestaurangLunaMvc.Controllers
{
    public class TableController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TableController> _logger;

        public TableController(IHttpClientFactory clientFactory, ILogger<TableController> logger)
        {
            _httpClient = clientFactory.CreateClient("LunaApi");
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            try
            {
                var tables = await _httpClient.GetFromJsonAsync<List<GetTableListVm>>("Table", ct);
                return View(tables ?? new List<GetTableListVm>());
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                // The API answers 404 when there are no tables, which is not a failure here.
                return View(new List<GetTableListVm>());
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not load tables from the API");
                TempData["ErrorMessage"] = "Kunde inte hämta borden. Försök igen om en stund.";
                ViewData["LoadFailed"] = true;
                return View(new List<GetTableListVm>());
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateTableVm());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTableVm vm, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            ForwardAuthToken();

            try
            {
                var response = await _httpClient.PostAsJsonAsync("Table", vm, ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = $"Bord {vm.TableNr} har lagts till.";
                    return RedirectToAction(nameof(Index));
                }

                // Only the status is logged: in development the API's error body can contain the auth cookie.
                _logger.LogWarning("API rejected new table with status {StatusCode}", (int)response.StatusCode);

                if (await IsTableNrTakenAsync(vm.TableNr, null, ct))
                {
                    ModelState.AddModelError(nameof(vm.TableNr), "Det finns redan ett bord med det numret.");
                    return View(vm);
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not create table");
            }

            ModelState.AddModelError(string.Empty, "Bordet kunde inte sparas. Försök igen om en stund.");
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var table = await GetTableAsync(id, ct);
            if (table == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var patchModel = new PatchTableVm
            {
                TableId = id,
                TableNr = table.TableNr,
                Capacity = table.Capacity
            };

            return View(patchModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PatchTableVm model, CancellationToken ct)
        {
            if (id != model.TableId)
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
                var response = await _httpClient.PatchAsJsonAsync($"Table/{id}", model, ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = $"Bord {model.TableNr} har uppdaterats.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogWarning("API rejected update of table {TableId} with status {StatusCode}", id, (int)response.StatusCode);

                if (await IsTableNrTakenAsync(model.TableNr, id, ct))
                {
                    ModelState.AddModelError(nameof(model.TableNr), "Det finns redan ett bord med det numret.");
                    return View(model);
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not update table {TableId}", id);
            }

            ModelState.AddModelError(string.Empty, "Ändringarna kunde inte sparas. Försök igen om en stund.");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var table = await GetTableAsync(id, ct);
            if (table == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(table);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirm(int id, CancellationToken ct)
        {
            ForwardAuthToken();

            try
            {
                var response = await _httpClient.DeleteAsync($"Table/{id}", ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Bordet har tagits bort.";
                    return RedirectToAction(nameof(Index));
                }

                _logger.LogWarning("API rejected deletion of table {TableId} with status {StatusCode}", id, (int)response.StatusCode);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not delete table {TableId}", id);
            }

            TempData["ErrorMessage"] = "Bordet kunde inte tas bort. Försök igen om en stund.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Returns the table, or null after setting an error message for the table list.</summary>
        private async Task<GetTableListVm?> GetTableAsync(int id, CancellationToken ct)
        {
            try
            {
                var table = await _httpClient.GetFromJsonAsync<GetTableListVm>($"Table/{id}", ct);
                if (table != null)
                {
                    // The API leaves TableId as 0 for a single table, so the delete form would target the wrong id.
                    table.TableId = id;
                    return table;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not load table {TableId}", id);
            }

            TempData["ErrorMessage"] = "Bordet kunde inte hittas.";
            return null;
        }

        // The API answers a duplicate number with a plain 500, so the list tells us whether that was the cause.
        private async Task<bool> IsTableNrTakenAsync(string? tableNr, int? ownTableId, CancellationToken ct)
        {
            var tables = await _httpClient.GetFromJsonAsync<List<GetTableListVm>>("Table", ct);
            return tables?.Any(t => t.TableId != ownTableId
                && string.Equals(t.TableNr, tableNr, StringComparison.OrdinalIgnoreCase)) == true;
        }

        // Same token forwarding as MenuController; it is replaced in the security fix for the shared cookie jar.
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

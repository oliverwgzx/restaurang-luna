using Microsoft.AspNetCore.Mvc;
using RestaurangLunaMvc.ViewModel.Booking;
using RestaurangLunaMvc.ViewModel.Table;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RestaurangLunaMvc.Controllers
{
    public class BookingController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<BookingController> _logger;

        public BookingController(IHttpClientFactory clientFactory, ILogger<BookingController> logger)
        {
            _httpClient = clientFactory.CreateClient("LunaApi");
            _logger = logger;
        }

        public async Task<IActionResult> Index(BookingBucket bucket = BookingBucket.Future, CancellationToken ct = default)
        {
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            opts.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));

            var vm = new BookingPageVm { Bucket = bucket };
            try
            {
                var bookings = await _httpClient.GetFromJsonAsync<List<GetBookingListVm>>($"Booking?bucket={bucket}", opts, ct);
                vm.Bookings = bookings ?? new List<GetBookingListVm>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not load bookings for bucket {Bucket}", bucket);
                TempData["ErrorMessage"] = "Kunde inte hämta bokningarna. Försök igen om en stund.";
            }

            return View(vm);
        }

        public async Task<IActionResult> Create(CancellationToken ct)
        {
            var vm = new CreateBookingVm
            {
                StartAt = DateTimeOffset.Now,
                Duration = 120
            };

            await LoadTablesAsync(ct);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookingVm vm, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTablesAsync(ct);
                return View(vm);
            }

            ForwardAuthToken();

            try
            {
                var response = await _httpClient.PostAsJsonAsync("Booking", vm, ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Bokningen har skapats.";
                    return RedirectToAction(nameof(Index), new { bucket = BookingBucket.Future });
                }

                _logger.LogWarning("API rejected new booking with status {StatusCode}", (int)response.StatusCode);
                ModelState.AddModelError(string.Empty, await ToUserMessageAsync(response, "Bokningen kunde inte skapas. Kontrollera uppgifterna och försök igen."));
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not create booking");
                ModelState.AddModelError(string.Empty, "Bokningen kunde inte skapas. Försök igen om en stund.");
            }

            await LoadTablesAsync(ct);
            return View(vm);
        }

        public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
        {
            var booking = await GetBookingAsync(id, ct);
            if (booking == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var patchModel = new PatchBookingVm
            {
                BookingId = booking.BookingId,
                StartAt = booking.StartAt,
                Duration = 120,
                GuestAmount = booking.GuestAmount,
                TableId = booking.TableId,
                CustomerId = booking.CustomerId,
                Status = booking.Status
            };

            await LoadTablesAsync(ct);
            return View(patchModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PatchBookingVm model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadTablesAsync(ct);
                return View(model);
            }

            if (model.StartAt.HasValue && model.StartAt.Value <= DateTimeOffset.Now)
            {
                ModelState.AddModelError(string.Empty, "Bokningen kan inte ligga bakåt i tiden.");
                await LoadTablesAsync(ct);
                return View(model);
            }

            if (model.StartAt.HasValue)
            {
                var allowedHours = new[] { 16, 18, 20, 22 };
                if (!allowedHours.Contains(model.StartAt.Value.Hour) || model.StartAt.Value.Minute != 0)
                {
                    ModelState.AddModelError(string.Empty, "Välj 16:00, 18:00, 20:00 eller 22:00.");
                    await LoadTablesAsync(ct);
                    return View(model);
                }
            }

            ForwardAuthToken();

            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"Booking/{id}", model, ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Bokningen har uppdaterats.";
                    return RedirectToAction(nameof(Index), new { bucket = BookingBucket.Future });
                }

                _logger.LogWarning("API rejected update of booking {BookingId} with status {StatusCode}", id, (int)response.StatusCode);
                ModelState.AddModelError(string.Empty, await ToUserMessageAsync(response, "Bokningen kunde inte uppdateras. Kontrollera uppgifterna och försök igen."));
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not update booking {BookingId}", id);
                ModelState.AddModelError(string.Empty, "Bokningen kunde inte uppdateras. Försök igen om en stund.");
            }

            await LoadTablesAsync(ct);
            return View(model);
        }

        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            ForwardAuthToken();

            var booking = await GetBookingAsync(id, ct);
            if (booking == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirm(Guid id, CancellationToken ct)
        {
            ForwardAuthToken();

            try
            {
                var response = await _httpClient.DeleteAsync($"Booking/{id}", ct);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Bokningen har tagits bort.";
                }
                else
                {
                    _logger.LogWarning("API rejected deletion of booking {BookingId} with status {StatusCode}", id, (int)response.StatusCode);
                    TempData["ErrorMessage"] = "Bokningen kunde inte tas bort.";
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not delete booking {BookingId}", id);
                TempData["ErrorMessage"] = "Bokningen kunde inte tas bort. Försök igen om en stund.";
            }

            return RedirectToAction(nameof(Index), new { bucket = BookingBucket.Future });
        }

        /// <summary>Returns the booking, or null after setting an error message for the list page.</summary>
        private async Task<GetBookingListVm?> GetBookingAsync(Guid id, CancellationToken ct)
        {
            try
            {
                var booking = await _httpClient.GetFromJsonAsync<GetBookingListVm>($"Booking/{id}", ct);
                if (booking != null)
                {
                    return booking;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not load booking {BookingId}", id);
            }

            TempData["ErrorMessage"] = "Bokningen kunde inte hittas.";
            return null;
        }

        private async Task LoadTablesAsync(CancellationToken ct)
        {
            try
            {
                var tables = await _httpClient.GetFromJsonAsync<List<GetTableListVm>>("Table", ct);
                ViewBag.Tables = tables ?? new List<GetTableListVm>();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Could not load tables");
                ViewBag.Tables = new List<GetTableListVm>();
            }

            ViewBag.AllTables = ViewBag.Tables;
        }

        // Shows a specific reason for the two errors staff can fix themselves; the raw API text is never shown.
        private static async Task<string> ToUserMessageAsync(HttpResponseMessage response, string fallback)
        {
            var body = await response.Content.ReadAsStringAsync();
            if (body.Contains("capacity", StringComparison.OrdinalIgnoreCase))
            {
                return "Bordet har inte plats för så många gäster. Välj ett större bord eller färre gäster.";
            }
            if (body.Contains("already booked", StringComparison.OrdinalIgnoreCase)
                || body.Contains("conflict", StringComparison.OrdinalIgnoreCase)
                || response.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                return "Bordet är redan bokat den tiden. Välj ett annat bord eller en annan tid.";
            }
            return fallback;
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

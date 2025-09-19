using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurangLunaMvc.Models;
using RestaurangLunaMvc.ViewModel.Booking;
using RestaurangLunaMvc.ViewModel.Table;
using System;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RestaurangLunaMvc.Controllers
{
    public class BookingController : Controller
    {
        private readonly HttpClient _httpClient;

        public BookingController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("LunaApi");
        }
        // GET: BookingController
        public async Task<IActionResult> Index(ViewModel.Booking.BookingBucket bucket, CancellationToken ct = default)
        {
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            opts.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));

            var bookings = await _httpClient.GetFromJsonAsync<List<GetBookingListVm>>($"Booking?bucket={bucket}",opts, ct);

            var vm = new BookingPageVm { Bucket = bucket, Bookings = bookings ?? new List<GetBookingListVm>() };

            return View(vm);
        }

        // GET: BookingController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: BookingController/Create
        public async Task<ActionResult> Create()
        {
            var vm = new CreateBookingVm
            {
                StartAt = DateTimeOffset.Now,
                Duration = 120
            };

            var tables = await _httpClient.GetFromJsonAsync<List<GetTableListVm>>("Table");

            ViewBag.Tables = tables.Select(t => new GetTableListVm
            {
                TableId = t.TableId,
                TableNr = t.TableNr,
                Capacity = t.Capacity
            }).ToList();

            return View(vm);
        }

        // POST: BookingController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateBookingVm vm)
        {
            System.Diagnostics.Debug.WriteLine("=== BOOKING CREATION DEBUG ===");
            System.Diagnostics.Debug.WriteLine($"StartAt: {vm.StartAt}");
            System.Diagnostics.Debug.WriteLine($"TableId: {vm.TableId}");
            System.Diagnostics.Debug.WriteLine($"Duration: {vm.Duration}");
            System.Diagnostics.Debug.WriteLine($"GuestAmount: {vm.GuestAmount}");
            System.Diagnostics.Debug.WriteLine($"SnapshotName: '{vm.SnapshotName}'");
            System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");

            if (!ModelState.IsValid)
            {
                System.Diagnostics.Debug.WriteLine("=== VALIDATION ERRORS ===");
                foreach (var error in ModelState)
                {
                    foreach (var errorMsg in error.Value.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"{error.Key}: {errorMsg.ErrorMessage}");
                    }
                }

                ViewBag.Tables = await _httpClient.GetFromJsonAsync<List<GetTableListVm>>("Table") ?? new List<GetTableListVm>();
                return View(vm);
            }

            System.Diagnostics.Debug.WriteLine("ModelState is valid, calling API...");

            var authToken = Request.Cookies["AuthToken"];
            if (!string.IsNullOrEmpty(authToken))
            {
                _httpClient.DefaultRequestHeaders.Add("Cookie", $"AuthToken={authToken}");
            }

            var response = await _httpClient.PostAsJsonAsync("Booking", vm);

            System.Diagnostics.Debug.WriteLine($"API Response Status: {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"API Error Content: {errorContent}");

                ModelState.AddModelError(string.Empty, $"Could not create new booking: {errorContent}");
                ViewBag.Tables = await _httpClient.GetFromJsonAsync<List<GetTableListVm>>("Table") ?? new List<GetTableListVm>();
                return View(vm);
            }

            System.Diagnostics.Debug.WriteLine("Booking created successfully, redirecting...");
            return RedirectToAction("Index");
        }

        // GET: BookingController/Edit/5
        public async Task<IActionResult> Edit(Guid id)
        {
            var booking = await _httpClient.GetFromJsonAsync<GetBookingListVm>($"Booking/{id}");

            if (booking == null)
            {
                return NotFound();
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
            await LoadAllTables();
            return View(patchModel);
        }

        // POST: BookingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PatchBookingVm model)
        {


            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    Console.WriteLine($"  {error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                }
                await LoadAllTables();
                return View(model);
            }

            Console.WriteLine($"StartAt value: {model.StartAt}");
            if (model.StartAt.HasValue && model.StartAt.Value <= DateTimeOffset.Now)
            {
                ModelState.AddModelError("", "Booking cannot be in the past");
                await LoadAllTables();
                return View(model);
            }

            if (model.StartAt.HasValue)
            {
                var hour = model.StartAt.Value.Hour;
                Console.WriteLine($"StartAt hour: {hour}");
                var allowedHours = new[] { 16, 18, 20, 22 };
                if (!allowedHours.Contains(hour) || model.StartAt.Value.Minute != 0)
                {
                    ModelState.AddModelError("", "Please select 16:00, 18:00, 20:00, or 22:00");
                    await LoadAllTables();
                    return View(model);
                }
            }

            try
            {
                var authToken = Request.Cookies["AuthToken"];
                if (!string.IsNullOrEmpty(authToken))
                {
                    _httpClient.DefaultRequestHeaders.Add("Cookie", $"AuthToken={authToken}");
                }   
                var response = await _httpClient.PatchAsJsonAsync($"Booking/{id}", model);

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Booking updated successfully";
                    return RedirectToAction("Index");
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();


                    string userMessage;
                    if (errorContent.Contains("capacity"))
                    {

                        userMessage = "The selected table doesn't have enough capacity for the number of guests. Please choose a larger table or reduce the guest count.";
                    }
                    else if (errorContent.Contains("already booked") || errorContent.Contains("conflict"))
                    {
                        userMessage = "This table is already booked at the selected time. Please choose a different table or time slot.";
                    }
                    else
                    {
                        userMessage = "Unable to update booking. Please check your selections and try again.";
                    }

                    ModelState.AddModelError("", userMessage);
                    await LoadAllTables();
                    return View(model);
                }
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", $"Network error: {ex.Message}");
                await LoadAllTables();
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Unexpected error: {ex.Message}");
                await LoadAllTables();
                return View(model);
            }
        }
        private async Task LoadAllTables()
        {
            try
            {

                var response = await _httpClient.GetAsync("Table");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = await response.Content.ReadAsStringAsync();

                    var allTables = await response.Content.ReadFromJsonAsync<List<GetTableListVm>>();;

                    ViewBag.AllTables = allTables ?? new List<GetTableListVm>();
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    ViewBag.AllTables = new List<GetTableListVm>();
                }
            }
            catch (Exception ex)
            {
                ViewBag.AllTables = new List<GetTableListVm>();
            }
        }

        // GET: BookingController/Delete/5
        public async Task<ActionResult> Delete(Guid id)
        {
            try
            {
                var authToken = Request.Cookies["AuthToken"];
                if (!string.IsNullOrEmpty(authToken))
                {
                    _httpClient.DefaultRequestHeaders.Add("Cookie", $"AuthToken={authToken}");
                }

                var booking = await _httpClient.GetFromJsonAsync<GetBookingListVm>($"Booking/{id}");

                if (booking == null)
                {
                    return NotFound();
                }

                return View(booking);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error retrieving menu item: {ex.Message}";
                return View("Index");
            }
        }

        // POST: BookingController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirm(Guid id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"Booking/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Booking deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete booking";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error deleting menu item: {ex.Message}";
            }

            return View("Index");
        }
    }
}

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
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: BookingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: BookingController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: BookingController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}

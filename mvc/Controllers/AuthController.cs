using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurangLunaMvc.Data;
using RestaurangLunaMvc.Models;
using RestaurangLunaMvc.ViewModel.Admin;

namespace RestaurangLunaMvc.Controllers
{
    public class AuthController : Controller
    {
        private readonly RestaurangLunaMvcContext _context;
        private readonly HttpClient _httpClient;

        public AuthController(RestaurangLunaMvcContext context, IHttpClientFactory clientFactory)
        {
            _context = context;
            _httpClient = clientFactory.CreateClient("LunaApi");
        }

        // GET: Admin
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(new PostLoginVm());
        }
        public IActionResult Home()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(PostLoginVm vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var response = await _httpClient.PostAsJsonAsync("Auth/login", vm);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password");
                return View(vm);
            }

            foreach (var header in response.Headers.TryGetValues("Set-Cookie", out var cookies) ? cookies : [])
            {
                Response.Headers.Append("Set-Cookie", header);
            }

            return RedirectToAction("Home", "Auth");
        }
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
  
            var response = await _httpClient.PostAsync("logout", null);

            Response.Cookies.Delete("AuthToken");

            return RedirectToAction("Index");
        }

        // GET: Admin/Create
        public IActionResult Create()
        {
            return View();
        }


    }
}
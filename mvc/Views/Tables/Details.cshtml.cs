using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RestaurangLunaMvc.Data;
using RestaurangLunaMvc.Models;

namespace RestaurangLunaMvc.Views.Tables
{
    public class DetailsModel : PageModel
    {
        private readonly RestaurangLunaMvc.Data.RestaurangLunaMvcContext _context;

        public DetailsModel(RestaurangLunaMvc.Data.RestaurangLunaMvcContext context)
        {
            _context = context;
        }

        public Admin Admin { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var admin = await _context.Admin.FirstOrDefaultAsync(m => m.Id == id);
            if (admin == null)
            {
                return NotFound();
            }
            else
            {
                Admin = admin;
            }
            return Page();
        }
    }
}

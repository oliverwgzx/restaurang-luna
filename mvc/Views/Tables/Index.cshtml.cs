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
    public class IndexModel : PageModel
    {
        private readonly RestaurangLunaMvc.Data.RestaurangLunaMvcContext _context;

        public IndexModel(RestaurangLunaMvc.Data.RestaurangLunaMvcContext context)
        {
            _context = context;
        }

        public IList<Admin> Admin { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Admin = await _context.Admin.ToListAsync();
        }
    }
}

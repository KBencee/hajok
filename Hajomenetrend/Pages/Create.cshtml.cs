using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Hajomenetrend.Data;
using Hajomenetrend.Models;

namespace Hajomenetrend.Pages
{
    public class CreateModel : PageModel
    {
        private readonly Hajomenetrend.Data.HajoDbContext _context;

        public CreateModel(Hajomenetrend.Data.HajoDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Hajo Hajo { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.hajok.Add(Hajo);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}

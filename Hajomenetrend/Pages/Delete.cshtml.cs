using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Hajomenetrend.Data;
using Hajomenetrend.Models;

namespace Hajomenetrend.Pages
{
    public class DeleteModel : PageModel
    {
        private readonly Hajomenetrend.Data.HajoDbContext _context;

        public DeleteModel(Hajomenetrend.Data.HajoDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Hajo Hajo { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hajo = await _context.hajok.FirstOrDefaultAsync(m => m.Id == id);

            if (hajo == null)
            {
                return NotFound();
            }
            else
            {
                Hajo = hajo;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hajo = await _context.hajok.FindAsync(id);
            if (hajo != null)
            {
                Hajo = hajo;
                _context.hajok.Remove(Hajo);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

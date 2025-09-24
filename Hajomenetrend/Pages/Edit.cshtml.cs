using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Hajomenetrend.Data;
using Hajomenetrend.Models;

namespace Hajomenetrend.Pages
{
    public class EditModel : PageModel
    {
        private readonly Hajomenetrend.Data.HajoDbContext _context;

        public EditModel(Hajomenetrend.Data.HajoDbContext context)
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

            var hajo =  await _context.hajok.FirstOrDefaultAsync(m => m.Id == id);
            if (hajo == null)
            {
                return NotFound();
            }
            Hajo = hajo;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Hajo).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HajoExists(Hajo.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool HajoExists(int id)
        {
            return _context.hajok.Any(e => e.Id == id);
        }
    }
}

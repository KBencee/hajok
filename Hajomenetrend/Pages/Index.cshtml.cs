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
    public class IndexModel : PageModel
    {
        private readonly Hajomenetrend.Data.HajoDbContext _context;

        public IndexModel(Hajomenetrend.Data.HajoDbContext context)
        {
            _context = context;
        }

        public IList<Hajo> Hajo { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Hajo = await _context.hajok.ToListAsync();
        }
    }
}

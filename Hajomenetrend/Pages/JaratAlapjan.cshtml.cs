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
    public class JaratAlapjanModel : PageModel
    {
        private readonly Hajomenetrend.Data.HajoDbContext _context;

        public JaratAlapjanModel(Hajomenetrend.Data.HajoDbContext context)
        {
            _context = context;
        }
        [BindProperty(SupportsGet = true)]
        public string KivalasztottJarat {  get; set; }

        public IList<string> Jaratok { get; set; } = default!;
        public IList<Hajo> Hajo { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Jaratok = await _context.hajok
                .Select(x => x.Jarat)
                .OrderBy(x => x)
                .ToListAsync();

            Hajo = await _context.hajok
                .Where(x => x.Jarat == KivalasztottJarat)
                .ToListAsync();
        }
    }
}

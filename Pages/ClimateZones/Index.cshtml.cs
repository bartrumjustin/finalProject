using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using finalProject.Data;
using finalProject.Models;

namespace finalProject.Pages.ClimateZones
{
    public class IndexModel : PageModel
    {
        private readonly finalProject.Data.finalProjectContext _context;

        public IndexModel(finalProject.Data.finalProjectContext context)
        {
            _context = context;
        }

        public IList<ClimateZone> ClimateZone { get;set; } = default!;

        public async Task OnGetAsync()
        {
            ClimateZone = await _context.ClimateZones.ToListAsync();
        }
    }
}

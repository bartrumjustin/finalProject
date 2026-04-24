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
    public class DeleteModel : PageModel
    {
        private readonly finalProject.Data.finalProjectContext _context;

        public DeleteModel(finalProject.Data.finalProjectContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ClimateZone ClimateZone { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var climatezone = await _context.ClimateZones.FirstOrDefaultAsync(m => m.Id == id);

            if (climatezone is not null)
            {
                ClimateZone = climatezone;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var climatezone = await _context.ClimateZones.FindAsync(id);
            if (climatezone != null)
            {
                ClimateZone = climatezone;
                _context.ClimateZones.Remove(ClimateZone);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

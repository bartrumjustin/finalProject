using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using finalProject.Data;
using finalProject.Models;

namespace finalProject.Pages.Birds
{
    public class CreateModel : PageModel
    {
        private readonly finalProject.Data.finalProjectContext _context;

        public CreateModel(finalProject.Data.finalProjectContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["ClimateZoneId"] = new SelectList(_context.ClimateZones, "Id", "Name");
            return Page();
        }

        [BindProperty]
        public Bird Bird { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Birds.Add(Bird);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}

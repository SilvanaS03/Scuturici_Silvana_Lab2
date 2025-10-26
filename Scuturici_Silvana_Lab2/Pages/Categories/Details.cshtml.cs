using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Scuturici_Silvana_Lab2.Data;
using Scuturici_Silvana_Lab2.Pages.Models;

namespace Scuturici_Silvana_Lab2.Pages.Categories
{
    public class DetailsModel : PageModel
    {
        private readonly Scuturici_Silvana_Lab2.Data.Scuturici_Silvana_Lab2Context _context;

        public DetailsModel(Scuturici_Silvana_Lab2.Data.Scuturici_Silvana_Lab2Context context)
        {
            _context = context;
        }

        public Category Category { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Category.FirstOrDefaultAsync(m => m.ID == id);
            if (category == null)
            {
                return NotFound();
            }
            else
            {
                Category = category;
            }
            return Page();
        }
    }
}

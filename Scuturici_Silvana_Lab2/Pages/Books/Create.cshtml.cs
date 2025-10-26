using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Scuturici_Silvana_Lab2.Data;
using Scuturici_Silvana_Lab2.Pages.Models;

namespace Scuturici_Silvana_Lab2.Pages.Books
{
    public class CreateModel : PageModel
    {
        private readonly Scuturici_Silvana_Lab2Context _context;

        public CreateModel(Scuturici_Silvana_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public IActionResult OnGet()
        {
            // Dropdown PUBLISHER
            ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName");

            // Dropdown AUTHOR (FullName = FirstName + LastName)
            var authors = _context.Author
                .Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName })
                .ToList();
            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName");

            return Page();
        }

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Repopulează dropdown-urile când reafișezi pagina
                ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName", Book.PublisherID);

                var authors = _context.Author
                    .Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName })
                    .ToList();
                ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName", Book.AuthorID);

                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}

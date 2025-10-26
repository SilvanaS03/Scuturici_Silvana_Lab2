using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Scuturici_Silvana_Lab2.Data;
using Scuturici_Silvana_Lab2.Pages.Models;

namespace Scuturici_Silvana_Lab2.Pages.Books
{
    public class CreateModel : BookCategoriesPageModel
    {
        private readonly Scuturici_Silvana_Lab2Context _context;
        public CreateModel(Scuturici_Silvana_Lab2Context context) => _context = context;

        [BindProperty]
        public Book Book { get; set; } = new Book();

        public IActionResult OnGet()
        {
            // listă de checkbox-uri
            var empty = new Book { BookCategories = new List<BookCategory>() };
            PopulateAssignedCategoryData(_context, empty);

            ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName");
            ViewData["AuthorID"] = new SelectList(
                _context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }).ToList(),
                "ID", "FullName");
            return Page();
        }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostAsync(string[] selectedCategories)
        {
            // inițializează colecția înainte de a adăuga categorii
            Book.BookCategories = new List<BookCategory>();

            if (selectedCategories != null && selectedCategories.Length > 0)
            {
                foreach (var catId in selectedCategories)
                {
                    Book.BookCategories.Add(new BookCategory
                    {
                        CategoryID = int.Parse(catId)
                    });
                }
            }

            if (!ModelState.IsValid)
            {
                // refacem listele pt. reafișare
                PopulateAssignedCategoryData(_context, Book);
                ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName", Book.PublisherID);
                ViewData["AuthorID"] = new SelectList(
                    _context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }).ToList(),
                    "ID", "FullName", Book.AuthorID);
                return Page();
            }

            _context.Book.Add(Book);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}



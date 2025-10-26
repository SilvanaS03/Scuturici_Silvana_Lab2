using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Scuturici_Silvana_Lab2.Data;
using Scuturici_Silvana_Lab2.Pages.Models;

namespace Scuturici_Silvana_Lab2.Pages.Books
{
    public class EditModel : BookCategoriesPageModel
    {
        private readonly Scuturici_Silvana_Lab2Context _context;
        public EditModel(Scuturici_Silvana_Lab2Context context) => _context = context;

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null) return NotFound();

            PopulateAssignedCategoryData(_context, Book);
            ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName", Book.PublisherID);
            ViewData["AuthorID"] = new SelectList(
                _context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }).ToList(),
                "ID", "FullName", Book.AuthorID);
            return Page();
        }

        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
        {
            if (id == null) return NotFound();

            var bookToUpdate = await _context.Book
                .Include(b => b.BookCategories)
                .FirstOrDefaultAsync(b => b.ID == id);

            if (bookToUpdate == null) return NotFound();

            // actualizează câmpurile simple din formular (folosim [BindProperty] Book)
            bookToUpdate.Title = Book.Title;
            bookToUpdate.Price = Book.Price;
            bookToUpdate.PublishingDate = Book.PublishingDate;
            bookToUpdate.PublisherID = Book.PublisherID;
            bookToUpdate.AuthorID = Book.AuthorID;

            // sincronizează categoriile bifate
            UpdateBookCategories(_context, selectedCategories, bookToUpdate);

            if (!ModelState.IsValid)
            {
                PopulateAssignedCategoryData(_context, bookToUpdate);
                ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName", bookToUpdate.PublisherID);
                ViewData["AuthorID"] = new SelectList(
                    _context.Author.Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName }).ToList(),
                    "ID", "FullName", bookToUpdate.AuthorID);
                return Page();
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");
        }
    }
}


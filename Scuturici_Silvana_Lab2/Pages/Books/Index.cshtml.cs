using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Scuturici_Silvana_Lab2.Data;
using Scuturici_Silvana_Lab2.Pages.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Scuturici_Silvana_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Scuturici_Silvana_Lab2Context _context;

        public IndexModel(Scuturici_Silvana_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

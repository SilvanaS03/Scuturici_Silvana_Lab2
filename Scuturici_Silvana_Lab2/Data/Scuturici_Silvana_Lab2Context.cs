using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Scuturici_Silvana_Lab2.Pages.Models;

namespace Scuturici_Silvana_Lab2.Data
{
    public class Scuturici_Silvana_Lab2Context : DbContext
    {
        public Scuturici_Silvana_Lab2Context (DbContextOptions<Scuturici_Silvana_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Scuturici_Silvana_Lab2.Pages.Models.Book> Book { get; set; } = default!;
        public DbSet<Scuturici_Silvana_Lab2.Pages.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Scuturici_Silvana_Lab2.Pages.Models.Category> Category { get; set; } = default!;

    }
}

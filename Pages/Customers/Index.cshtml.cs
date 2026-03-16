using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Hotel19706779.Data;
using Hotel19706779.Models;

namespace Hotel19706779.Pages.Customers
{
    public class IndexModel : PageModel
    {
        private readonly Hotel19706779.Data.ApplicationDbContext _context;

        public IndexModel(Hotel19706779.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Customer> Customer { get;set; }

        public async Task OnGetAsync()
        {
            Customer = await _context.Customer.ToListAsync();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Hotel19706779.Data;
using Hotel19706779.Models;
using System.Security.Claims;

namespace Hotel19706779.Pages.Bookings
{
    public class IndexModel : PageModel
    {
        private readonly Hotel19706779.Data.ApplicationDbContext _context;

        public IndexModel(Hotel19706779.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Booking> Booking { get; set; }
        public async Task<IActionResult> OnGetAsync(string sortOrder)
        {
            string _email = User.FindFirst(ClaimTypes.Name).Value;

            if (String.IsNullOrEmpty(sortOrder))
            {
                // When the Index page is loaded for the first time, the sortOrder is empty.
                // By default, the movies should be displayed in the order of title_asc.
                sortOrder = "check_in_asc";
            }

            // Prepare the query for getting the entire list of movies.
            // Convert the data type from DbSet<Movie> to IQueryable<Movie>
            var BOOKINGS = (IQueryable<Booking>)_context.Booking;

            // Sort the movies by specified order
            switch (sortOrder)
            {
                case "check_in_asc":
                    BOOKINGS = BOOKINGS.OrderBy(b => b.CheckIn);
                    break;
                case "check_in_desc":
                    BOOKINGS = BOOKINGS.OrderByDescending(b => b.CheckIn);
                    break;
                case "price_asc":
                    BOOKINGS = BOOKINGS.OrderBy(b => (double)b.Cost);
                    break;
                case "price_desc":
                    BOOKINGS = BOOKINGS.OrderByDescending(b => (double)b.Cost);
                    break;
            }
            
            // Deciding the query string (sortOrder=xxx) to include in the heading links
            // for Title and Price respectively.
            // They specify the next display order if a heading link is clicked. 
            // Store them in ViewData dictionary to pass them to View.
            ViewData["NextCheckInOrder"] = sortOrder != "check_in_asc" ? "check_in_asc" : "check_in_desc";
            ViewData["NextPriceOrder"] = sortOrder != "price_asc" ? "price_asc" : "price_desc";

            // Access database to execute the query prepared above
            // Assign the returned movie list to the Movie property of this PageModel class
            Booking = await BOOKINGS.AsNoTracking().Include(b => b.TheCustomer).Include(b => b.TheRoom).Where(b => b.CustomerEmail == _email).ToListAsync();

            return Page();
        }
    }
}

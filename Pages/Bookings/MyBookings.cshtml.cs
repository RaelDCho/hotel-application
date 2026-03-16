using Hotel19706779.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Hotel19706779.Pages.Bookings
{
    public class MyBookingsModel : PageModel
    {
        [Authorize(Roles = "Customers")]
        public class MyDetailsModel : PageModel
        {
            private readonly Hotel19706779.Data.ApplicationDbContext _context;

            public MyDetailsModel(Hotel19706779.Data.ApplicationDbContext context)
            {
                _context = context;
            }

            [BindProperty]
            public MyBookingsViewModel Myself { get; set; }

            public async Task<IActionResult> OnGetAsync()
            {
                string _email = User.FindFirst(ClaimTypes.Name).Value;

                Customer customer = await _context.Customer.FirstOrDefaultAsync(c => c.Email == _email);

                if (customer != null)
                {
                    // The user has been created in the database
                    ViewData["ExistInDB"] = "true";
                    Myself = new MyBookingsViewModel
                    {
                        // Retrieve his/her details for display in the web form
                        GivenName = customer.GivenName,
                        Surname = customer.Surname,
                    };
                }
                else
                {
                    ViewData["ExistInDB"] = "false";
                }
                return Page();
            }




        }
    }
}

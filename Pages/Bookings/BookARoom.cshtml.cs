using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Hotel19706779.Models;
using System.Security.Claims;

namespace Hotel19706779.Pages.Bookings
{
    public class BookARoomModel : PageModel
    {
        private readonly Hotel19706779.Data.ApplicationDbContext _context;
        public BookARoomModel(Hotel19706779.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public BookRoom BookRoomInput { get; set; }

        /*
        public async Task<IActionResult> OnGetAsync()
        {
            string _email = User.FindFirst(ClaimTypes.Name).Value;

            Customer customer = await _context.Customer.FirstOrDefaultAsync(c => c.Email == _email);

            if (customer != null)
            {
                // The user has been created in the database
                ViewData["ExistInDB"] = "true";
            }
            else
            {
                ViewData["ExistInDB"] = "false";
            }
            return Page();
        }
        */



        //public IList<Room> DiffRoomsList { get; set; }

        public async Task<IActionResult> OnPostAsync()
        {
            string _email = User.FindFirst(ClaimTypes.Name).Value;

            // prepare the parameters to be inserted into the query
            var theID = new SqliteParameter("ID", BookRoomInput.roomID);
            var i = new SqliteParameter("InDate", BookRoomInput.inDate);
            var o = new SqliteParameter("OutDate", BookRoomInput.outDate);

            // Use placeholders as the parameters
            //var diffRooms = _context.Room.FromSqlRaw("SELECT * FROM Room WHERE BedCount = @amount", amount);
            /*
            var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE [Room].ID = @ID AND (@OutDate < [Booking].CheckIn OR @InDate > [Booking].Checkout)", theID, i, o);
            */

            var roomExists = _context.Room.FromSqlRaw("SELECT * FROM [Room] WHERE [Room].ID = @ID", theID);

            // Check if room even exists before query
            if (!roomExists.Any())
            {
                ViewData["NoRoom"] = "True";
                return Page();
            }



            var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM [Room] " +
                "INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID" +
                " WHERE [Room].ID = @ID AND [Room].ID "
                + "NOT IN "
                + "(SELECT [Room].ID FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE (@OutDate > [Booking].CheckIn AND @InDate < [Booking].CheckOut))", theID, i, o);

            /*
            var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE ([Room].Bedcount = @Amount) AND ([Booking].Checkout <= @InDate OR @OutDate <= [Booking].CheckIn)", a, i, o);
            */

            /*
                        var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
            + " WHERE Bedcount = @Amount NOT IN (SELECT [Room].ID from [Booking] INNER JOIN [Room] ON "
            + "[Room].ID = [Booking].RoomID WHERE ([Booking].Checkout <= @InDate OR @OutDate <= [Booking].CheckIn))", a, i, o);*/

            var totalDays = (BookRoomInput.outDate - BookRoomInput.inDate).Days;
            // Get room for cost
            Room room = await _context.Room.FirstOrDefaultAsync(r => r.ID == BookRoomInput.roomID);
            Customer customer = await _context.Customer.FirstOrDefaultAsync(c => c.Email == _email);

            // If the time is availible
            if (!diffRooms.Any())
            {
                ViewData["SuccessDB"] = "False";
                return Page();
            }

            //DiffRoomsList = await diffRooms.ToListAsync();
            // invoke the content file

            Booking booking = new Booking();
            booking.RoomID = BookRoomInput.roomID;
            booking.CustomerEmail = _email;
            booking.CheckIn = BookRoomInput.inDate;
            booking.CheckOut = BookRoomInput.outDate;
            booking.Cost = totalDays * room.Price;
            booking.TheRoom = room;
            booking.TheCustomer = customer;

            // Add to database
            
            ViewData["SuccessDB"] = "Success";

            // Sending data for display
            ViewData["RoomID"] = BookRoomInput.roomID;
            ViewData["Level"] = room.Level;
            ViewData["CheckIn"] = BookRoomInput.inDate;
            ViewData["CheckOut"] = BookRoomInput.outDate;
            ViewData["Cost"] = totalDays * room.Price;
            _context.Booking.Add(booking);
            await _context.SaveChangesAsync();

            return Page();
        }
    }
}

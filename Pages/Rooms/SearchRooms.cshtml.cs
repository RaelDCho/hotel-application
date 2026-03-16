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
using Microsoft.AspNetCore.Authorization;



namespace Hotel19706779.Pages.Rooms
{
    public class SearchRoomsModel : PageModel
    {
        private readonly Hotel19706779.Data.ApplicationDbContext _context;

        public SearchRoomsModel(Hotel19706779.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        // need 'using <ProjectName>.Models'
        public RoomSearch RoomSearchInput { get; set; }

        public IList<Room> DiffRooms { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // prepare the parameters to be inserted into the query
            var a = new SqliteParameter("Amount", RoomSearchInput.beds);
            var i = new SqliteParameter("InDate", RoomSearchInput.inDate);
            var o = new SqliteParameter("OutDate", RoomSearchInput.outDate);

            // Use placeholders as the parameters
            //var diffRooms = _context.Room.FromSqlRaw("SELECT * FROM Room WHERE BedCount = @amount", amount);

            /* 2ND LATEST
            var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE [Room].Bedcount = @Amount AND (@OutDate < [Booking].CheckIn OR @InDate > [Booking].Checkout)", a, i, o);
            */

            /* LATEST
            var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
            + " WHERE ([Room].Bedcount = @Amount) AND (@OutDate NOT BETWEEN [Booking].CheckIn AND [Booking].Checkout) AND (@InDate NOT BETWEEN [Booking].CheckIn AND [Booking].Checkout)", a, i, o);
            */

            /*
            var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM "
                + "[Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE ([Room].Bedcount = @Amount) AND [Room].ID NOT IN (SELECT [Room].ID FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE (@OutDate BETWEEN [Booking].CheckIn AND [Booking].Checkout) OR (@InDate BETWEEN [Booking].CheckIn AND [Booking].Checkout))", a, i, o);
            */

            var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM "
                + "[Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE [Room].Bedcount = @Amount AND [Room].ID "
                + "NOT IN "
                + "(SELECT [Room].ID FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE (@OutDate > [Booking].CheckIn AND @InDate < [Booking].CheckOut))", a, i, o);


            /*
            var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
                + " WHERE ([Room].Bedcount = @Amount) AND ([Booking].Checkout <= @InDate OR @OutDate <= [Booking].CheckIn)", a, i, o);
            */

            /*
                        var diffRooms = _context.Room.FromSqlRaw("SELECT [Room].* FROM [Room] INNER JOIN [Booking] ON [Room].ID = [Booking].RoomID"
            + " WHERE Bedcount = @Amount NOT IN (SELECT [Room].ID from [Booking] INNER JOIN [Room] ON "
            + "[Room].ID = [Booking].RoomID WHERE ([Booking].Checkout <= @InDate OR @OutDate <= [Booking].CheckIn))", a, i, o);*/

            //.Select(mo => new Movie { ID = mo.ID, Genre = mo.Genre, Price = mo.Price, ReleaseDate = mo.ReleaseDate, Title = mo.Title });

            // Run the query and save the results in DiffMovies for passing to content file
            DiffRooms = await diffRooms.ToListAsync();

            // invoke the content file
            return Page();
        }
    }
}

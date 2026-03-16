using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel19706779.Models
{
    public class Room
    {
        // Primary Key
        public int ID { get; set; }

        // Level of room
        [Required(ErrorMessage = "Level cannot be left empty!")]
        [Display(Name = "Floor Level")]
        [RegularExpression(@"[G123]{1}", ErrorMessage = "Level can only be G, 1, 2 or 3!")]
        public string Level { get; set; }

        // Bed count
        [Required(ErrorMessage = "Bed Count cannot be left empty!")]
        [Display(Name = "Bed Count")]
        [RegularExpression(@"[1-3]{1}", ErrorMessage = "Bed Count can only be 1, 2 or 3!")]
        [Range(1, 3, ErrorMessage = "Bed Count can only be 1, 2 or 3!")]
        public int BedCount { get; set; }

        // Captain Price per night ;)
        [Required(ErrorMessage = "Total Cost cannot be left empty!")]
        [Display(Name = "Total Cost")]
        [DataType(DataType.Currency)]
        [Range(50, 200, ErrorMessage = "Total Price must be between $50-$200")]
        public decimal Price { get; set; }

        // Navigation Properties
        public ICollection<Booking> TheBookings { get; set; }
    }
}

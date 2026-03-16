using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel19706779.Models
{
    public class Booking
    {
        // Primary key
        public int ID { get; set; }

        // Foreign key - Room.cs
        public int RoomID { get; set; }

        // Foreign key - Customer.cs
        [Display(Name = "Email")]
        public string CustomerEmail { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Check In")]
        public DateTime CheckIn { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Check Out")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime CheckOut { get; set; }

        [DataType(DataType.Currency)]
        [Display(Name = "Total Cost")]
        public decimal Cost { get; set; }

        // Navigation Properties
        [Display(Name = "Room Number")]
        public Room TheRoom { get; set; }

        [Display(Name = "Customer Email")]
        public Customer TheCustomer { get; set; }
    }
}

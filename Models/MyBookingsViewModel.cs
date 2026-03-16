using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel19706779.Models
{
    public class MyBookingsViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        [RegularExpression(@"[A-Z][a-z'-]{1,19}")]
        public string GivenName { get; set; }

        [Required, Display(Name = "Last Name")]
        [RegularExpression(@"[A-Z][a-z'-]{1,19}")]
        public string Surname { get; set; }

        [NotMapped] // not mapping this property to database, but exist in memory
        public string FullName => $"{GivenName} {Surname}";

        [Required(ErrorMessage = "In date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Check In")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime inDate { get; set; }

        [Required(ErrorMessage = "Out date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Check Out")]
        [DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime outDate { get; set; }

        public int RoomID { get; set; }
    }
}

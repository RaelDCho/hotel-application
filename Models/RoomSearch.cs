using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;


namespace Hotel19706779.Models
{
    public class RoomSearch
    {
        [Required(ErrorMessage = "Must be a number")]
        [RegularExpression(@"^[0-9]$")]
        [Display(Name = "Beds")]
        public string beds { get; set; }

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
    }
}

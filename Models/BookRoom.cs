using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel19706779.Models
{
    public class BookRoom
    {
        [Required(ErrorMessage = "ID is required")]
        [Range(1, 16, ErrorMessage = "Value must be between 1 and 16")]
        [Display(Name = "ID")]
        public int roomID { get; set; }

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
        public string CustomerEmail { get; set; }
        public int level { get; set; }
        public int cost { get; set; }
    }
}

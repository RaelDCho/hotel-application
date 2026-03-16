using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel19706779.Models
{
    public class CustomerViewModel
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

        [MinLength(4, ErrorMessage = "Must be four digits!")]
        [MaxLength(4, ErrorMessage = "Must be four digits!")]
        [RegularExpression(@"[0-9]{4}", ErrorMessage = "Must be four digits!")]
        public string Postcode { get; set; }
    }
}

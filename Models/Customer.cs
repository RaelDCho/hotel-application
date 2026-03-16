using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Hotel19706779.Models
{
    public class Customer
    {
        // Primary key
        [Key, Required(ErrorMessage = "Email cannot be left empty!")]
        [DataType(DataType.EmailAddress)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Surname cannot be left empty!")]
        [MinLength(2, ErrorMessage = "Must be between 2 and 20 characters!")]
        [MaxLength(20, ErrorMessage = "Must be between 2 and 20 characters!")]
        [RegularExpression(@"[A-Z][a-z-']{1,19}", ErrorMessage = "Must only contain letters, \"-\" and \"'\"!")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Given Name cannot be left empty!")]
        [MinLength(2, ErrorMessage = "Must be between 2 and 20 characters!")]
        [MaxLength(20, ErrorMessage = "Must be between 2 and 20 characters!")]
        [RegularExpression(@"[A-Z][a-z-']{1,19}", ErrorMessage = "Must only contain letters, \"-\" and \"'\"!")]
        [Display (Name = "First Name")]
        public string GivenName { get; set; }

        [Required(ErrorMessage = "Postcode cannot be left empty!")]
        [MinLength(4, ErrorMessage = "Must be four digits!")]
        [MaxLength(4, ErrorMessage = "Must be four digits!")]
        [RegularExpression(@"[0-9]{4}", ErrorMessage = "Must be four digits!")]
        public string Postcode { get; set; }

        public ICollection<Booking> TheBookings { get; set; }
    }
}

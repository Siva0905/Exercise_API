using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPIRepoExample.Models
{
    [Table("Customer")]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [Required(ErrorMessage ="Name is Required")]
        [StringLength(50)]

        public string Name { get; set; }

        [Required(ErrorMessage ="City is Required")]
        [StringLength(50)]
        public string City { get; set; }
        [Required]
        [StringLength(100)]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        public string Email { get; set; }
        [Required]
        [Range(10000,1000000,ErrorMessage ="OD Limit must be within range")]
        public double ODLimit { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace FirstASP.Models
{
    public class ClsCustomer
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public int age { get; set; }
    }
}

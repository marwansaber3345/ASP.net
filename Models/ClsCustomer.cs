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
        [Required]
        [StringLength(256)]
        [EmailAddress]
        public string Email { get; set; }
        [Range(1,120)]
        public int age { get; set; }
    }
}

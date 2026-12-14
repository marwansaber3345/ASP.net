using System.ComponentModel.DataAnnotations;

namespace FirstASP.Models
{
    public class item
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public decimal Price { get; set; }

        public DateTime CreatedDate { get; set; }=DateTime.Now;
    }
}

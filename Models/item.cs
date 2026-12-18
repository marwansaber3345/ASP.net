using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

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

        [ForeignKey(nameof(Category))]
        public int? Categoryid { get; set; }
        public ClsCategory? Category { get; set; }
    }
}

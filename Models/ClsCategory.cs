using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FirstASP.Models
{
    public class ClsCategory
    {
        [Key]
        public int id { get; set; }
        [Required]
        [StringLength(60)]
        [Column("Name",TypeName ="nvarchar(60)")]
        public string Name { get; set; }

        public ICollection<item> items { get; set; } = new List<item>();
    }
}

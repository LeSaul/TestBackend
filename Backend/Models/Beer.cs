using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Backend.Models
{
    public class Beer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int BeerId { get; set; }

        public string Name { get; set; }

        [Column(TypeName ="decimal(5,2)")]
        public decimal Alcohol { get; set; }

        [ForeignKey("BrandId")]
        public int BrandId { get; set; }

        public Brand? Brand { get; set; }
    }
}

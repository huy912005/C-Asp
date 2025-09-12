using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Range(1,101)]
        public int DisplayOrder { get; set; }
        public DateTime CreatedDateTime { get; set; }
    }
}

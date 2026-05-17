using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace di_app.Models
{
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public string? Title { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string? Author { get; set; }
        [Required]
        [ForeignKey("Student")]
        public int StudentId { get; set; }
        virtual public Student? Student { get; set; }
    }
}


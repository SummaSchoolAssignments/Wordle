using System.ComponentModel.DataAnnotations;

namespace Wordle.Models
{
    public class Word
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Letters { get; set; } = string.Empty;

        [Required]
        public int Length { get; set; }

        [Required]
        public DateTime Created { get; set; }

        public int TimesGuessed { get; set; }
    }
}
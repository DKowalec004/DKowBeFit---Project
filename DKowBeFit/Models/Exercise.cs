using System.ComponentModel.DataAnnotations;

namespace DKowBeFit.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

    }

}


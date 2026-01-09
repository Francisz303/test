using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class ExerciseType
    {
        public int Id { get; set; }
        [MaxLength(100)]
        [Display(Name = "Exercise name")]
        public string Name { get; set; }
      
    }
}

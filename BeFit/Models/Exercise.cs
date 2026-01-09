using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        [Display(Name = "Load in Kg")]
        public float Load { get; set; }
        [Display(Name = "Number of series")]
        public int SeriesCount { get; set; }
        [Display(Name = "Number of repetitions in a series")]
        public int SeriesRepeatCount { get; set; }

        [Display(Name = "Exercise type")]
        public int ExerciseTypeId { get; set; }
        [Display(Name = "Exercise type")]
        public virtual ExerciseType? ExerciseType { get; set; }

        [Display(Name = "Training session")]
        public int TrainingSessionId { get; set; }
        [Display(Name = "Training session")]
        public virtual TrainingSession? TrainingSession { get; set; }
    }
}

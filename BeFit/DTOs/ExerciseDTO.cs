using BeFit.Models;
using System.ComponentModel.DataAnnotations;

namespace BeFit.DTOs
{
    public class ExerciseDTO
    {
        public int Id { get; set; }
      
        public float Load { get; set; }
   
        public int SeriesCount { get; set; }
    
        public int SeriesRepeatCount { get; set; }

 
        public int ExerciseTypeId { get; set; }
       
        public virtual ExerciseType? ExerciseType { get; set; }

   
        public int TrainingSessionId { get; set; }
       
        public virtual TrainingSession? TrainingSession { get; set; }
    

        public ExerciseDTO() { }    

        public ExerciseDTO(Exercise exercise)
        {
           Id = exercise.Id;
           Load = exercise.Load;
           SeriesCount = exercise.SeriesCount;
           SeriesRepeatCount = exercise.SeriesRepeatCount;

        }

        

    }
}

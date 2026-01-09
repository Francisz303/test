using System.ComponentModel.DataAnnotations;
using BeFit.Models;

namespace BeFit.DTOs
{
    public class TrainingSessionDTO
    {
        public int Id { get; set; }
   
        public DateTime StartDate { get; set; }
      
        public DateTime EndDate { get; set; }
       
        public string CreatedById { get; set; }
        
        public virtual AppUser? CreatedBy { get; set; }
        public TrainingSessionDTO() { }

        public TrainingSessionDTO(TrainingSession trainingSession)
        {
            Id = trainingSession.Id;
            StartDate = trainingSession.StartDate;
            EndDate = trainingSession.EndDate;
        }
    }
}

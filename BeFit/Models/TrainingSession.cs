using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class TrainingSession
    {
        public int Id { get; set; }
        [Display(Name = "Training start date and time")]
        public DateTime StartDate { get; set; }
        [Display(Name = "Training end date and time")]
        public DateTime EndDate { get; set; }
        [Display(Name = "Created by")]
        public string CreatedById { get; set; }
        [Display(Name = "Created by")]
        public virtual AppUser? CreatedBy { get; set; }
    }
}

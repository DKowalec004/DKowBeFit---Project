using System.ComponentModel.DataAnnotations;

namespace DKowBeFit.Models
{
    public class SessionInfo
    {
        public int Id { get; set; }
        [Display(Name = "Exercise")]
        public int ExerciseId { get; set; }
        [Display(Name = "Exercise")]
        public virtual Exercise? Exercise { get; set; }
        [Display(Name = "Session")]
        public int SessionId { get; set; }
        [Display(Name = "Session")]
        public virtual Session? Session { get; set; }

        public int Weight { get; set; }
        public int SeriesNum { get; set; }  
        public int Repeats { get; set; }
        public string CreatedById { get; set; }
        [Display(Name = "CreatedBy")]
        public virtual AppUser? CreatedBy { get; set; }
    }
}

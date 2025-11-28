using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace DKowBeFit.Models
{
    public class Session
    {
        public int Id {  get; set; }
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime StartTime { get; set; }
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime EndTime { get; set; }
        public string CreatedById { get; set; }
        [Display (Name = "CreatedBy")]
        public virtual AppUser? CreatedBy { get; set; }
    }
}

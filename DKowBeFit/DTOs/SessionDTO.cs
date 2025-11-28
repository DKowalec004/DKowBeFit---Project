using DKowBeFit.Models;
using System.ComponentModel.DataAnnotations;

namespace DKowBeFit.DTOs
{
    public class SessionDTO
    {
        public int Id { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime StartTime { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}")]
        public DateTime EndTime { get; set; }

        public SessionDTO() { }
        public SessionDTO(Session session)
        {
            Id = session.Id;
            StartTime = session.StartTime;
            EndTime = session.EndTime;
        }
    }
}

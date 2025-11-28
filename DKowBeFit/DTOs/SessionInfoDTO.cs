using DKowBeFit.Models;
using System.ComponentModel.DataAnnotations;

namespace DKowBeFit.DTOs
{
    public class SessionInfoDTO
    {
        public int Id { get; set; }
        public int ExerciseId { get; set; }
        public int SessionId { get; set; }

        public int Weight { get; set; }
        public int SeriesNum { get; set; }
        public int Repeats { get; set; }
        
        public SessionInfoDTO() { }
        public SessionInfoDTO(SessionInfo sessionInfo)
        {
            Id = sessionInfo.Id;
            ExerciseId = sessionInfo.ExerciseId;
            SessionId = sessionInfo.SessionId;
            Weight = sessionInfo.Weight;
            SeriesNum = sessionInfo.SeriesNum;
            Repeats = sessionInfo.Repeats;
        }
    }
}

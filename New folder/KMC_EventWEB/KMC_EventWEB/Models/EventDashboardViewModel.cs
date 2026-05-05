using System.Collections.Generic;

namespace KMC_EventWEB.Models
{
    public class EventDashboardViewModel
    {
        public List<Event> Events { get; set; } = new List<Event>();

        // Participant ලැයිස්තුව සඳහා පහළ ඇති Class එක පාවිච්චි වේ
        public List<ParticipantViewModel> Participants { get; set; } = new List<ParticipantViewModel>();
    }

    // Participant දත්ත තාවකාලිකව රඳවා ගැනීමට මෙය එක් කරන්න
    public class ParticipantViewModel
    {
        public string Name { get; set; } = string.Empty;
        public int EventId { get; set; }
    }
}
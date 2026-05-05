using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace Event_Orginizer.Controllers
{
    public class EventsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiBaseUrl = "https://localhost:7072/api/Events";

        public EventsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(_apiBaseUrl);

            if (response.IsSuccessStatusCode)
            {
                var jsonData = await response.Content.ReadAsStringAsync();

                // 1. JSON එක ලිස්ට් එකකට හරවමු (Null නම් හිස් ලිස්ට් එකක් ගනී)
                var allEvents = JsonConvert.DeserializeObject<List<KMC_EventWEB.Models.Event>>(jsonData)
                               ?? new List<KMC_EventWEB.Models.Event>();

                string currentUserName = User.Identity?.Name ?? "kavishka";

                // 2. User අනුව Filter කිරීම (e != null චෙක් එක Warning එක නැති කරයි)
                var myEvents = allEvents.Where(e => e != null && e.CreatedBy == currentUserName).ToList();

                // 3. ViewModel එකට දත්ත යැවීම
                var viewModel = new KMC_EventWEB.Models.EventDashboardViewModel
                {
                    Events = myEvents,
                    // පරීක්ෂා කිරීම සඳහා දැනට හිස් Participants ලැයිස්තුවක් යවමු
                    Participants = new List<KMC_EventWEB.Models.ParticipantViewModel>()
                };

                return View(viewModel);
            }

            return View(new KMC_EventWEB.Models.EventDashboardViewModel());
        }

        // 2. CREATE EVENT (POST)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrganizerEventViewModel? newEvent)
        {
            if (newEvent == null) return BadRequest("Event data is required.");

            var client = _httpClientFactory.CreateClient();
            var json = JsonConvert.SerializeObject(newEvent);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(_apiBaseUrl, content);

            if (response.IsSuccessStatusCode) return Ok();
            return BadRequest("API එකට දත්ත යැවීමට නොහැකි විය.");
        }

        public class OrganizerEventViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public DateTime Date { get; set; }
            public string Location { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
            public string CreatedBy { get; set; } = string.Empty;
            public string Visibility { get; set; } = "Public";
        }
    }
}
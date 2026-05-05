using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using KMC_EventWEB.Models;

namespace KMC_EventWEB.Controllers
{
    public class EventsController : Controller
    {
        private readonly HttpClient _httpClient;

        // API Port එක 7072 ලෙස ඇත. අවශ්‍ය නම් ඔබේ Port එකට වෙනස් කරන්න.
        private readonly string apiBaseUrl = "https://localhost:7072/api/Events";
        private readonly string participantApiUrl = "https://localhost:7072/api/Participants";

        public EventsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // ==========================================
        // 1. DASHBOARD (ප්‍රධාන Error එකට විසඳුම මෙතනයි)
        // ==========================================
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync(apiBaseUrl);

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadAsStringAsync();

                // API එකෙන් එන JSON එක Event List එකකට හරවමු
                var allEvents = JsonConvert.DeserializeObject<List<Event>>(data) ?? new List<Event>();

                // Public Visibility තියෙන ඒව විතරක් Filter කරමු
                var publicEvents = allEvents.Where(e => e != null && e.Visibility == "Public").ToList();

                // 🔥 මාරම වැදගත්: View එක ඉල්ලන ViewModel එක මෙන්න මෙහෙම හදන්න ඕනේ
                var viewModel = new EventDashboardViewModel
                {
                    Events = publicEvents,
                    Participants = new List<ParticipantViewModel>() // දැනට හිස්ව තබමු
                };

                return View(viewModel); // දැන් View එකට නිවැරදි වර්ගයේ දත්ත ලැබෙනවා
            }

            // දත්ත නැතිනම් හිස් ViewModel එකක් යවන්න
            return View(new EventDashboardViewModel());
        }

        // ==========================================
        // 2. CREATE EVENT
        // ==========================================
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Event newEvent)
        {
            if (!ModelState.IsValid) return View(newEvent);

            var json = JsonConvert.SerializeObject(newEvent);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(apiBaseUrl, content);
            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            ModelState.AddModelError("", "Event එක සුරැකීමට නොහැකි විය.");
            return View(newEvent);
        }

        // ==========================================
        // 3. EDIT EVENT
        // ==========================================
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"{apiBaseUrl}/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var data = await response.Content.ReadAsStringAsync();
            return View(JsonConvert.DeserializeObject<Event>(data));
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Event updatedEvent)
        {
            updatedEvent.Id = id;
            var json = JsonConvert.SerializeObject(updatedEvent);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"{apiBaseUrl}/{id}", content);
            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            return View(updatedEvent);
        }

        // ==========================================
        // 4. REGISTER FOR AN EVENT (User Side)
        // ==========================================
        public async Task<IActionResult> Register()
        {
            var response = await _httpClient.GetAsync(apiBaseUrl);
            var data = await response.Content.ReadAsStringAsync();

            var events = JsonConvert.DeserializeObject<List<Event>>(data) ?? new List<Event>();
            ViewBag.Events = events.Where(e => e.Visibility == "Public").ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Participant p)
        {
            var json = JsonConvert.SerializeObject(p);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(participantApiUrl, content);
            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            return View(p);
        }

        // ==========================================
        // 5. DELETE EVENT
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"{apiBaseUrl}/{id}");
            return RedirectToAction("Index");
        }
    }
}
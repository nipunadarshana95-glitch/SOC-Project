using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using KMC_EventWEB.Models;

namespace KMC_EventWEB.Controllers
{
    public class EventsController : Controller
    {
        private readonly HttpClient _httpClient;

        // API URLs
        private readonly string apiBaseUrl = "https://localhost:7072/api/Events";
        private readonly string participantApiUrl = "https://localhost:7072/api/Participants";

        public EventsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // 1. DASHBOARD (MAIN PAGE)
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync(apiBaseUrl);

            if (!response.IsSuccessStatusCode)
            {
                return View(new EventDashboardViewModel());
            }

            var data = await response.Content.ReadAsStringAsync();
            var eventList = JsonConvert.DeserializeObject<List<Event>>(data);

            var viewModel = new EventDashboardViewModel
            {
                Events = eventList ?? new List<Event>()
            };

            return View(viewModel);
        }

        // 2. CREATE EVENT (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 2. CREATE EVENT (POST)
        [HttpPost]
        public async Task<IActionResult> Create(Event newEvent)
        {
            if (!ModelState.IsValid)
                return View(newEvent);

            var json = JsonConvert.SerializeObject(newEvent);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(apiBaseUrl, content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            ModelState.AddModelError("", "Event එක save කරගන්න බැරි වුණා.");
            return View(newEvent);
        }

        // 3. EDIT EVENT (GET)
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync($"{apiBaseUrl}/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var data = await response.Content.ReadAsStringAsync();
            var eventObj = JsonConvert.DeserializeObject<Event>(data);

            return View(eventObj);
        }

        // 3. EDIT EVENT (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Event updatedEvent)
        {
            updatedEvent.Id = id;

            var json = JsonConvert.SerializeObject(updatedEvent);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await _httpClient.PutAsync($"{apiBaseUrl}/{id}", content);

            return RedirectToAction("Index");
        }

        // 4. REGISTER (GET)
        public async Task<IActionResult> Register()
        {
            var response = await _httpClient.GetAsync(apiBaseUrl);
            var data = await response.Content.ReadAsStringAsync();

            var events = JsonConvert.DeserializeObject<List<Event>>(data) ?? new List<Event>();

            // Only Public Events
            ViewBag.Events = events.Where(e => e.Visibility == "Public").ToList();

            return View();
        }

        // 4. REGISTER (POST)
        [HttpPost]
        public async Task<IActionResult> Register(Participant p)
        {
            var json = JsonConvert.SerializeObject(p);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(participantApiUrl, content);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            return View(p);
        }

        // 5. DELETE
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _httpClient.DeleteAsync($"{apiBaseUrl}/{id}");
            return RedirectToAction("Index");
        }
    }
}
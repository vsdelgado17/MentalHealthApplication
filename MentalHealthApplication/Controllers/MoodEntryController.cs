using Microsoft.AspNetCore.Mvc;
using MentalHealthApplication.Models;

namespace MentalHealthApplication.Controllers
{
    public class MoodEntryController : Controller
    {
        public List<MoodEntryModel> MoodEntries = new List<MoodEntryModel>();

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult PastJournalEntries()
        {
            return View();
        }

        public IActionResult AddJournalEntry()
        {
            return View();
        }
    }
}

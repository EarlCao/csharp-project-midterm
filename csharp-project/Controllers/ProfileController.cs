using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentMVC.Models;

namespace StudentMVC.Controllers
{
    public class ProfileController : Controller
    {
        // GET: /Profile
        [HttpGet]
        public IActionResult Index()
        {
            Profile profile = new Profile()
            {
                Name = "Earl Francis Cao",
                Course = "BS Information Technology",
                Age = 20,
                Hobby = "Programming",
                FavoriteSubject = "Web Development",
                CareerGoal = "Software Engineer",
                Motto = "Learn, Build, and Improve",
                SkillLevel = "Intermediate"
            };

            SetSkillLevels();

            return View(profile);
        }

        // POST: /Profile
        [HttpPost]
        public IActionResult Index(Profile profile)
        {
            SetSkillLevels();

            return View(profile);
        }

        private void SetSkillLevels()
        {
            ViewBag.SkillLevels = new List<SelectListItem>
            {
                new SelectListItem
                {
                    Text = "Beginner",
                    Value = "Beginner"
                },
                new SelectListItem
                {
                    Text = "Intermediate",
                    Value = "Intermediate"
                },
                new SelectListItem
                {
                    Text = "Advanced",
                    Value = "Advanced"
                }
            };
        }
    }
}
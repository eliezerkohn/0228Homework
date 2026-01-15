using System.Diagnostics;
using _0228_homework.Models;
using Microsoft.AspNetCore.Mvc;
using _0228_homework.Data;


namespace _0228_homework.Controllers
{
    public class HomeController : Controller
    {
        

        public IActionResult Index()
        {
            SqlManager sqlManager = new SqlManager();
            HomeViewModel homeViewModel = new HomeViewModel();

            homeViewModel.people = sqlManager.GetAllPeople();

            if (TempData["message"] != null)
            {
                homeViewModel.Message = (string)TempData["message"];
                homeViewModel.Color = (bool)TempData["color"];
            }

            return View(homeViewModel);
        }

        public IActionResult Add()
        {
            SqlManager sqlManager = new SqlManager();
            
            return View();
        }
        [HttpPost]
        public IActionResult Add(List<Person> people)
        {
            SqlManager sqlManager = new SqlManager();

            people = people
                .Where(p =>
                    !string.IsNullOrWhiteSpace(p.FirstName) &&
                    !string.IsNullOrWhiteSpace(p.LastName) &&
                    p.Age > 0
                )
                .ToList();

            if (!people.Any())
            {
                TempData["message"] = "No valid people to add.";
                TempData["color"] = false;
                return Redirect("/Home/Index");
            }

            sqlManager.AddPeople(people);

            TempData["message"] = $"{people.Count} added successfully!";
            TempData["color"] = true;
            return Redirect("/Home/Index");
        }

    }
}

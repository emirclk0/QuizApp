using Microsoft.AspNetCore.Mvc;
using QuizApp.Models;

namespace QuizApp.Controllers
{
    public class HomeController : Controller
    {
        private static readonly QuestionRepository _repo = new QuestionRepository();

        public IActionResult Index()
        {
            ViewBag.AnsweredCount = _repo.CountAnswered();
            return View(_repo.GetAll().ToList());
        }

        [HttpGet]
        public IActionResult Question(int number)
        {
            var question = _repo.GetQuestion(number);
            if (question == null) return NotFound();
            ViewBag.AnsweredCount = _repo.CountAnswered();
            return View(question);
        }

        [HttpPost]
        public IActionResult Question(int number, int selectedAnswer)
        {
            _repo.SetAnswer(number, selectedAnswer);
            return RedirectToAction("Question", new { number });
        }
    }
}

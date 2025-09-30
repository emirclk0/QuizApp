using System.Collections.Generic;
using System.Linq;

namespace QuizApp.Models
{
    public class QuestionRepository
    {
        private readonly List<Question> _questions;

        public QuestionRepository()
        {
            _questions = new List<Question>();
            SeedQuestions();
        }

        private void SeedQuestions()
        {
            _questions.Add(new Question { Number = 1, Text = "What is 2 + 2?", Answers = new[] { "3", "4", "5" }, CorrectAnswer = 1 });
            _questions.Add(new Question { Number = 2, Text = "Capital of Latvia?", Answers = new[] { "Berlin", "Paris", "Riga" }, CorrectAnswer = 2 });
            _questions.Add(new Question { Number = 3, Text = "C# is developed by?", Answers = new[] { "Microsoft", "Google", "Apple" }, CorrectAnswer = 0 });
            _questions.Add(new Question { Number = 4, Text = "Sun rises from?", Answers = new[] { "West", "East", "North" }, CorrectAnswer = 1 });
            _questions.Add(new Question { Number = 5, Text = "5 * 3 = ?", Answers = new[] { "15", "10", "20" }, CorrectAnswer = 0 });
            _questions.Add(new Question { Number = 6, Text = "Which is a planet?", Answers = new[] { "Mars", "Pluto", "Moon" }, CorrectAnswer = 0 });
            _questions.Add(new Question { Number = 7, Text = "WWW stands for?", Answers = new[] { "World Wide Web", "Web Wide World", "World Web Wide" }, CorrectAnswer = 0 });
            _questions.Add(new Question { Number = 8, Text = "OOP means?", Answers = new[] { "Object Oriented Programming", "Only One Program", "Over Old Process" }, CorrectAnswer = 0 });
            _questions.Add(new Question { Number = 9, Text = "HTML is?", Answers = new[] { "Programming language", "Markup language", "Database" }, CorrectAnswer = 1 });
            _questions.Add(new Question { Number = 10, Text = "CSS is used for?", Answers = new[] { "Styling", "Data", "Backend" }, CorrectAnswer = 0 });
            _questions.Add(new Question { Number = 11, Text = "SQL is used in?", Answers = new[] { "Databases", "Design", "Animation" }, CorrectAnswer = 0 });
            _questions.Add(new Question { Number = 12, Text = "ASP.NET Core is?", Answers = new[] { "Framework", "OS", "IDE" }, CorrectAnswer = 0 });
        }

        public Question GetQuestion(int number)
        {
            return _questions.FirstOrDefault(q => q.Number == number);
        }

        public void SetAnswer(int number, int answerIndex)
        {
            var q = GetQuestion(number);
            if (q != null) q.UserAnswered = answerIndex;
        }

        public IEnumerable<Question> GetAll()
        {
            return _questions;
        }

        public int CountAnswered()
        {
            return _questions.Count(q => q.IsAnswered);
        }
    }
}

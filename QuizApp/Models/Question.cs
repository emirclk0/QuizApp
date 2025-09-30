namespace QuizApp.Models
{
    public class Question
    {
        public int Number { get; set; }
        public string Text { get; set; }
        public string[] Answers { get; set; }
        public int CorrectAnswer { get; set; }
        public int? UserAnswered { get; set; }

        public bool IsAnswered => UserAnswered.HasValue;
        public bool IsCorrect => UserAnswered.HasValue && UserAnswered.Value == CorrectAnswer;
    }
}

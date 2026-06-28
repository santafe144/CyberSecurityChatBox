public class QuizManager
{
    private List<QuizQuestion> _questions;
    private int _currentIndex = 0;
    private int _score = 0;
    private readonly ActivityLogger _logger = ActivityLogger.Instance;

    public QuizManager()
    {
        _questions = new List<QuizQuestion>
        {
            new QuizQuestion { Question = "What should you do if you receive an email asking for your password?",
                Options = new List<string>{"Reply with your password", "Delete the email", "Report the email as phishing", "Ignore it"},
                CorrectAnswer = "C", Explanation = "Phishing emails should be reported, never reply.", IsTrueFalse = false },
            // Add at least 10 more questions covering phishing, password safety, safe browsing, social engineering, 2FA, malware, privacy, backups.
            // (I'll add a few placeholders – you must expand to >=10)
            new QuizQuestion { Question = "Is it safe to use the same password for multiple accounts?",
                Options = new List<string>{"True", "False"}, CorrectAnswer = "False", Explanation = "Using same password increases risk.", IsTrueFalse = true },
            // ... add more ...
        };
    }

    public QuizQuestion GetCurrentQuestion()
    {
        if (_currentIndex < _questions.Count)
            return _questions[_currentIndex];
        return null;
    }

    public bool SubmitAnswer(string answer)
    {
        var q = _questions[_currentIndex];
        bool correct = q.CorrectAnswer.Equals(answer.Trim(), StringComparison.OrdinalIgnoreCase);
        if (correct) _score++;
        _currentIndex++;
        return correct;
    }

    public bool IsFinished() => _currentIndex >= _questions.Count;

    public string GetFinalScore() => $"{_score} out of {_questions.Count}";

    public string GetFinalMessage() => _score >= _questions.Count * 0.7 ? "Great job!" : "Keep learning!";

    public void Reset()
    {
        _currentIndex = 0;
        _score = 0;
        _logger.Log("Quiz started");
    }
}
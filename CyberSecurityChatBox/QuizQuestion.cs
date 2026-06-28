public class QuizQuestion
{
    public string Question { get; set; }
    public List<string> Options { get; set; }  // for multiple choice, null for T/F
    public string CorrectAnswer { get; set; }  // e.g., "C" or "True"
    public string Explanation { get; set; }
    public bool IsTrueFalse { get; set; }
}
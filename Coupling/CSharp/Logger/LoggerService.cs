namespace CouplingRefactorExercise.Logger;

public class LoggerService : ILoggerService
{
    public void Log(string message)
        => Console.WriteLine($"[LOG]: {message}");

    public string FormatDate(DateTime date)
        => date.ToString("yyyy-MM-dd");

    public bool IsValidEmail(string email)
       => email.Contains("@");
}

namespace CouplingRefactorExercise.Logger;

public interface ILoggerService
{
    void Log(string message);
    string FormatDate(DateTime date);
    bool IsValidEmail(string email);
}

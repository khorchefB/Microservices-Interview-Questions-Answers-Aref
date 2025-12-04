namespace CouplingRefactorExercise.Notification
{
    public class NotificationService : INotificationService
    {
        public void SendNotification(Customer customer)
        {
            Console.WriteLine($"Sending email to {customer.Email}");
        }
    }
}

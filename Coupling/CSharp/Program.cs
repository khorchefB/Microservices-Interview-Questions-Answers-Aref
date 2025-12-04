using CouplingRefactorExercise.DataBase;
using CouplingRefactorExercise.Logger;
using CouplingRefactorExercise.Notification;

namespace CouplingRefactorExercise
{
    class Program
    {
        static void Main(string[] args)
        {
            var orderService = new OrderService(new NotificationService(),
                                                new DatabaseService(),
                                                new LoggerService());
            orderService.PlaceOrder("Laptop", 1, true);
        }
    }
}


using CouplingRefactorExercise.DataBase;
using CouplingRefactorExercise.Logger;
using CouplingRefactorExercise.Notification;

namespace CouplingRefactorExercise
{
    public class OrderService
    {
        private IDatabaseService _databaseService;
        private INotificationService _notificationService;
        private ILoggerService _loggerService;

        private const string OrderPlacedMessage = "Order placed.";
        public OrderService(INotificationService notificationService,
                            IDatabaseService databaseService,
                            ILoggerService loggerService)
        {
            _notificationService = notificationService;
            _databaseService = databaseService;
            _loggerService = loggerService;
        }

        public void PlaceOrder(string product, int quantity, bool notify)
        {
            var customer = GetCustomer();
            UpdateCustomerRecord(customer, product, quantity);
            Log(OrderPlacedMessage);
            NotifyCustomer(customer, notify);
        }

        private void NotifyCustomer(Customer customer, bool notify)
        {
            if (notify)
            {
                _notificationService.SendNotification(customer);
            }
        }

        private void UpdateCustomerRecord(Customer customer, string product, int quantity)
        {
            _databaseService.InsertOrder(customer, product, quantity);
        }

        private Customer GetCustomer()
          => _databaseService.GetCustomer();

        private void Log(string message)
            => _loggerService.Log(message);
    }
}

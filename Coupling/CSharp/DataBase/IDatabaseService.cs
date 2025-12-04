namespace CouplingRefactorExercise.DataBase;

public interface IDatabaseService
{
    void InsertCustomer(Customer customer);
    void InsertOrder(Customer customer, string product, int quantity);
    Customer GetCustomer();
}

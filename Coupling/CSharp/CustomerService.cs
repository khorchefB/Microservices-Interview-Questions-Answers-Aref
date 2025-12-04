
using CouplingRefactorExercise.DataBase;
using System;

namespace CouplingRefactorExercise
{
    public class CustomerService
    {
        private DatabaseService db = new DatabaseService();

        public void RegisterCustomer(string name, string email)
        {
            var customer = new Customer { Name = name, Email = email };
            db.InsertCustomer(customer);
        }
    }
}

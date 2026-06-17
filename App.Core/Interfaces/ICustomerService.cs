using App.Core.Models;

namespace App.Core.Interfaces;

public interface ICustomerService
{
    void Add(Customer customer);
    List<Customer> GetAll();
    Customer? GetById(Guid id);
    void Update(Customer customer);
    void Delete(Guid id);
}

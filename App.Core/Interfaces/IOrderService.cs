using App.Core.Models;

namespace App.Core.Interfaces;

public interface IOrderService
{
    void Add(Order order);
    List<Order> GetAll();
    Order? GetById(Guid id);
    void Update(Order order);
    void Delete(Guid id);
}

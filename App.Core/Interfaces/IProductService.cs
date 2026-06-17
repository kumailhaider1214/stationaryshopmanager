using App.Core.Enums;
using App.Core.Models;
using System.Threading;
using System.Threading.Tasks;

namespace App.Core.Interfaces;

public interface IProductService
{
    void Add(Product product);
    List<Product> GetAll(ProductCategoryEnum? category = null);
    Task<List<Product>> GetAllAsync(ProductCategoryEnum? category = null, CancellationToken cancellationToken = default);
    Product? GetById(Guid id);
    void Update(Product product);
    void Delete(Guid id);
}

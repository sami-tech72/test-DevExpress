using DevExpress.Application.Interfaces;
using DevExpress.Domain.Entities;
using DevExpress.Infrastructure.Data;

namespace DevExpress.Infrastructure.Repositories;

public sealed class InMemoryCustomerRepository(InMemoryDataStore dataStore) : ICustomerRepository
{
    private readonly InMemoryDataStore _dataStore = dataStore;

    public Task<IReadOnlyList<Customer>> GetCustomersAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.Customers);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var customer = _dataStore.Customers.FirstOrDefault(item => item.Id == id);
        return Task.FromResult(customer);
    }

    public Task<Customer> CreateAsync(Customer customer, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.AddCustomer(customer));
    }

    public Task<bool> UpdateAsync(Customer customer, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.UpdateCustomer(customer));
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        return Task.FromResult(_dataStore.DeleteCustomer(id));
    }
}

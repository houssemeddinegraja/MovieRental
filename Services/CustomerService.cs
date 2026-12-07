using Microsoft.EntityFrameworkCore;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.Repositories;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Services;

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IGenericRepository<MembershipType> _memberships;

    public CustomerService(IGenericRepository<Customer> customers, IGenericRepository<MembershipType> memberships)
    {
        _customers = customers;
        _memberships = memberships;
    }

    public async Task<CustomerIndexResult> GetIndexAsync(string method)
    {
        if (method == "select")
        {
            var query = _customers.Query()
                .OrderBy(c => c.Name)
                .Select(c => new CustomerRowViewModel(
                    c.Name, c.Email, c.MembershipType!.Name, c.MembershipType.DiscountPercent));

            return new CustomerIndexResult(await query.ToListAsync(), query.ToQueryString());
        }

        var includeQuery = _customers.Query()
            .Include(c => c.MembershipType)
            .OrderBy(c => c.Name);

        var customers = await includeQuery.ToListAsync();
        var rows = customers.Select(c => new CustomerRowViewModel(
            c.Name, c.Email, c.MembershipType?.Name ?? "", c.MembershipType?.DiscountPercent ?? 0)).ToList();

        return new CustomerIndexResult(rows, includeQuery.ToQueryString());
    }

    public async Task<List<Customer>> GetAllAsync()
        => (await _customers.GetAllAsync()).OrderBy(c => c.Name).ToList();

    public async Task<List<MembershipType>> GetMembershipsAsync()
        => (await _memberships.GetAllAsync()).ToList();

    public async Task CreateAsync(Customer customer)
    {
        await _customers.AddAsync(customer);
        await _customers.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _customers.GetByIdAsync(id);
        if (customer == null) return;
        _customers.Remove(customer);
        await _customers.SaveChangesAsync();
    }
}
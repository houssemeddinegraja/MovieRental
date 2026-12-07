using TP1_ASP_Core.Models;
using TP1_ASP_Core.ViewModels;

namespace TP1_ASP_Core.Services;

public interface ICustomerService
{
    Task<CustomerIndexResult> GetIndexAsync(string method);
    Task<List<Customer>> GetAllAsync();
    Task<List<MembershipType>> GetMembershipsAsync();
    Task CreateAsync(Customer customer);
    Task DeleteAsync(int id);
}
using Microsoft.AspNetCore.Identity;

namespace RestaurantApp.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<IdentityUser>> GetAllAsync();
        Task<IdentityUser?> GetByIdAsync(string id);
        Task<IList<string>> GetRolesAsync(IdentityUser user);
        Task<bool> UpdateAsync(IdentityUser user);
        Task ReplaceRoleAsync(IdentityUser user, string newRole);
        Task<bool> DeleteAsync(IdentityUser user);
    }
}
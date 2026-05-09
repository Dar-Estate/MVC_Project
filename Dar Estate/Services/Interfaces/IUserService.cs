using Dar_Estate.Models;

namespace Dar_Estate.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApplicationUser?> GetUserByIdAsync(string id);
        Task<List<ApplicationUser>> GetAllUsersAsync();
        Task BanUserAsync(string userId);
        Task UnbanUserAsync(string userId);
        Task DeleteUserAsync(string userId);
        Task<List<string>> GetUserRolesAsync(ApplicationUser user);
        Task<List<ApplicationUser>> GetUsersInRoleAsync(string roleName);
    }
}

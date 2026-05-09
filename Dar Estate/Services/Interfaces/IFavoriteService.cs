using Dar_Estate.Data;
using Dar_Estate.Models;
using Dar_Estate.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Dar_Estate.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task ToggleFavoriteAsync(string userId, int propertyId);
        Task<bool> IsFavoritedAsync(string userId, int propertyId);
        Task<List<Property>> GetUserFavoritesAsync(string userId);
    }
}

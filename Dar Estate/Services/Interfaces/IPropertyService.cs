using Dar_Estate.Models;
using Dar_Estate.Models.Enums;
using Dar_Estate.Models.ViewModels;

namespace Dar_Estate.Services.Interfaces
{
    public interface IPropertyService
    {
        Task<Property?> GetPropertyByIdAsync(int id);
        Task<(List<Property> Properties, int TotalCount)> SearchPropertiesAsync(PropertySearchViewModel searchModel);
        Task CreatePropertyAsync(Property property, List<IFormFile> images, string webRootPath);
        Task UpdatePropertyAsync(Property property, List<int> removeImageIds, List<IFormFile> newImages, string webRootPath);
        Task DeletePropertyAsync(int id, string webRootPath);
        Task UpdatePropertyStatusAsync(int id, PropertyStatus status);
        Task<List<Property>> GetPropertiesByAgentAsync(string agentId);
        Task<List<Property>> GetAllPropertiesAsync();
        Task<List<Property>> GetPendingPropertiesAsync();
        Task<List<string>> GetDistinctLocationsAsync();
    }
}

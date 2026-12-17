using NailBookingAndGalleryManagementSystemAPI.Models;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public interface IGalleryService
    {
        Task<IEnumerable<Gallery>> GetAllGalleryItemsAsync();

        Task<IEnumerable<Gallery>> GetActiveGalleryItemsAsync();

        Task<Gallery?> GetGalleryItemByIdAsync(int id);

        Task<Gallery> AddGalleryItemAsync(Gallery gallery,IFormFile imageFile);

        Task<bool> UpdateGalleryItemAsync(int id,Gallery updatedGallery,IFormFile? imageFile);

        Task<bool> DeleteGalleryItemAsync(int id);
    }
}

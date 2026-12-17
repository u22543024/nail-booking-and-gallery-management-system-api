using NailBookingAndGalleryManagementSystemAPI.Models;
using NailBookingAndGalleryManagementSystemAPI.Repositories;

namespace NailBookingAndGalleryManagementSystemAPI.Services
{
    public class GalleryService :   IGalleryService
    {
        private readonly IGalleryRepository _galleryRepository;
        private readonly IWebHostEnvironment _environment;

        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        private readonly string[] _allowedExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        public GalleryService(
            IGalleryRepository galleryRepository,
            IWebHostEnvironment environment)
        {
            _galleryRepository = galleryRepository;
            _environment = environment;
        }

        public async Task<IEnumerable<Gallery>> GetAllGalleryItemsAsync()
        {
            return await _galleryRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Gallery>> GetActiveGalleryItemsAsync()
        {
            return await _galleryRepository.GetActiveAsync();
        }

        public async Task<Gallery?> GetGalleryItemByIdAsync(int id)
        {
            return await _galleryRepository.GetByIdAsync(id);
        }

        public async Task<Gallery> AddGalleryItemAsync(
            Gallery gallery,
            IFormFile imageFile)
        {
            string imageUrl = await SaveImageAsync(imageFile);

            gallery.ImageUrl = imageUrl;
            gallery.CreatedDate = DateTime.UtcNow;

            return await _galleryRepository.AddAsync(gallery);
        }

        public async Task<bool> UpdateGalleryItemAsync(
            int id,
            Gallery updatedGallery,
            IFormFile? imageFile)
        {
            var existingGallery = await _galleryRepository.GetByIdAsync(id);

            if (existingGallery == null)
                return false;

            existingGallery.Title = updatedGallery.Title;
            existingGallery.Description = updatedGallery.Description;
            existingGallery.Category = updatedGallery.Category;
            existingGallery.IsActive = updatedGallery.IsActive;
            existingGallery.ModifiedDate = DateTime.UtcNow;
            existingGallery.ModifiedBy = updatedGallery.ModifiedBy;

            string? oldImageUrl = null;

            if (imageFile != null && imageFile.Length > 0)
            {
                oldImageUrl = existingGallery.ImageUrl;
                existingGallery.ImageUrl = await SaveImageAsync(imageFile);
            }

            await _galleryRepository.UpdateAsync(existingGallery);

            if (!string.IsNullOrEmpty(oldImageUrl))
                DeleteImageFile(oldImageUrl);

            return true;
        }

        public async Task<bool> DeleteGalleryItemAsync(int id)
        {
            var gallery = await _galleryRepository.GetByIdAsync(id);

            if (gallery == null)
                return false;

            await _galleryRepository.DeleteAsync(gallery);

            DeleteImageFile(gallery.ImageUrl);

            return true;
        }

        private async Task<string> SaveImageAsync(IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                throw new ArgumentException("Please select an image.");

            if (imageFile.Length > MaxFileSize)
                throw new ArgumentException("The image cannot exceed 5 MB.");

            string extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
            {
                throw new ArgumentException(
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");
            }

            string fileName = $"{Guid.NewGuid()}{extension}";

            string webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            string uploadFolder = Path.Combine(
                webRoot, "uploads", "gallery");

            Directory.CreateDirectory(uploadFolder);

            string filePath = Path.Combine(uploadFolder, fileName);

            await using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/uploads/gallery/{fileName}";
        }

        private void DeleteImageFile(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return;

            string webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            string fileName = Path.GetFileName(imageUrl);
            string filePath = Path.Combine(
                webRoot, "uploads", "gallery", fileName);

            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}


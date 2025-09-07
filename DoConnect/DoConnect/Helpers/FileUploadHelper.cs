namespace DoConnect.Helpers
{
    public static class FileUploadHelper
    {
        public static async Task<string> SaveFileAsync(IFormFile file, string uploadPath, string subFolder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty");

            // Create directory if it doesn't exist
            var fullPath = Path.Combine(uploadPath, subFolder);
            Directory.CreateDirectory(fullPath);

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(fullPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Return relative path for database storage
            return Path.Combine(subFolder, fileName).Replace("\\", "/");
        }

        public static bool IsValidImageFile(IFormFile file, string[] allowedExtensions, long maxSizeInBytes)
        {
            if (file == null || file.Length == 0)
                return false;

            // Check file size
            if (file.Length > maxSizeInBytes)
                return false;

            // Check file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return allowedExtensions.Contains(extension);
        }

        public static void DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch
            {
                // Log error if needed, but don't throw
            }
        }
    }
}

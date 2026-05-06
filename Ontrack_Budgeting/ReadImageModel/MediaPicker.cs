using Microsoft.Maui.Storage;

namespace OnTrack_Budgeting.ReadImageModel
{
    public class FileUploader
    {
        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", "pdf"};

        private const long MaxFileBytes = 2 * 1024 * 1024; // 2MB
        private const int MaxFiles = 1;                    // Quantity constraint

        public async Task<string?> SelectSingleImageAsync(string folderName)
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select a JPG or PNG image",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    // Windows
                    { DevicePlatform.WinUI, new[] { ".jpg", ".jpeg", ".png"} },

                    // Android MIME types
                    { DevicePlatform.Android, new[] { "image/jpeg", "image/png"} },

                    // iOS / Mac
                    { DevicePlatform.iOS, new[] { "public.jpeg", "public.png"} },
                    { DevicePlatform.MacCatalyst, new[] { "public.jpeg", "public.png"} },
                })
            });

            if (result is null)
                return null;

            // ✅ Validate extension
            var ext = Path.GetExtension(result.FileName);
            if (!AllowedExtensions.Where(x => x != ".pdf").Contains(ext))
                return null;

            // ✅ Validate size
            await using var stream = await result.OpenReadAsync();
            if (stream.Length > MaxFileBytes)
                return null;

            // ✅ Save to app folder
            var fPath = Path.Combine(FileSystem.AppDataDirectory, folderName);
            Directory.CreateDirectory(fPath);

            var newName = $"{Guid.NewGuid():N}{ext}";
            var newImage = Path.Combine(fPath, newName);

            stream.Position = 0;
            await using var newStream = File.OpenWrite(newImage);
            await stream.CopyToAsync(newStream);

            return newImage;
        }




            public async Task<List<string>> SelectMultipleImage(string folderName, int MaxFiles = 5)
            {
                var results = await FilePicker.Default.PickMultipleAsync(new PickOptions
                {
                    PickerTitle = $"Select up to {MaxFiles} images (JPG/PNG/PDF)",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    // Windows
                    { DevicePlatform.WinUI, new[] { ".jpg", ".jpeg", ".png"} },

                    // Android MIME types
                    { DevicePlatform.Android, new[] { "image/jpeg", "image/png"} },

                    // iOS / Mac
                    { DevicePlatform.iOS, new[] { "public.jpeg", "public.png"} },
                    { DevicePlatform.MacCatalyst, new[] { "public.jpeg", "public.png"} },
                })
                });

                var savedPaths = new List<string>();
                if (results == null) return savedPaths;

                var fPath = Path.Combine(FileSystem.AppDataDirectory, folderName);
                Directory.CreateDirectory(fPath);

                foreach (var file in results)
                {

                if (savedPaths.Count >= MaxFiles)
                        break; // ✅ quantity constraint

                    var ext = Path.GetExtension(file.FileName);
                    if (!AllowedExtensions.Contains(ext))
                        continue; // ✅ format constraint

                    await using var stream = await file.OpenReadAsync();
                    if (stream.Length > MaxFileBytes)
                        continue; // ✅ size constraint

                    var newName = $"{Guid.NewGuid():N}{ext}";
                    var newImage = Path.Combine(fPath, newName);

                    stream.Position = 0;
                    await using var newStream = File.OpenWrite(newImage);
                    await stream.CopyToAsync(newStream);

                    savedPaths.Add(newImage);
                }

                return savedPaths;
            }
        }
    }


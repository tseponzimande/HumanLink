namespace HumanLink.Application.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private const string RequestPath = "/uploads";

        private readonly string _rootPath;

        public LocalFileStorageService(IHostEnvironment environment)
        {
            string uploadsFolder = Path.Combine(environment.ContentRootPath, "wwwroot", "uploads");
            _rootPath = Path.GetFullPath(uploadsFolder);
        }

        public async Task<string> SaveAsync(Stream content, string extension, string folder, CancellationToken cancellationToken = default)
        {
            string folderPath = Path.Combine(_rootPath, folder);
            Directory.CreateDirectory(folderPath);

            string fileName = Guid.NewGuid().ToString("N") + extension;
            string fullPath = Path.Combine(folderPath, fileName);

            if (content.CanSeek)
            {
                content.Position = 0;
            }

            using (FileStream fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            {
                await content.CopyToAsync(fileStream, cancellationToken);
            }

            return RequestPath + "/" + folder + "/" + fileName;
        }

        public Task DeleteAsync(string relativeUrl, CancellationToken cancellationToken = default)
        {
            if (!relativeUrl.StartsWith(RequestPath + "/"))
            {
                return Task.CompletedTask;
            }

            string relativePath = relativeUrl.Substring(RequestPath.Length + 1).Replace('/', Path.DirectorySeparatorChar);
            string fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath));

            if (!fullPath.StartsWith(_rootPath + Path.DirectorySeparatorChar))
            {
                return Task.CompletedTask;
            }

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }
    }
}

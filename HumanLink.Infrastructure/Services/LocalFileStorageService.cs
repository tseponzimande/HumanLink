namespace HumanLink.Infrastructure.Services
{
    public class LocalFileStorageService(IHostEnvironment environment) : IFileStorageService
    {
        private const string RequestPath = "/uploads";

        private readonly string _rootPath = Path.GetFullPath(Path.Combine(environment.ContentRootPath, "wwwroot", "uploads"));

        public async Task<string> SaveAsync(Stream content, string extension, string folder, CancellationToken cancellationToken = default)
        {
            var folderPath = Path.Combine(_rootPath, folder);
            Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(folderPath, fileName);

            if (content.CanSeek)
                content.Position = 0;

            await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write);
            await content.CopyToAsync(fileStream, cancellationToken);

            return $"{RequestPath}/{folder}/{fileName}";
        }

        public Task DeleteAsync(string relativeUrl, CancellationToken cancellationToken = default)
        {
            if (!relativeUrl.StartsWith(RequestPath + "/"))
                return Task.CompletedTask;

            var relativePath = relativeUrl[(RequestPath.Length + 1)..].Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath));

            if (!fullPath.StartsWith(_rootPath + Path.DirectorySeparatorChar))
                return Task.CompletedTask;

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }
    }
}

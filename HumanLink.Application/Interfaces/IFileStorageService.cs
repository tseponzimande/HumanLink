namespace HumanLink.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(Stream content, string extension, string folder, CancellationToken cancellationToken = default);
        Task DeleteAsync(string relativeUrl, CancellationToken cancellationToken = default);
    }
}

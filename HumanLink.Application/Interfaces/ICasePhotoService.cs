namespace HumanLink.Application.Interfaces
{
    public interface ICasePhotoService
    {
        Task<List<CasePhotoDto>> AddPhotoAsync(Guid ownerId, Guid caseId, Stream imageStream, CancellationToken cancellationToken = default);
        Task<List<CasePhotoDto>> SetMainPhotoAsync(Guid ownerId, Guid caseId, Guid photoId, CancellationToken cancellationToken = default);
        Task<List<CasePhotoDto>> DeletePhotoAsync(Guid ownerId, Guid caseId, Guid photoId, CancellationToken cancellationToken = default);
    }
}

namespace HumanLink.Application.UnitOfWork
{
    public interface IUnitOfWork
    {
        #region Properties and fields

        IUserRepository User { get; }
        ITokenRepository Token { get; }
        IMissingPersonCaseRepository MissingPersonCase { get; }
        ICasePhotoRepository CasePhoto { get; }
        ICaseStatusHistoryRepository CaseStatusHistory { get; }

        #endregion

        #region Methods

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        #endregion
    }
}
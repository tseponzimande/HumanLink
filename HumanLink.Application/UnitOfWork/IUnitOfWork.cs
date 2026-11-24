namespace HumanLink.Application.UnitOfWork
{
    public interface IUnitOfWork
    {
        #region Properties and fields

        ITokenRepository Token { get; }

        #endregion

        #region Methods

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        #endregion
    }
}
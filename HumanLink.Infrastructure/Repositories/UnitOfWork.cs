namespace HumanLink.Infrastructure.Repositories
{
    public class UnitOfWork(ApplicationDbContext context, ITokenRepository tokenRepository) : IUnitOfWork
    {
        #region Properties and fields

        private readonly ApplicationDbContext _context = context;
        private readonly ITokenRepository _tokenRepository = tokenRepository;

        #endregion

        #region Properties

        public ITokenRepository TokenRepository => _tokenRepository;

        #endregion

        #region Methods

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}
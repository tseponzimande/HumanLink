namespace HumanLink.Infrastructure.Repositories
{
    public class UnitOfWork(ApplicationDbContext context, ITokenRepository tokenRepository, IUserRepository userRepository) : IUnitOfWork
    {
        #region Properties and fields

        private readonly ApplicationDbContext _context = context;
        private readonly ITokenRepository _tokenRepository = tokenRepository;
        private readonly IUserRepository _userRepository = userRepository;

        #endregion

        #region Properties

        public ITokenRepository Token => _tokenRepository;

        public IUserRepository User => _userRepository;

        #endregion

        #region Methods

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}
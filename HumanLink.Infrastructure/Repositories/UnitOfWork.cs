namespace HumanLink.Infrastructure.Repositories
{
    public class UnitOfWork(ApplicationDbContext context, ITokenRepository tokenRepository, 
        IUserRepository userRepository, IMissingPersonCaseRepository missingPersonCaseRepository) : IUnitOfWork
    {
        #region Properties and fields

        private readonly ApplicationDbContext _context = context;
        private readonly ITokenRepository _tokenRepository = tokenRepository;
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IMissingPersonCaseRepository _missingPersonCaseRepository = missingPersonCaseRepository;

        #endregion

        #region Properties

        public ITokenRepository Token => _tokenRepository;
        public IUserRepository User => _userRepository;
        public IMissingPersonCaseRepository MissingPersonCase => _missingPersonCaseRepository;

        #endregion

        #region Methods

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}
namespace HumanLink.Infrastructure.Repositories
{
    public class UnitOfWork(ApplicationDbContext context,
        ITokenRepository tokenRepository,
        IUserRepository userRepository,
        IMissingPersonCaseRepository missingPersonCaseRepository,
        ICasePhotoRepository casePhotoRepository) : IUnitOfWork
    {
        #region Properties and fields

        private readonly ApplicationDbContext _context = context;
        private readonly ITokenRepository _tokenRepository = tokenRepository;
        private readonly IUserRepository _userRepository = userRepository;
        private readonly IMissingPersonCaseRepository _missingPersonCaseRepository = missingPersonCaseRepository;
        private readonly ICasePhotoRepository _casePhotoRepository = casePhotoRepository;

        #endregion

        #region Properties

        public ITokenRepository Token => _tokenRepository;
        public IUserRepository User => _userRepository;
        public IMissingPersonCaseRepository MissingPersonCase => _missingPersonCaseRepository;
        public ICasePhotoRepository CasePhoto => _casePhotoRepository;

        #endregion

        #region Methods

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}
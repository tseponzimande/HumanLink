namespace HumanLink.Infrastructure.Repositories
{
    public class UnitOfWork(ApplicationDbContext context,
        IUserRepository userRepository,
        ITokenRepository tokenRepository,
        IMissingPersonCaseRepository missingPersonCaseRepository,
        ICasePhotoRepository casePhotoRepository,
        ICaseStatusHistoryRepository caseStatusHistoryRepository
        ) : IUnitOfWork
    {
        #region Properties and fields

        private readonly ApplicationDbContext _context = context;

        public IUserRepository User => userRepository;
        public ITokenRepository Token => tokenRepository;
        public IMissingPersonCaseRepository MissingPersonCase => missingPersonCaseRepository;
        public ICasePhotoRepository CasePhoto => casePhotoRepository;
        public ICaseStatusHistoryRepository CaseStatusHistory => caseStatusHistoryRepository;

        #endregion

        #region Methods

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        #endregion
    }
}



//namespace HumanLink.Infrastructure.Repositories
//{
//    public class UnitOfWork(ApplicationDbContext context,
//        ITokenRepository tokenRepository,
//        IUserRepository userRepository,
//        IMissingPersonCaseRepository missingPersonCaseRepository,
//        ICasePhotoRepository casePhotoRepository) : IUnitOfWork
//    {
//        #region Properties and fields

//        private readonly ApplicationDbContext _context = context;
//        private readonly ITokenRepository _tokenRepository = tokenRepository;
//        private readonly IUserRepository _userRepository = userRepository;
//        private readonly IMissingPersonCaseRepository _missingPersonCaseRepository = missingPersonCaseRepository;
//        private readonly ICasePhotoRepository _casePhotoRepository = casePhotoRepository;

//        #endregion

//        #region Properties

//        public ITokenRepository Token => _tokenRepository;
//        public IUserRepository User => _userRepository;
//        public IMissingPersonCaseRepository MissingPersonCase => _missingPersonCaseRepository;
//        public ICasePhotoRepository CasePhoto => _casePhotoRepository;

//        #endregion

//        #region Methods

//        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
//        {
//            return await _context.SaveChangesAsync(cancellationToken);
//        }

//        #endregion
//    }
//}
using CommonTypes.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using Verisoft.EntityLibrary;
using Verisoft.Modules.Services.Acquirer.Atom;
using Verisoft.Modules.Services.BIN_;
using Verisoft.Modules.Services.BIN_.Atom;
using Verisoft.Modules.Services.CAPublicKeys;
using Verisoft.Modules.Services.CAPublicKeys.Atom;
using Verisoft.Modules.Services.Category;
using Verisoft.Modules.Services.Category.Atom;
using Verisoft.Modules.Services.Commission;
using Verisoft.Modules.Services.Commission.Atom;
using Verisoft.Modules.Services.Communication;
using Verisoft.Modules.Services.Communication.Atom;
using Verisoft.Modules.Services.Constant;
using Verisoft.Modules.Services.Constant.Atom;
using Verisoft.Modules.Services.Currency;
using Verisoft.Modules.Services.Currency.Atom;
using Verisoft.Modules.Services.EmvProfile;
using Verisoft.Modules.Services.EmvProfile.Atom;
using Verisoft.Modules.Services.IsoMessage;
using Verisoft.Modules.Services.IsoMessage.Atom;
using Verisoft.Modules.Services.Issuer;
using Verisoft.Modules.Services.Issuer.Atom;
using Verisoft.Modules.Services.Log;
using Verisoft.Modules.Services.Log.Atom;
using Verisoft.Modules.Services.Merchant;
using Verisoft.Modules.Services.Merchant.Atom;
using Verisoft.Modules.Services.MerchantProduct;
using Verisoft.Modules.Services.MerchantProduct.Atom;
using Verisoft.Modules.Services.NetworkMessage;
using Verisoft.Modules.Services.NetworkMessage.Atom;
using Verisoft.Modules.Services.Permission;
using Verisoft.Modules.Services.Permission.Atom;
using Verisoft.Modules.Services.Product;
using Verisoft.Modules.Services.Product.Atom;
using Verisoft.Modules.Services.Repository;
using Verisoft.Modules.Services.Terminal;
using Verisoft.Modules.Services.Terminal.Atom;
using Verisoft.Modules.Services.TerminalAcquirer;
using Verisoft.Modules.Services.TerminalAcquirer.Atom;
using Verisoft.Modules.Services.TransactionHost;
using Verisoft.Modules.Services.TransactionHost.Atom;
using Verisoft.Modules.Services.User;
using Verisoft.Modules.Services.User.Atom;

namespace Verisoft.Modules.Services.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TmsContext _context;

        private readonly Dictionary<Type, object> repositories = new Dictionary<Type, object>();

        private IUserRepository _userRepository;
        private IMerchantRepository _merchantRepository;
        private ICommissionRepository _commissionRepository;
        private ITerminalRepository _terminalRepository;
        private ITerminalAcquirerRepository _terminalAcquirerRepository;
        private IAcquirerRepository _acquirerRepository;
        private IPermissionRepository _permissionRepository;
        private IPermissionDataRepository _permissionDataRepository;
        private IBinRepository _binRepository;
        private IConstantRepository _constantRepository;
        private IIssuerRepository _issuerRepository;
        private ICommunicationRepository _communicationRepository;
        private IEmvProfileRepository _emvProfileRepository;
        private IMerchantCategoryCodeRepository _merchantCategoryCodeRepository;
        private INetworkMessageRepository _networkMessageRespository;
        private ICAPublicKeyRepository _caPublicKeyRepository;
        private ICurrencyRepository _currencyRepository;
        private ILogRepository _logRepository;
        private IMerchantProductRepository _merchantProductRepository;
        private ICategoryRepository _categoryRepository;
        private IProductRepository _productRepository;
        private IIsoMessageRepository isoMessageRepository;
        private ITransactionHostRepository _transactionHostRepository;
        //private IPermissionPropertyRepository _permissionPropertyRepository;
        //private IResponseDataRepository _responseDataRepository;
        //private IContactInfoRepository _contactInfoRepository;

        public IIsoMessageRepository IsoMessageRepository { get { return isoMessageRepository ?? (isoMessageRepository = new IsoMessageService(_context)); } }
        public IUserRepository UserRepository { get { return _userRepository ?? (_userRepository = new UserService(_context)); } }
        public IMerchantRepository MerchantRepository { get { return _merchantRepository ?? (_merchantRepository = new MerchantService(_context)); } }
        public ICommissionRepository CommissionRepository { get { return _commissionRepository ?? (_commissionRepository = new CommissionService(_context)); } }
        public ITerminalRepository TerminalRepository { get { return _terminalRepository ?? (_terminalRepository = new TerminalService(_context)); } }
        public ITerminalAcquirerRepository TerminalAcquirerRepository { get { return _terminalAcquirerRepository ?? (_terminalAcquirerRepository = new TerminalAcquirerService(_context)); } }
        public IAcquirerRepository AcquirerRepository { get { return _acquirerRepository ?? (_acquirerRepository = new AcquirerService(_context)); } }
        public IPermissionRepository PermissionRepository { get { return _permissionRepository ?? (_permissionRepository = new PermissionService(_context)); } }
        public IPermissionDataRepository PermissionDataRepository { get { return _permissionDataRepository ?? (_permissionDataRepository = new PermissionDataService(_context)); } }
        public IBinRepository BinRepository { get { return _binRepository ?? (_binRepository = new BinService(_context)); } }
        public IConstantRepository ConstantRepository { get { return _constantRepository ?? (_constantRepository = new ConstantService(_context)); } }
        public IIssuerRepository IssuerRepository { get { return _issuerRepository ?? (_issuerRepository = new IssuerService(_context)); } }
        public ICommunicationRepository CommunicationRepository { get { return _communicationRepository ?? (_communicationRepository = new CommunicationService(_context)); } }
        public IEmvProfileRepository EmvProfileRepository { get { return _emvProfileRepository ?? (_emvProfileRepository = new EmvProfileService(_context)); } }
        public IMerchantCategoryCodeRepository MerchantCategoryCodeRepository { get { return _merchantCategoryCodeRepository ?? (_merchantCategoryCodeRepository = new MerchantCategoryCodeService(_context)); } }
        public ICAPublicKeyRepository CaPublicKeyRepository { get { return _caPublicKeyRepository ?? (_caPublicKeyRepository = new CAPublicKeyService(_context)); } }
        public ICurrencyRepository CurrencyRepository { get { return _currencyRepository ?? (_currencyRepository = new CurrencyService(_context)); } }

        public ILogRepository LogRepository { get { return _logRepository ?? (_logRepository = new LogService(_context)); } }

        public INetworkMessageRepository NetworkMessageRepository { get { return _networkMessageRespository ?? (_networkMessageRespository = new NetworkMessageService(_context)); } }

        public IMerchantProductRepository MerchantProductRepository { get { return _merchantProductRepository ?? (_merchantProductRepository = new MerchantProductService(_context)); } }

        public ICategoryRepository CategoryRepository { get { return _categoryRepository ?? (_categoryRepository = new CategoryService(_context)); } }

        public IProductRepository ProductRepository { get { return _productRepository ?? (_productRepository = new ProductService(_context)); } }
        public ITransactionHostRepository TransactionHostRepository { get { return _transactionHostRepository ?? (_transactionHostRepository = new TransactionHostService(_context)); } }

        

        public UnitOfWork(TmsContext context)
        {
            _context = context;
        }

        public IGenericRepository<T> Repository<T>() where T : class
        {
            // It doesn't work if repositories is not static object...
            if (repositories.Keys.Contains(typeof(T)))
            {
                return repositories[typeof(T)] as IGenericRepository<T>;
            }
            GenericRepository<T> repo = new GenericRepository<T>(_context);
            repositories.Add(typeof(T), repo);
            return repo;
        }

        public ServicePrimitiveResponse Commit(int userId)
        {
            ServicePrimitiveResponse primitiveResponse = new ServicePrimitiveResponse();
            try
            {
                primitiveResponse.EntityPrimaryKey = _context.SaveChanges().ToString();
                primitiveResponse.ResponseCode = CommonModules.CommonTypes.ResponseCode.SUCCESSFUL;
            }
            //catch (DbEntityValidationException dbEx)
            //{
            //    primitiveResponse.ResponseCode = ResponseCodes.DB_VALIDATION_ERROR;
            //    //while (dbEx.InnerException != null)
            //    primitiveResponse.InnerException = dbEx.InnerException;
            //    throw new Exception(dbEx.DbEntityValidationExceptionToString(), dbEx);
            //}
            catch (Exception ex)
            {
                primitiveResponse.ResponseCode = CommonModules.CommonTypes.ResponseCode.DB_VALIDATION_ERROR;
                //while (ex.InnerException != null)
                primitiveResponse.InnerException = ex.InnerException;

                throw new Exception("UnitOfWork Commit Method", ex);
            }
            return primitiveResponse;
        }

        private bool disposed;
        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
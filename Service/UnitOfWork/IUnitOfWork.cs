using CommonTypes.Response;
using System;
using Verisoft.Modules.Services.BIN_;
using Verisoft.Modules.Services.CAPublicKeys;
using Verisoft.Modules.Services.Category;
using Verisoft.Modules.Services.Commission;
using Verisoft.Modules.Services.Communication;
using Verisoft.Modules.Services.Constant;
using Verisoft.Modules.Services.Currency;
using Verisoft.Modules.Services.EmvProfile;
using Verisoft.Modules.Services.IsoMessage;
using Verisoft.Modules.Services.Issuer;
using Verisoft.Modules.Services.Log;
using Verisoft.Modules.Services.Merchant;
using Verisoft.Modules.Services.MerchantProduct;
using Verisoft.Modules.Services.NetworkMessage;
using Verisoft.Modules.Services.Permission;
using Verisoft.Modules.Services.Product;
using Verisoft.Modules.Services.Repository;
using Verisoft.Modules.Services.Terminal;
using Verisoft.Modules.Services.TerminalAcquirer;
using Verisoft.Modules.Services.TransactionHost;
using Verisoft.Modules.Services.User;

namespace Verisoft.Modules.Services.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository UserRepository { get; }
        IMerchantRepository MerchantRepository { get; }
        ICommissionRepository CommissionRepository { get; }
        ITerminalRepository TerminalRepository { get; }
        ITerminalAcquirerRepository TerminalAcquirerRepository { get; }
        IAcquirerRepository AcquirerRepository { get; }
        IPermissionRepository PermissionRepository { get; }
        IPermissionDataRepository PermissionDataRepository { get; }
        IBinRepository BinRepository { get; }
        IConstantRepository ConstantRepository { get; }
        IIssuerRepository IssuerRepository { get; }
        ICommunicationRepository CommunicationRepository { get; }
        IEmvProfileRepository EmvProfileRepository { get; }
        IMerchantCategoryCodeRepository MerchantCategoryCodeRepository { get; }
        INetworkMessageRepository NetworkMessageRepository { get; }
        ICAPublicKeyRepository CaPublicKeyRepository { get; }
        ICurrencyRepository CurrencyRepository { get; }
        ILogRepository LogRepository { get; }
        IMerchantProductRepository MerchantProductRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        IProductRepository ProductRepository { get; }
        IIsoMessageRepository IsoMessageRepository { get; }
        ITransactionHostRepository TransactionHostRepository { get; }
        IGenericRepository<T> Repository<T>() where T : class;
        ServicePrimitiveResponse Commit(int userId);
    }
}
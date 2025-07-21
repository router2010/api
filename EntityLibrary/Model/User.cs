using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class User
    {
        public User()
        {
            AcquirerInsertuser = new HashSet<Acquirer>();
            AcquirerLastupdateuser = new HashSet<Acquirer>();
            ApplicationInsertuser = new HashSet<Application>();
            ApplicationLastupdateuser = new HashSet<Application>();
            AuditLog = new HashSet<AuditLog>();
            BinInsertuser = new HashSet<Bin>();
            BinLastupdateuser = new HashSet<Bin>();
            CaPublicKeysInsertuser = new HashSet<CaPublicKeys>();
            CaPublicKeysLastupdateuser = new HashSet<CaPublicKeys>();
            CategoryInsertuser = new HashSet<Category>();
            CategoryLastupdateuser = new HashSet<Category>();
            CertificatesInsertuser = new HashSet<Certificates>();
            CertificatesLastupdateuser = new HashSet<Certificates>();
            ChainInsertuser = new HashSet<Chain>();
            ChainLastupdateuser = new HashSet<Chain>();
            CommissionInsertuser = new HashSet<Commission>();
            CommissionLastupdateuser = new HashSet<Commission>();
            CommunicationInsertuser = new HashSet<Communication>();
            CommunicationLastupdateuser = new HashSet<Communication>();
            ConstantInsertuser = new HashSet<Constant>();
            ConstantLastupdateuser = new HashSet<Constant>();
            ContactinfoInsertuser = new HashSet<Contactinfo>();
            ContactinfoLastupdateuser = new HashSet<Contactinfo>();
            CountryCodesInsertuser = new HashSet<CountryCodes>();
            CountryCodesLastupdateuser = new HashSet<CountryCodes>();
            CurrencyInsertuser = new HashSet<Currency>();
            CurrencyLastupdateuser = new HashSet<Currency>();
            EmailsenderInsertuser = new HashSet<Emailsender>();
            EmailsenderLastupdateuser = new HashSet<Emailsender>();
            EmvProfileInsertuser = new HashSet<EmvProfile>();
            EmvProfileLastupdateuser = new HashSet<EmvProfile>();
            FtpInsertuser = new HashSet<Ftp>();
            FtpLastupdateuser = new HashSet<Ftp>();
            IssuerInsertuser = new HashSet<Issuer>();
            IssuerLastupdateuser = new HashSet<Issuer>();
            MerchantInsertuser = new HashSet<Merchant>();
            MerchantLastupdateuser = new HashSet<Merchant>();
            MerchantProductInsertuser = new HashSet<MerchantProduct>();
            MerchantProductLastupdateuser = new HashSet<MerchantProduct>();
            PageInsertuser = new HashSet<Page>();
            PageLastupdateuser = new HashSet<Page>();
            PermissionData = new HashSet<PermissionData>();
            PermissionInsertuser = new HashSet<Permission>();
            PermissionLastupdateuser = new HashSet<Permission>();
            PermissionPropertyInsertuser = new HashSet<PermissionProperty>();
            PermissionPropertyLastupdateuser = new HashSet<PermissionProperty>();
            ProductInsertuser = new HashSet<Product>();
            ProductLastupdateuser = new HashSet<Product>();
            ResponseDataInsertuser = new HashSet<ResponseData>();
            ResponseDataLastupdateuser = new HashSet<ResponseData>();
            SmssenderInsertuser = new HashSet<Smssender>();
            SmssenderLastupdateuser = new HashSet<Smssender>();
            TerminalAcquirerMapInsertuser = new HashSet<TerminalAcquirerMap>();
            TerminalAcquirerMapLastupdateuser = new HashSet<TerminalAcquirerMap>();
            TerminalInsertuser = new HashSet<Terminal>();
            TerminalLastupdateuser = new HashSet<Terminal>();
            UserRoleInsertuser = new HashSet<UserRole>();
            UserRoleLastupdateuser = new HashSet<UserRole>();
            TransactionHost = new HashSet<TransactionHost>();
            LastUpdatedTransactionHosts = new HashSet<TransactionHost>();
        }

        public int UserId { get; set; }
        public short UserRoleId { get; set; }
        public int UsertypeId { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Suffix { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public DateTime? Changepassworddate { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual Constant StatusNavigation { get; set; }
        public virtual UserRole UserRole { get; set; }
        public virtual Constant Usertype { get; set; }
        public virtual ICollection<Acquirer> AcquirerInsertuser { get; set; }
        public virtual ICollection<Acquirer> AcquirerLastupdateuser { get; set; }
        public virtual ICollection<Application> ApplicationInsertuser { get; set; }
        public virtual ICollection<Application> ApplicationLastupdateuser { get; set; }
        public virtual ICollection<AuditLog> AuditLog { get; set; }
        public virtual ICollection<Bin> BinInsertuser { get; set; }
        public virtual ICollection<Bin> BinLastupdateuser { get; set; }
        public virtual ICollection<CaPublicKeys> CaPublicKeysInsertuser { get; set; }
        public virtual ICollection<CaPublicKeys> CaPublicKeysLastupdateuser { get; set; }
        public virtual ICollection<Category> CategoryInsertuser { get; set; }
        public virtual ICollection<Category> CategoryLastupdateuser { get; set; }
        public virtual ICollection<Certificates> CertificatesInsertuser { get; set; }
        public virtual ICollection<Certificates> CertificatesLastupdateuser { get; set; }
        public virtual ICollection<Chain> ChainInsertuser { get; set; }
        public virtual ICollection<Chain> ChainLastupdateuser { get; set; }
        public virtual ICollection<Commission> CommissionInsertuser { get; set; }
        public virtual ICollection<Commission> CommissionLastupdateuser { get; set; }
        public virtual ICollection<Communication> CommunicationInsertuser { get; set; }
        public virtual ICollection<Communication> CommunicationLastupdateuser { get; set; }
        public virtual ICollection<Constant> ConstantInsertuser { get; set; }
        public virtual ICollection<Constant> ConstantLastupdateuser { get; set; }
        public virtual ICollection<Contactinfo> ContactinfoInsertuser { get; set; }
        public virtual ICollection<Contactinfo> ContactinfoLastupdateuser { get; set; }
        public virtual ICollection<CountryCodes> CountryCodesInsertuser { get; set; }
        public virtual ICollection<CountryCodes> CountryCodesLastupdateuser { get; set; }
        public virtual ICollection<Currency> CurrencyInsertuser { get; set; }
        public virtual ICollection<Currency> CurrencyLastupdateuser { get; set; }
        public virtual ICollection<Emailsender> EmailsenderInsertuser { get; set; }
        public virtual ICollection<Emailsender> EmailsenderLastupdateuser { get; set; }
        public virtual ICollection<EmvProfile> EmvProfileInsertuser { get; set; }
        public virtual ICollection<EmvProfile> EmvProfileLastupdateuser { get; set; }
        public virtual ICollection<Ftp> FtpInsertuser { get; set; }
        public virtual ICollection<Ftp> FtpLastupdateuser { get; set; }
        public virtual ICollection<Issuer> IssuerInsertuser { get; set; }
        public virtual ICollection<Issuer> IssuerLastupdateuser { get; set; }
        public virtual ICollection<Merchant> MerchantInsertuser { get; set; }
        public virtual ICollection<Merchant> MerchantLastupdateuser { get; set; }
        public virtual ICollection<MerchantProduct> MerchantProductInsertuser { get; set; }
        public virtual ICollection<MerchantProduct> MerchantProductLastupdateuser { get; set; }
        public virtual ICollection<Page> PageInsertuser { get; set; }
        public virtual ICollection<Page> PageLastupdateuser { get; set; }
        public virtual ICollection<PermissionData> PermissionData { get; set; }
        public virtual ICollection<Permission> PermissionInsertuser { get; set; }
        public virtual ICollection<Permission> PermissionLastupdateuser { get; set; }
        public virtual ICollection<PermissionProperty> PermissionPropertyInsertuser { get; set; }
        public virtual ICollection<PermissionProperty> PermissionPropertyLastupdateuser { get; set; }
        public virtual ICollection<Product> ProductInsertuser { get; set; }
        public virtual ICollection<Product> ProductLastupdateuser { get; set; }
        public virtual ICollection<ResponseData> ResponseDataInsertuser { get; set; }
        public virtual ICollection<ResponseData> ResponseDataLastupdateuser { get; set; }
        public virtual ICollection<Smssender> SmssenderInsertuser { get; set; }
        public virtual ICollection<Smssender> SmssenderLastupdateuser { get; set; }
        public virtual ICollection<TerminalAcquirerMap> TerminalAcquirerMapInsertuser { get; set; }
        public virtual ICollection<TerminalAcquirerMap> TerminalAcquirerMapLastupdateuser { get; set; }
        public virtual ICollection<Terminal> TerminalInsertuser { get; set; }
        public virtual ICollection<Terminal> TerminalLastupdateuser { get; set; }
        public virtual ICollection<UserRole> UserRoleInsertuser { get; set; }
        public virtual ICollection<UserRole> UserRoleLastupdateuser { get; set; }
        public virtual ICollection<TransactionHost> TransactionHost { get; set; }
        public ICollection<TransactionHost> LastUpdatedTransactionHosts { get; set; }
    }
}

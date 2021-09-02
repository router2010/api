using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Constant
    {
        public Constant()
        {
            Acquirer = new HashSet<Acquirer>();
            Application = new HashSet<Application>();
            BinBrand = new HashSet<Bin>();
            BinBrandShareNavigation = new HashSet<Bin>();
            BinCardType = new HashSet<Bin>();
            BinSharedBrand = new HashSet<Bin>();
            BinStatusNavigation = new HashSet<Bin>();
            CaPublicKeys = new HashSet<CaPublicKeys>();
            Category = new HashSet<Category>();
            CertificatesCertificateTypeNavigation = new HashSet<Certificates>();
            CertificatesStatusNavigation = new HashSet<Certificates>();
            Chain = new HashSet<Chain>();
            CommissionBrand = new HashSet<Commission>();
            CommissionProductType = new HashSet<Commission>();
            Communication = new HashSet<Communication>();
            ContactinfoContactinfotype = new HashSet<Contactinfo>();
            ContactinfoObjecttype = new HashSet<Contactinfo>();
            CountryCodes = new HashSet<CountryCodes>();
            Currency = new HashSet<Currency>();
            Emailsender = new HashSet<Emailsender>();
            EmvProfile = new HashSet<EmvProfile>();
            Ftp = new HashSet<Ftp>();
            InverseStatusNavigation = new HashSet<Constant>();
            Issuer = new HashSet<Issuer>();
            MerchantCategoryCode = new HashSet<MerchantCategoryCode>();
            MerchantCategoryGroup = new HashSet<MerchantCategoryGroup>();
            MerchantPaymentDelayType = new HashSet<Merchant>();
            MerchantStatusNavigation = new HashSet<Merchant>();
            Page = new HashSet<Page>();
            PagePermission = new HashSet<PagePermission>();
            PermissionData = new HashSet<PermissionData>();
            PermissionObjecttype = new HashSet<Permission>();
            PermissionPermissionType = new HashSet<Permission>();
            PermissionProperty = new HashSet<PermissionProperty>();
            PermissionStatusNavigation = new HashSet<Permission>();
            Product = new HashSet<Product>();
            ResponseData = new HashSet<ResponseData>();
            Smssender = new HashSet<Smssender>();
            TerminalAcquirerMapBrandShareNavigation = new HashSet<TerminalAcquirerMap>();
            TerminalAcquirerMapStatusNavigation = new HashSet<TerminalAcquirerMap>();
            TerminalDeviceDeviceTypeNavigation = new HashSet<TerminalDevice>();
            TerminalDeviceStatusNavigation = new HashSet<TerminalDevice>();
            TerminalModel = new HashSet<Terminal>();
            TerminalPaymentDelayType = new HashSet<Terminal>();
            TerminalStatusNavigation = new HashSet<Terminal>();
            TransactionCategoryCode = new HashSet<TransactionCategoryCode>();
            UserRolePageMap = new HashSet<UserRolePageMap>();
            UserRoleStatusNavigation = new HashSet<UserRole>();
            UserRoleUsertype = new HashSet<UserRole>();
            UserStatusNavigation = new HashSet<User>();
            UserUsertype = new HashSet<User>();
        }

        public int ConstantId { get; set; }
        public string ConstantName { get; set; }
        public string ConstantValue { get; set; }
        public string ConstantDisplay { get; set; }
        public short? Displayorder { get; set; }
        public string PageTitle { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<Acquirer> Acquirer { get; set; }
        public virtual ICollection<Application> Application { get; set; }
        public virtual ICollection<Bin> BinBrand { get; set; }
        public virtual ICollection<Bin> BinBrandShareNavigation { get; set; }
        public virtual ICollection<Bin> BinCardType { get; set; }
        public virtual ICollection<Bin> BinSharedBrand { get; set; }
        public virtual ICollection<Bin> BinStatusNavigation { get; set; }
        public virtual ICollection<CaPublicKeys> CaPublicKeys { get; set; }
        public virtual ICollection<Category> Category { get; set; }
        public virtual ICollection<Certificates> CertificatesCertificateTypeNavigation { get; set; }
        public virtual ICollection<Certificates> CertificatesStatusNavigation { get; set; }
        public virtual ICollection<Chain> Chain { get; set; }
        public virtual ICollection<Commission> CommissionBrand { get; set; }
        public virtual ICollection<Commission> CommissionProductType { get; set; }
        public virtual ICollection<Communication> Communication { get; set; }
        public virtual ICollection<Contactinfo> ContactinfoContactinfotype { get; set; }
        public virtual ICollection<Contactinfo> ContactinfoObjecttype { get; set; }
        public virtual ICollection<CountryCodes> CountryCodes { get; set; }
        public virtual ICollection<Currency> Currency { get; set; }
        public virtual ICollection<Emailsender> Emailsender { get; set; }
        public virtual ICollection<EmvProfile> EmvProfile { get; set; }
        public virtual ICollection<Ftp> Ftp { get; set; }
        public virtual ICollection<Constant> InverseStatusNavigation { get; set; }
        public virtual ICollection<Issuer> Issuer { get; set; }
        public virtual ICollection<MerchantCategoryCode> MerchantCategoryCode { get; set; }
        public virtual ICollection<MerchantCategoryGroup> MerchantCategoryGroup { get; set; }
        public virtual ICollection<Merchant> MerchantPaymentDelayType { get; set; }
        public virtual ICollection<Merchant> MerchantStatusNavigation { get; set; }
        public virtual ICollection<Page> Page { get; set; }
        public virtual ICollection<PagePermission> PagePermission { get; set; }
        public virtual ICollection<PermissionData> PermissionData { get; set; }
        public virtual ICollection<Permission> PermissionObjecttype { get; set; }
        public virtual ICollection<Permission> PermissionPermissionType { get; set; }
        public virtual ICollection<PermissionProperty> PermissionProperty { get; set; }
        public virtual ICollection<Permission> PermissionStatusNavigation { get; set; }
        public virtual ICollection<Product> Product { get; set; }
        public virtual ICollection<ResponseData> ResponseData { get; set; }
        public virtual ICollection<Smssender> Smssender { get; set; }
        public virtual ICollection<TerminalAcquirerMap> TerminalAcquirerMapBrandShareNavigation { get; set; }
        public virtual ICollection<TerminalAcquirerMap> TerminalAcquirerMapStatusNavigation { get; set; }
        public virtual ICollection<TerminalDevice> TerminalDeviceDeviceTypeNavigation { get; set; }
        public virtual ICollection<TerminalDevice> TerminalDeviceStatusNavigation { get; set; }
        public virtual ICollection<Terminal> TerminalModel { get; set; }
        public virtual ICollection<Terminal> TerminalPaymentDelayType { get; set; }
        public virtual ICollection<Terminal> TerminalStatusNavigation { get; set; }
        public virtual ICollection<TransactionCategoryCode> TransactionCategoryCode { get; set; }
        public virtual ICollection<UserRolePageMap> UserRolePageMap { get; set; }
        public virtual ICollection<UserRole> UserRoleStatusNavigation { get; set; }
        public virtual ICollection<UserRole> UserRoleUsertype { get; set; }
        public virtual ICollection<User> UserStatusNavigation { get; set; }
        public virtual ICollection<User> UserUsertype { get; set; }
    }
}

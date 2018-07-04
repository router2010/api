using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model

{
    public partial class Constant
    {
        public Constant()
        {
            Acquirer = new HashSet<Acquirer>();
            BinBrand = new HashSet<Bin>();
            BinBrandShareNavigation = new HashSet<Bin>();
            BinCardType = new HashSet<Bin>();
            BinSharedBrand = new HashSet<Bin>();
            BinStatusNavigation = new HashSet<Bin>();
            CaPublicKeys = new HashSet<CaPublicKeys>();
            Category = new HashSet<Category>();
            Chain = new HashSet<Chain>();
            CommissionBrand = new HashSet<Commission>();
            CommissionProductType = new HashSet<Commission>();
            Communication = new HashSet<Communication>();
            ContactinfoContactinfotype = new HashSet<Contactinfo>();
            ContactinfoObjecttype = new HashSet<Contactinfo>();
            Currency = new HashSet<Currency>();
            EmvProfile = new HashSet<EmvProfile>();
            InverseStatusNavigation = new HashSet<Constant>();
            Issuer = new HashSet<Issuer>();
            MerchantCategoryCode = new HashSet<MerchantCategoryCode>();
            MerchantCategoryGroup = new HashSet<MerchantCategoryGroup>();
            MerchantPaymentDelayType = new HashSet<Merchant>();
            MerchantStatusNavigation = new HashSet<Merchant>();
            PermissionData = new HashSet<PermissionData>();
            PermissionObjecttype = new HashSet<Permission>();
            PermissionPermissionType = new HashSet<Permission>();
            PermissionProperty = new HashSet<PermissionProperty>();
            PermissionStatusNavigation = new HashSet<Permission>();
            Product = new HashSet<Product>();
            ResponseData = new HashSet<ResponseData>();
            TerminalAcquirerMapBrandShareNavigation = new HashSet<TerminalAcquirerMap>();
            TerminalAcquirerMapStatusNavigation = new HashSet<TerminalAcquirerMap>();
            TerminalDeviceDeviceTypeNavigation = new HashSet<TerminalDevice>();
            TerminalDeviceStatusNavigation = new HashSet<TerminalDevice>();
            TerminalModel = new HashSet<Terminal>();
            TerminalPaymentDelayType = new HashSet<Terminal>();
            TerminalStatusNavigation = new HashSet<Terminal>();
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

        public User Insertuser { get; set; }
        public User Lastupdateuser { get; set; }
        public Constant StatusNavigation { get; set; }
        public ICollection<Acquirer> Acquirer { get; set; }
        public ICollection<Bin> BinBrand { get; set; }
        public ICollection<Bin> BinBrandShareNavigation { get; set; }
        public ICollection<Bin> BinCardType { get; set; }
        public ICollection<Bin> BinSharedBrand { get; set; }
        public ICollection<Bin> BinStatusNavigation { get; set; }
        public ICollection<CaPublicKeys> CaPublicKeys { get; set; }
        public ICollection<Category> Category { get; set; }
        public ICollection<Chain> Chain { get; set; }
        public ICollection<Commission> CommissionBrand { get; set; }
        public ICollection<Commission> CommissionProductType { get; set; }
        public ICollection<Communication> Communication { get; set; }
        public ICollection<Contactinfo> ContactinfoContactinfotype { get; set; }
        public ICollection<Contactinfo> ContactinfoObjecttype { get; set; }
        public ICollection<Currency> Currency { get; set; }
        public ICollection<EmvProfile> EmvProfile { get; set; }
        public ICollection<Constant> InverseStatusNavigation { get; set; }
        public ICollection<Issuer> Issuer { get; set; }
        public ICollection<MerchantCategoryCode> MerchantCategoryCode { get; set; }
        public ICollection<MerchantCategoryGroup> MerchantCategoryGroup { get; set; }
        public ICollection<Merchant> MerchantPaymentDelayType { get; set; }
        public ICollection<Merchant> MerchantStatusNavigation { get; set; }
        public ICollection<PermissionData> PermissionData { get; set; }
        public ICollection<Permission> PermissionObjecttype { get; set; }
        public ICollection<Permission> PermissionPermissionType { get; set; }
        public ICollection<PermissionProperty> PermissionProperty { get; set; }
        public ICollection<Permission> PermissionStatusNavigation { get; set; }
        public ICollection<Product> Product { get; set; }
        public ICollection<ResponseData> ResponseData { get; set; }
        public ICollection<TerminalAcquirerMap> TerminalAcquirerMapBrandShareNavigation { get; set; }
        public ICollection<TerminalAcquirerMap> TerminalAcquirerMapStatusNavigation { get; set; }
        public ICollection<TerminalDevice> TerminalDeviceDeviceTypeNavigation { get; set; }
        public ICollection<TerminalDevice> TerminalDeviceStatusNavigation { get; set; }
        public ICollection<Terminal> TerminalModel { get; set; }
        public ICollection<Terminal> TerminalPaymentDelayType { get; set; }
        public ICollection<Terminal> TerminalStatusNavigation { get; set; }
        public ICollection<User> UserStatusNavigation { get; set; }
        public ICollection<User> UserUsertype { get; set; }
    }
}

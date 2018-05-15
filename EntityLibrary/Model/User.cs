using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Verisoft.EntityLibrary.Model
{
    public partial class User
    {
        public User()
        {
            AcquirerInsertuser = new HashSet<Acquirer>();
            AcquirerLastupdateuser = new HashSet<Acquirer>();
            AuditLog = new HashSet<AuditLog>();
            BinInsertuser = new HashSet<Bin>();
            BinLastupdateuser = new HashSet<Bin>();
            CaPublicKeysInsertuser = new HashSet<CaPublicKeys>();
            CaPublicKeysLastupdateuser = new HashSet<CaPublicKeys>();
            CommissionInsertuser = new HashSet<Commission>();
            CommissionLastupdateuser = new HashSet<Commission>();
            CommunicationInsertuser = new HashSet<Communication>();
            CommunicationLastupdateuser = new HashSet<Communication>();
            ConstantInsertuser = new HashSet<Constant>();
            ConstantLastupdateuser = new HashSet<Constant>();
            ContactinfoInsertuser = new HashSet<Contactinfo>();
            ContactinfoLastupdateuser = new HashSet<Contactinfo>();
            CurrencyInsertuser = new HashSet<Currency>();
            CurrencyLastupdateuser = new HashSet<Currency>();
            EmvProfileInsertuser = new HashSet<EmvProfile>();
            EmvProfileLastupdateuser = new HashSet<EmvProfile>();
            IssuerInsertuser = new HashSet<Issuer>();
            IssuerLastupdateuser = new HashSet<Issuer>();
            MerchantInsertuser = new HashSet<Merchant>();
            MerchantLastupdateuser = new HashSet<Merchant>();
            PermissionData = new HashSet<PermissionData>();
            PermissionInsertuser = new HashSet<Permission>();
            PermissionLastupdateuser = new HashSet<Permission>();
            PermissionPropertyInsertuser = new HashSet<PermissionProperty>();
            PermissionPropertyLastupdateuser = new HashSet<PermissionProperty>();
            ResponseDataInsertuser = new HashSet<ResponseData>();
            ResponseDataLastupdateuser = new HashSet<ResponseData>();
            TerminalAcquirerMapInsertuser = new HashSet<TerminalAcquirerMap>();
            TerminalAcquirerMapLastupdateuser = new HashSet<TerminalAcquirerMap>();
            TerminalInsertuser = new HashSet<Terminal>();
            TerminalLastupdateuser = new HashSet<Terminal>();
        }

        [Key]
        public int UserId { get; set; }
        public int UsertypeId { get; set; }

        [Required]
        [StringLength(25)]
        public string Name { get; set; }

        [Required]
        [StringLength(25)]
        public string Surname { get; set; }

        [Required]
        [StringLength(25)]
        public string Suffix { get; set; }

        [Required]
        [StringLength(20)]
        public string Username { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; }

        [Required]
        [StringLength(100)]
        public string Email { get; set; }
        public DateTime? Changepassworddate { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public Constant StatusNavigation { get; set; }
        public Constant Usertype { get; set; }
        public ICollection<Acquirer> AcquirerInsertuser { get; set; }
        public ICollection<Acquirer> AcquirerLastupdateuser { get; set; }
        public ICollection<AuditLog> AuditLog { get; set; }
        public ICollection<Bin> BinInsertuser { get; set; }
        public ICollection<Bin> BinLastupdateuser { get; set; }
        public ICollection<CaPublicKeys> CaPublicKeysInsertuser { get; set; }
        public ICollection<CaPublicKeys> CaPublicKeysLastupdateuser { get; set; }
        public ICollection<Commission> CommissionInsertuser { get; set; }
        public ICollection<Commission> CommissionLastupdateuser { get; set; }
        public ICollection<Communication> CommunicationInsertuser { get; set; }
        public ICollection<Communication> CommunicationLastupdateuser { get; set; }
        public ICollection<Constant> ConstantInsertuser { get; set; }
        public ICollection<Constant> ConstantLastupdateuser { get; set; }
        public ICollection<Contactinfo> ContactinfoInsertuser { get; set; }
        public ICollection<Contactinfo> ContactinfoLastupdateuser { get; set; }
        public ICollection<Currency> CurrencyInsertuser { get; set; }
        public ICollection<Currency> CurrencyLastupdateuser { get; set; }
        public ICollection<EmvProfile> EmvProfileInsertuser { get; set; }
        public ICollection<EmvProfile> EmvProfileLastupdateuser { get; set; }
        public ICollection<Issuer> IssuerInsertuser { get; set; }
        public ICollection<Issuer> IssuerLastupdateuser { get; set; }
        public ICollection<Merchant> MerchantInsertuser { get; set; }
        public ICollection<Merchant> MerchantLastupdateuser { get; set; }
        public ICollection<PermissionData> PermissionData { get; set; }
        public ICollection<Permission> PermissionInsertuser { get; set; }
        public ICollection<Permission> PermissionLastupdateuser { get; set; }
        public ICollection<PermissionProperty> PermissionPropertyInsertuser { get; set; }
        public ICollection<PermissionProperty> PermissionPropertyLastupdateuser { get; set; }
        public ICollection<ResponseData> ResponseDataInsertuser { get; set; }
        public ICollection<ResponseData> ResponseDataLastupdateuser { get; set; }
        public ICollection<TerminalAcquirerMap> TerminalAcquirerMapInsertuser { get; set; }
        public ICollection<TerminalAcquirerMap> TerminalAcquirerMapLastupdateuser { get; set; }
        public ICollection<Terminal> TerminalInsertuser { get; set; }
        public ICollection<Terminal> TerminalLastupdateuser { get; set; }
    }
}

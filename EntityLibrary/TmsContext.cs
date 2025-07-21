using Microsoft.EntityFrameworkCore;
using System.Threading;
using Verisoft.EntityLibrary.Model;

namespace Verisoft.EntityLibrary
{
    public partial class TmsContext : DbContext
    {
        public TmsContext()
        {

        }

        public TmsContext(DbContextOptions<TmsContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Acquirer> Acquirer { get; set; }
        public virtual DbSet<Application> Application { get; set; }
        public virtual DbSet<Attachment> Attachment { get; set; }
        public virtual DbSet<AuditLog> AuditLog { get; set; }
        public virtual DbSet<AuditLogDetail> AuditLogDetail { get; set; }
        public virtual DbSet<Bin> Bin { get; set; }
        public virtual DbSet<CaPublicKeys> CaPublicKeys { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<Certificates> Certificates { get; set; }
        public virtual DbSet<Chain> Chain { get; set; }
        public virtual DbSet<Commission> Commission { get; set; }
        public virtual DbSet<Communication> Communication { get; set; }
        public virtual DbSet<Constant> Constant { get; set; }
        public virtual DbSet<Contactinfo> Contactinfo { get; set; }
        public virtual DbSet<CountryCodes> CountryCodes { get; set; }
        public virtual DbSet<Currency> Currency { get; set; }
        public virtual DbSet<Email> Email { get; set; }
        public virtual DbSet<Emailsender> Emailsender { get; set; }
        public virtual DbSet<EmvProfile> EmvProfile { get; set; }
        public virtual DbSet<Ftp> Ftp { get; set; }
        public virtual DbSet<IsoMessage> IsoMessage { get; set; }
        public virtual DbSet<IsoMessageDetail> IsoMessageDetail { get; set; }
        public virtual DbSet<Issuer> Issuer { get; set; }
        public virtual DbSet<Merchant> Merchant { get; set; }
        public virtual DbSet<MerchantCategoryCode> MerchantCategoryCode { get; set; }
        public virtual DbSet<MerchantCategoryGroup> MerchantCategoryGroup { get; set; }
        public virtual DbSet<MerchantProduct> MerchantProduct { get; set; }
        public virtual DbSet<MigrationHistory> MigrationHistory { get; set; }
        public virtual DbSet<NetworkMessages> NetworkMessages { get; set; }
        public virtual DbSet<NlogHistory> NlogHistory { get; set; }
        public virtual DbSet<OTPToken> OTPToken { get; set; }
        public virtual DbSet<Page> Page { get; set; }
        public virtual DbSet<PagePermission> PagePermission { get; set; }
        public virtual DbSet<ParamTableRelations> ParamTableRelations { get; set; }
        public virtual DbSet<Permission> Permission { get; set; }
        public virtual DbSet<PermissionData> PermissionData { get; set; }
        public virtual DbSet<PermissionProperty> PermissionProperty { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<ResponseCodes> ResponseCodes { get; set; }
        public virtual DbSet<ResponseData> ResponseData { get; set; }
        public virtual DbSet<Sms> Sms { get; set; }
        public virtual DbSet<Smssender> Smssender { get; set; }
        public virtual DbSet<Smssenderparameter> Smssenderparameter { get; set; }
        public virtual DbSet<TableVersions> TableVersions { get; set; }
        public virtual DbSet<Terminal> Terminal { get; set; }
        public virtual DbSet<TerminalAcquirerMap> TerminalAcquirerMap { get; set; }
        public virtual DbSet<TerminalDevice> TerminalDevice { get; set; }
        public virtual DbSet<TransactionCategoryCode> TransactionCategoryCode { get; set; }
        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<UserRole> UserRole { get; set; }
        public virtual DbSet<UserRolePageMap> UserRolePageMap { get; set; }
        public virtual DbSet<IsoMessageF63Detail> IsoMessageF63Detail { get; set; }
        public virtual DbSet<TransactionHost> TransactionHost { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "2.2.0-preview3-35497");

            modelBuilder.Entity<Acquirer>(entity =>
            {
                entity.ToTable("ACQUIRER", "CARDIX");

                entity.Property(e => e.AcquirerId).HasColumnName("ACQUIRER_ID");

                entity.Property(e => e.AcquirerCode)
                    .IsRequired()
                    .HasColumnName("ACQUIRER_CODE")
                    .HasMaxLength(4);

                entity.Property(e => e.DisplayName)
                    .HasColumnName("DISPLAY_NAME")
                    .HasMaxLength(16);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.ShortName)
                    .HasColumnName("SHORT_NAME")
                    .HasMaxLength(16);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.AcquirerInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ACQUIRER_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.AcquirerLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_ACQUIRER_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Acquirer)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ACQUIRER_STATUS");
            });

            modelBuilder.Entity<Application>(entity =>
            {
                entity.ToTable("APPLICATION", "CARDIX");

                entity.Property(e => e.ApplicationId).HasColumnName("APPLICATION_ID");

                entity.Property(e => e.ApplicationChecksum)
                    .IsRequired()
                    .HasColumnName("APPLICATION_CHECKSUM")
                    .HasMaxLength(150);

                entity.Property(e => e.ApplicationData).HasColumnName("APPLICATION_DATA");

                entity.Property(e => e.ApplicationFilename)
                    .IsRequired()
                    .HasColumnName("APPLICATION_FILENAME")
                    .HasMaxLength(100);

                entity.Property(e => e.ApplicationFtpId).HasColumnName("APPLICATION_FTP_ID");

                entity.Property(e => e.ApplicationVersion)
                    .IsRequired()
                    .HasColumnName("APPLICATION_VERSION")
                    .HasMaxLength(50);

                entity.Property(e => e.ApplicationVersionName)
                    .IsRequired()
                    .HasColumnName("APPLICATION_VERSION_NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.ApplicationFtp)
                    .WithMany(p => p.Application)
                    .HasForeignKey(d => d.ApplicationFtpId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_APPLICATION_FTP");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.ApplicationInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_APPLICATION_CONSTANT_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.ApplicationLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_APPLICATION_LASTUSERID");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Application)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<Attachment>(entity =>
            {
                entity.ToTable("ATTACHMENT", "NOTIFICATION");

                entity.Property(e => e.AttachmentId).HasColumnName("ATTACHMENT_ID");

                entity.Property(e => e.EmailId).HasColumnName("EMAIL_ID");

                entity.Property(e => e.Filename)
                    .HasColumnName("FILENAME")
                    .HasMaxLength(200);

                entity.Property(e => e.Filepath)
                    .HasColumnName("FILEPATH")
                    .HasMaxLength(1000);

                entity.HasOne(d => d.Email)
                    .WithMany(p => p.Attachment)
                    .HasForeignKey(d => d.EmailId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ATTACHMENT_EMAIL");
            });
            modelBuilder.Entity<IsoMessageF63Detail>(entity =>
            {
                entity.ToTable("ISO_MESSAGE_F63_DETAIL", "CARDIx");

                entity.Property(e => e.F63DetailId).HasColumnName("F63_DETAIL_ID");

                entity.Property(e => e.IsoMessageId).HasColumnName("ISO_MESSAGE_ID");

                entity.Property(e => e.Tag).HasColumnName("TAG");

                entity.Property(e => e.Value).HasColumnName("VALUE");
            });
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AUDIT_LOG", "LOG");

                entity.Property(e => e.AuditLogId).HasColumnName("AUDIT_LOG_ID");

                entity.Property(e => e.Eventdateutc)
                    .HasColumnName("EVENTDATEUTC")
                    .HasColumnType("datetime");

                entity.Property(e => e.Eventtype)
                    .IsRequired()
                    .HasColumnName("EVENTTYPE")
                    .HasMaxLength(10);

                entity.Property(e => e.PrimaryKeyId).HasColumnName("PRIMARY_KEY_ID");

                entity.Property(e => e.Typefullname)
                    .IsRequired()
                    .HasColumnName("TYPEFULLNAME")
                    .HasMaxLength(512);

                entity.Property(e => e.UserId).HasColumnName("USER_ID");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.AuditLog)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_AUDIT_LOG_USER");
            });

            modelBuilder.Entity<AuditLogDetail>(entity =>
            {
                entity.ToTable("AUDIT_LOG_DETAIL", "LOG");

                entity.Property(e => e.AuditLogDetailId).HasColumnName("AUDIT_LOG_DETAIL_ID");

                entity.Property(e => e.AuditLogId).HasColumnName("AUDIT_LOG_ID");

                entity.Property(e => e.Newvalue).HasColumnName("NEWVALUE");

                entity.Property(e => e.Originalvalue).HasColumnName("ORIGINALVALUE");

                entity.Property(e => e.Propertyname)
                    .IsRequired()
                    .HasColumnName("PROPERTYNAME")
                    .HasMaxLength(256);

                entity.HasOne(d => d.AuditLog)
                    .WithMany(p => p.AuditLogDetail)
                    .HasForeignKey(d => d.AuditLogId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_AUDIT_LOG_ID");
            });

            modelBuilder.Entity<Bin>(entity =>
            {
                entity.ToTable("BIN", "CARDIX");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.Property(e => e.BinId).HasColumnName("BIN_ID");

                entity.Property(e => e.AcquirerId).HasColumnName("ACQUIRER_ID");

                entity.Property(e => e.BinNumber)
                    .IsRequired()
                    .HasColumnName("BIN_NUMBER")
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.BrandId).HasColumnName("BRAND_ID");

                entity.Property(e => e.BrandShare).HasColumnName("BRAND_SHARE");

                entity.Property(e => e.CardTypeId).HasColumnName("CARD_TYPE_ID");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.IssuerId).HasColumnName("ISSUER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.SharedBrandId).HasColumnName("SHARED_BRAND_ID");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Acquirer)
                    .WithMany(p => p.Bin)
                    .HasForeignKey(d => d.AcquirerId)
                    .HasConstraintName("FK_BIN_ACQUIRER");

                entity.HasOne(d => d.Brand)
                    .WithMany(p => p.BinBrand)
                    .HasForeignKey(d => d.BrandId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_BIN_BRAND");

                entity.HasOne(d => d.BrandShareNavigation)
                    .WithMany(p => p.BinBrandShareNavigation)
                    .HasForeignKey(d => d.BrandShare)
                    .HasConstraintName("FK_BIN_BRAND_SHARE");

                entity.HasOne(d => d.CardType)
                    .WithMany(p => p.BinCardType)
                    .HasForeignKey(d => d.CardTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_BIN_CARD_TYPE");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.BinInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_BIN_INSERTUSER");

                entity.HasOne(d => d.Issuer)
                    .WithMany(p => p.Bin)
                    .HasForeignKey(d => d.IssuerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_BIN_ISSUER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.BinLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_BIN_LASTUPDATEUSER");

                entity.HasOne(d => d.SharedBrand)
                    .WithMany(p => p.BinSharedBrand)
                    .HasForeignKey(d => d.SharedBrandId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_BIN_LOYALTY_BRAND");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.BinStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .HasConstraintName("FK_CARDIX.BIN_CARDIX.CONSTANT_STATUS");
            });

            modelBuilder.Entity<CaPublicKeys>(entity =>
            {
                entity.ToTable("CA_PUBLIC_KEYS", "CARDIX");

                entity.Property(e => e.CaPublicKeysId).HasColumnName("CA_PUBLIC_KEYS_ID");

                entity.Property(e => e.CapkAlgorithmIndicator)
                    .IsRequired()
                    .HasColumnName("CAPK_ALGORITHM_INDICATOR")
                    .HasMaxLength(2);

                entity.Property(e => e.CapkChecksum)
                    .HasColumnName("CAPK_CHECKSUM")
                    .HasMaxLength(40);

                entity.Property(e => e.CapkExponent)
                    .IsRequired()
                    .HasColumnName("CAPK_EXPONENT")
                    .HasMaxLength(6);

                entity.Property(e => e.CapkHashAlgorithmIndicator)
                    .IsRequired()
                    .HasColumnName("CAPK_HASH_ALGORITHM_INDICATOR")
                    .HasMaxLength(2);

                entity.Property(e => e.CapkIndex)
                    .IsRequired()
                    .HasColumnName("CAPK_INDEX")
                    .HasMaxLength(2);

                entity.Property(e => e.CapkModulus)
                    .IsRequired()
                    .HasColumnName("CAPK_MODULUS")
                    .HasMaxLength(600);

                entity.Property(e => e.CapkRid)
                    .IsRequired()
                    .HasColumnName("CAPK_RID")
                    .HasMaxLength(10);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.CaPublicKeysInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CA _PUBLIC_KEYS_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.CaPublicKeysLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CA _PUBLIC_KEYS_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.CaPublicKeys)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CA _PUBLIC_KEYS_STATUS");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("CATEGORY", "CARDIX");

                entity.Property(e => e.CategoryId).HasColumnName("CATEGORY_ID");

                entity.Property(e => e.Displayorder).HasColumnName("DISPLAYORDER");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.Picture)
                    .HasColumnName("PICTURE")
                    .HasMaxLength(250);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.CategoryInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CATEGORY_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.CategoryLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CATEGORY_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Category)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CATEGORY_STATUS");
            });

            modelBuilder.Entity<Certificates>(entity =>
            {
                entity.HasKey(e => e.CertificateId)
                    .HasName("PK_CARDIX.CERTIFICATES");

                entity.ToTable("CERTIFICATES", "CARDIX");

                entity.HasIndex(e => e.CertificateType)
                    .HasName("IX_CER_TYPE");

                entity.HasIndex(e => e.InsertuserId)
                    .HasName("IX_INSERTUSER_ID");

                entity.HasIndex(e => e.LastupdateuserId)
                    .HasName("IX_LASTUPDATEUSER_ID");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.Property(e => e.CertificateId).HasColumnName("CERTIFICATE_ID");

                entity.Property(e => e.CertificateDisplayname)
                    .HasColumnName("CERTIFICATE_DISPLAYNAME")
                    .HasMaxLength(100);

                entity.Property(e => e.CertificateFile)
                    .HasColumnName("CERTIFICATE_FILE")
                    .HasMaxLength(100);

                entity.Property(e => e.CertificateFriendlyName)
                    .HasColumnName("CERTIFICATE_FRIENDLY_NAME")
                    .HasMaxLength(250);

                entity.Property(e => e.CertificateFullData).HasColumnName("CERTIFICATE_FULL_DATA");

                entity.Property(e => e.CertificateIssuedBy)
                    .HasColumnName("CERTIFICATE_ISSUED_BY")
                    .HasMaxLength(250);

                entity.Property(e => e.CertificateIssuedTo)
                    .HasColumnName("CERTIFICATE_ISSUED_TO")
                    .HasMaxLength(250);

                entity.Property(e => e.CertificateIssuer)
                    .HasColumnName("CERTIFICATE_ISSUER")
                    .HasMaxLength(250);

                entity.Property(e => e.CertificateSerialNo)
                    .HasColumnName("CERTIFICATE_SERIAL_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.CertificateSignAlgorithm)
                    .HasColumnName("CERTIFICATE_SIGN_ALGORITHM")
                    .HasMaxLength(25);

                entity.Property(e => e.CertificateSubject)
                    .HasColumnName("CERTIFICATE_SUBJECT")
                    .HasMaxLength(250);

                entity.Property(e => e.CertificateTableId).HasColumnName("CERTIFICATE_TABLE_ID");

                entity.Property(e => e.CertificateThumbprint)
                    .HasColumnName("CERTIFICATE_THUMBPRINT")
                    .HasMaxLength(80);

                entity.Property(e => e.CertificateType).HasColumnName("CERTIFICATE_TYPE");

                entity.Property(e => e.CertificateValidFrom)
                    .HasColumnName("CERTIFICATE_VALID_FROM")
                    .HasColumnType("datetime");

                entity.Property(e => e.CertificateValidTo)
                    .HasColumnName("CERTIFICATE_VALID_TO")
                    .HasColumnType("datetime");

                entity.Property(e => e.CertificateVersion)
                    .HasColumnName("CERTIFICATE_VERSION")
                    .HasMaxLength(10);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Status).HasColumnName("STATUS");
                entity.Property(e => e.IS_NEW_CERTIFICATE).HasColumnName("IS_NEW_CERTIFICATE");

                entity.HasOne(d => d.CertificateTypeNavigation)
                    .WithMany(p => p.CertificatesCertificateTypeNavigation)
                    .HasForeignKey(d => d.CertificateType)
                    .HasConstraintName("FK_CARDIX.CERTIFICATES_CARDIX.CONSTANT_CER_TYPE");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.CertificatesInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.CERTIFICATES_CARDIX.USER_INSERTUSER_ID");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.CertificatesLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CARDIX.CERTIFICATES_CARDIX.USER_LASTUPDATEUSER_ID");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.CertificatesStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.CERTIFICATES_CARDIX.CONSTANT_STATUS");
            });

            modelBuilder.Entity<Chain>(entity =>
            {
                entity.ToTable("CHAIN", "CARDIX");

                entity.HasIndex(e => e.InsertuserId)
                    .HasName("IX_INSERTUSER_ID");

                entity.HasIndex(e => e.LastupdateuserId)
                    .HasName("IX_LASTUPDATEUSER_ID");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.Property(e => e.ChainId).HasColumnName("CHAIN_ID");

                entity.Property(e => e.ChainCode)
                    .IsRequired()
                    .HasColumnName("CHAIN_CODE")
                    .HasMaxLength(15)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(40);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.ChainInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.CHAIN_CARDIX.USER_INSERTUSER_ID");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.ChainLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CARDIX.CHAIN_CARDIX.USER_LASTUPDATEUSER_ID");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Chain)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.CHAIN_CARDIX.CONSTANT_STATUS");
            });

            modelBuilder.Entity<Commission>(entity =>
            {
                entity.ToTable("COMMISSION", "CARDIX");

                entity.Property(e => e.CommissionId).HasColumnName("COMMISSION_ID");

                entity.Property(e => e.BrandId).HasColumnName("BRAND_ID");

                entity.Property(e => e.CommissionRate)
                    .HasColumnName("COMMISSION_RATE")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.ObjectId).HasColumnName("OBJECT_ID");

                entity.Property(e => e.ObjecttypeId).HasColumnName("OBJECTTYPE_ID");

                entity.Property(e => e.ProductTypeId).HasColumnName("PRODUCT_TYPE_ID");

                entity.Property(e => e.Threshold)
                    .HasColumnName("THRESHOLD")
                    .HasColumnType("decimal(18, 4)");

                entity.HasOne(d => d.Brand)
                    .WithMany(p => p.CommissionBrand)
                    .HasForeignKey(d => d.BrandId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_COMMISSION_BRAND");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.CommissionInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_COMMISSION_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.CommissionLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_COMMISSION_LASTUPDATEUSER");

                entity.HasOne(d => d.ProductType)
                    .WithMany(p => p.CommissionProductType)
                    .HasForeignKey(d => d.ProductTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_COMMISSION_COMMISION_TYPE");
            });

            modelBuilder.Entity<Communication>(entity =>
            {
                entity.ToTable("COMMUNICATION", "CARDIX");

                entity.Property(e => e.CommunicationId).HasColumnName("COMMUNICATION_ID");

                entity.Property(e => e.EthernetAuthHostIp1)
                    .HasColumnName("ETHERNET_AUTH_HOST_IP1")
                    .HasMaxLength(15);

                entity.Property(e => e.EthernetAuthHostIp2)
                    .HasColumnName("ETHERNET_AUTH_HOST_IP2")
                    .HasMaxLength(15);

                entity.Property(e => e.EthernetAuthHostIp3)
                    .HasColumnName("ETHERNET_AUTH_HOST_IP3")
                    .HasMaxLength(15);

                entity.Property(e => e.EthernetAuthHostPort1).HasColumnName("ETHERNET_AUTH_HOST_PORT1");

                entity.Property(e => e.EthernetAuthHostPort2).HasColumnName("ETHERNET_AUTH_HOST_PORT2");

                entity.Property(e => e.EthernetAuthHostPort3).HasColumnName("ETHERNET_AUTH_HOST_PORT3");

                entity.Property(e => e.EthernetParamHostIp1)
                    .HasColumnName("ETHERNET_PARAM_HOST_IP1")
                    .HasMaxLength(15);

                entity.Property(e => e.EthernetParamHostIp2)
                    .HasColumnName("ETHERNET_PARAM_HOST_IP2")
                    .HasMaxLength(15);

                entity.Property(e => e.EthernetParamHostIp3)
                    .HasColumnName("ETHERNET_PARAM_HOST_IP3")
                    .HasMaxLength(15);

                entity.Property(e => e.EthernetParamHostPort1).HasColumnName("ETHERNET_PARAM_HOST_PORT1");

                entity.Property(e => e.EthernetParamHostPort2).HasColumnName("ETHERNET_PARAM_HOST_PORT2");

                entity.Property(e => e.EthernetParamHostPort3).HasColumnName("ETHERNET_PARAM_HOST_PORT3");

                entity.Property(e => e.GprsApn)
                    .HasColumnName("GPRS_APN")
                    .HasMaxLength(16);

                entity.Property(e => e.GprsAuthHostIp1)
                    .HasColumnName("GPRS_AUTH_HOST_IP1")
                    .HasMaxLength(15);

                entity.Property(e => e.GprsAuthHostIp2)
                    .HasColumnName("GPRS_AUTH_HOST_IP2")
                    .HasMaxLength(15);

                entity.Property(e => e.GprsAuthHostIp3)
                    .HasColumnName("GPRS_AUTH_HOST_IP3")
                    .HasMaxLength(15);

                entity.Property(e => e.GprsAuthHostPort1).HasColumnName("GPRS_AUTH_HOST_PORT1");

                entity.Property(e => e.GprsAuthHostPort2).HasColumnName("GPRS_AUTH_HOST_PORT2");

                entity.Property(e => e.GprsAuthHostPort3).HasColumnName("GPRS_AUTH_HOST_PORT3");

                entity.Property(e => e.GprsLoginName)
                    .HasColumnName("GPRS_LOGIN_NAME")
                    .HasMaxLength(33);

                entity.Property(e => e.GprsLoginPass)
                    .HasColumnName("GPRS_LOGIN_PASS")
                    .HasMaxLength(33);

                entity.Property(e => e.GprsParamHostIp1)
                    .HasColumnName("GPRS_PARAM_HOST_IP1")
                    .HasMaxLength(15);

                entity.Property(e => e.GprsParamHostIp2)
                    .HasColumnName("GPRS_PARAM_HOST_IP2")
                    .HasMaxLength(15);

                entity.Property(e => e.GprsParamHostIp3)
                    .HasColumnName("GPRS_PARAM_HOST_IP3")
                    .HasMaxLength(15);

                entity.Property(e => e.GprsParamHostPort1).HasColumnName("GPRS_PARAM_HOST_PORT1");

                entity.Property(e => e.GprsParamHostPort2).HasColumnName("GPRS_PARAM_HOST_PORT2");

                entity.Property(e => e.GprsParamHostPort3).HasColumnName("GPRS_PARAM_HOST_PORT3");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.CommunicationInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_COMMUNICATION_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.CommunicationLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_COMMUNICATION_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Communication)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_COMMUNICATION_STATUS");
            });

            modelBuilder.Entity<Constant>(entity =>
            {
                entity.ToTable("CONSTANT", "CARDIX");

                entity.Property(e => e.ConstantId).HasColumnName("CONSTANT_ID");

                entity.Property(e => e.ConstantDisplay)
                    .IsRequired()
                    .HasColumnName("CONSTANT_DISPLAY")
                    .HasMaxLength(100);

                entity.Property(e => e.ConstantName)
                    .IsRequired()
                    .HasColumnName("CONSTANT_NAME")
                    .HasMaxLength(32)
                    .IsUnicode(false);

                entity.Property(e => e.ConstantValue)
                    .HasColumnName("CONSTANT_VALUE")
                    .HasMaxLength(100);

                entity.Property(e => e.Displayorder).HasColumnName("DISPLAYORDER");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.PageTitle)
                    .HasColumnName("PAGE_TITLE")
                    .HasMaxLength(100);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.ConstantInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CONSTANT_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.ConstantLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CONSTANT_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.InverseStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<Contactinfo>(entity =>
            {
                entity.ToTable("CONTACTINFO", "CARDIX");

                entity.Property(e => e.ContactinfoId).HasColumnName("CONTACTINFO_ID");

                entity.Property(e => e.Address)
                    .HasColumnName("ADDRESS")
                    .HasMaxLength(240);

                entity.Property(e => e.Address2)
                    .HasColumnName("ADDRESS2")
                    .HasMaxLength(240);

                entity.Property(e => e.Alternateemail)
                    .HasColumnName("ALTERNATEEMAIL")
                    .HasMaxLength(50);

                entity.Property(e => e.Alternatephone)
                    .HasColumnName("ALTERNATEPHONE")
                    .HasMaxLength(20);

                entity.Property(e => e.City)
                    .HasColumnName("CITY")
                    .HasMaxLength(50);

                entity.Property(e => e.ContactinfotypeId).HasColumnName("CONTACTINFOTYPE_ID");

                entity.Property(e => e.Country)
                    .HasColumnName("COUNTRY")
                    .HasMaxLength(50);

                entity.Property(e => e.Email)
                    .HasColumnName("EMAIL")
                    .HasMaxLength(50);

                entity.Property(e => e.Fax)
                    .HasColumnName("FAX")
                    .HasMaxLength(20);

                entity.Property(e => e.Firstname)
                    .HasColumnName("FIRSTNAME")
                    .HasMaxLength(50);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastname)
                    .HasColumnName("LASTNAME")
                    .HasMaxLength(50);

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Mobile)
                    .HasColumnName("MOBILE")
                    .HasMaxLength(20);

                entity.Property(e => e.ObjectId).HasColumnName("OBJECT_ID");

                entity.Property(e => e.ObjecttypeId).HasColumnName("OBJECTTYPE_ID");

                entity.Property(e => e.Phone)
                    .HasColumnName("PHONE")
                    .HasMaxLength(20);

                entity.Property(e => e.Postcode)
                    .HasColumnName("POSTCODE")
                    .HasMaxLength(10);

                entity.Property(e => e.State)
                    .HasColumnName("STATE")
                    .HasMaxLength(50);

                entity.Property(e => e.Suffix)
                    .HasColumnName("SUFFIX")
                    .HasMaxLength(25);

                entity.Property(e => e.Taxnumber)
                    .HasColumnName("TAXNUMBER")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Taxoffice)
                    .HasColumnName("TAXOFFICE")
                    .HasMaxLength(20);

                entity.Property(e => e.Web)
                    .HasColumnName("WEB")
                    .HasMaxLength(50);

                entity.HasOne(d => d.Contactinfotype)
                    .WithMany(p => p.ContactinfoContactinfotype)
                    .HasForeignKey(d => d.ContactinfotypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CONTACTINFO_CONSTANT_CONTACTINFOTYPE");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.ContactinfoInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .HasConstraintName("FK_CONTACTINFO_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.ContactinfoLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CONTACTINFO_LASTUPDATEUSER");

                entity.HasOne(d => d.Objecttype)
                    .WithMany(p => p.ContactinfoObjecttype)
                    .HasForeignKey(d => d.ObjecttypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CONTACTINFO_CONSTANT_OBJECTTYPE");
            });

            modelBuilder.Entity<CountryCodes>(entity =>
            {
                entity.HasKey(e => e.CountryCodeId)
                    .HasName("PK_CARDIX.COUNTRY_CODES");

                entity.ToTable("COUNTRY_CODES", "CARDIX");

                entity.HasIndex(e => e.InsertuserId)
                    .HasName("IX_INSERTUSER_ID");

                entity.HasIndex(e => e.LastupdateuserId)
                    .HasName("IX_LASTUPDATEUSER_ID");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.Property(e => e.CountryCodeId).HasColumnName("COUNTRY_CODE_ID");

                entity.Property(e => e.Alpha2code)
                    .HasColumnName("ALPHA2CODE")
                    .HasMaxLength(50);

                entity.Property(e => e.Alpha3code)
                    .HasColumnName("ALPHA3CODE")
                    .HasMaxLength(50);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.Numericcode)
                    .HasColumnName("NUMERICCODE")
                    .HasMaxLength(50);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.CountryCodesInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.COUNTRY_CODES_CARDIX.USER_INSERTUSER_ID");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.CountryCodesLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CARDIX.COUNTRY_CODES_CARDIX.USER_LASTUPDATEUSER_ID");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.CountryCodes)
                    .HasForeignKey(d => d.Status)
                    .HasConstraintName("FK_CARDIX.COUNTRY_CODES_CARDIX.CONSTANT_STATUS");
            });

            modelBuilder.Entity<Currency>(entity =>
            {
                entity.ToTable("CURRENCY", "CARDIX");

                entity.Property(e => e.CurrencyId).HasColumnName("CURRENCY_ID");

                entity.Property(e => e.Alphabeticcode)
                    .IsRequired()
                    .HasColumnName("ALPHABETICCODE")
                    .HasMaxLength(3)
                    .IsUnicode(false);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Isfundyesno).HasColumnName("ISFUNDYESNO");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Minorunit)
                    .HasColumnName("MINORUNIT")
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(100);

                entity.Property(e => e.Numericcode)
                    .IsRequired()
                    .HasColumnName("NUMERICCODE")
                    .HasMaxLength(3)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.CurrencyInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CURRENCY_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.CurrencyLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CURRENCY_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Currency)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CURRENCY_STATUS");
            });

            modelBuilder.Entity<Email>(entity =>
            {
                entity.ToTable("EMAIL", "NOTIFICATION");

                entity.HasIndex(e => e.TerminalId)
                    .HasName("IX_TERMINAL_ID");

                entity.Property(e => e.EmailId).HasColumnName("EMAIL_ID");

                entity.Property(e => e.Bcc)
                    .HasColumnName("BCC")
                    .HasMaxLength(200);

                entity.Property(e => e.Cc)
                    .HasColumnName("CC")
                    .HasMaxLength(200);

                entity.Property(e => e.Content).HasColumnName("CONTENT"); 

                 entity.Property(e => e.TraceNo).HasColumnName("TRACE_NO");
                
                entity.Property(e => e.SecurityCode).HasColumnName("SECURITY_CODE");

                entity.Property(e => e.DeviceType).HasColumnName("DEVICE_TYPE");

                entity.Property(e => e.EmailsenderId).HasColumnName("EMAILSENDER_ID");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Priority)
                    .HasColumnName("PRIORITY")
                    .HasDefaultValueSql("((100))");

                entity.Property(e => e.Receiver)
                    .HasColumnName("RECEIVER")
                    .HasMaxLength(200);

                entity.Property(e => e.Result)
                    .HasColumnName("RESULT")
                    .HasMaxLength(2000);

                entity.Property(e => e.Senddate)
                    .HasColumnName("SENDDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Sender)
                    .HasColumnName("SENDER")
                    .HasMaxLength(200);

                entity.Property(e => e.Sendservice)
                    .HasColumnName("SENDSERVICE")
                    .HasMaxLength(200);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.Subject)
                    .HasColumnName("SUBJECT")
                    .HasMaxLength(1000);

                entity.Property(e => e.TerminalId).HasColumnName("TERMINAL_ID");

                entity.HasOne(d => d.Emailsender)
                    .WithMany(p => p.Email)
                    .HasForeignKey(d => d.EmailsenderId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMAIL_EMAILSENDER");

                entity.HasOne(d => d.Terminal)
                    .WithMany(p => p.Email)
                    .HasForeignKey(d => d.TerminalId)
                    .HasConstraintName("FK_NOTIFICATION.EMAIL_CARDIX.TERMINAL_TERMINAL_ID");
            });

            modelBuilder.Entity<Emailsender>(entity =>
            {
                entity.ToTable("EMAILSENDER", "NOTIFICATION");

                entity.HasIndex(e => e.InsertuserId)
                    .HasName("IX_INSERTUSER_ID");

                entity.HasIndex(e => e.LastupdateuserId)
                    .HasName("IX_LASTUPDATEUSER_ID");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.Property(e => e.EmailsenderId).HasColumnName("EMAILSENDER_ID");

                entity.Property(e => e.DeliveryMethod).HasColumnName("DELIVERY_METHOD");

                entity.Property(e => e.DisplayName)
                    .IsRequired()
                    .HasColumnName("DISPLAY_NAME")
                    .HasMaxLength(100);

                entity.Property(e => e.EmailAddress)
                    .IsRequired()
                    .HasColumnName("EMAIL_ADDRESS")
                    .HasMaxLength(100);

                entity.Property(e => e.EnableSsl).HasColumnName("ENABLE_SSL");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.IsBodyHtml).HasColumnName("IS_BODY_HTML");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(40);

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasColumnName("PASSWORD")
                    .HasMaxLength(100);

                entity.Property(e => e.Priority).HasColumnName("PRIORITY");

                entity.Property(e => e.SmtpPort).HasColumnName("SMTP_PORT");

                entity.Property(e => e.SmtpServer)
                    .IsRequired()
                    .HasColumnName("SMTP_SERVER")
                    .HasMaxLength(100);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.UseDefaultCredentials).HasColumnName("USE_DEFAULT_CREDENTIALS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.EmailsenderInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .HasConstraintName("FK_NOTIFICATION.EMAILSENDER_CARDIX.USER_INSERTUSER_ID");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.EmailsenderLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_NOTIFICATION.EMAILSENDER_CARDIX.USER_LASTUPDATEUSER_ID");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Emailsender)
                    .HasForeignKey(d => d.Status)
                    .HasConstraintName("FK_NOTIFICATION.EMAILSENDER_CARDIX.CONSTANT_STATUS");
            });

            modelBuilder.Entity<EmvProfile>(entity =>
            {
                entity.ToTable("EMV_PROFILE", "CARDIX");

                entity.Property(e => e.EmvProfileId).HasColumnName("EMV_PROFILE_ID");

                entity.Property(e => e.AdditionalTerminalCapabilities)
                    .HasColumnName("ADDITIONAL_TERMINAL_CAPABILITIES")
                    .HasMaxLength(10);

                entity.Property(e => e.AidTerminal)
                    .HasColumnName("AID_TERMINAL")
                    .HasMaxLength(32);

                entity.Property(e => e.ApplicationSelectionIndicator)
                    .HasColumnName("APPLICATION_SELECTION_INDICATOR")
                    .HasMaxLength(2);

                entity.Property(e => e.CardDataInputCapability)
                    .HasColumnName("CARD_DATA_INPUT_CAPABILITY")
                    .HasMaxLength(2);

                entity.Property(e => e.CvmCapabilityCvmRequired)
                    .HasColumnName("CVM_CAPABILITY_CVM_REQUIRED")
                    .HasMaxLength(2);

                entity.Property(e => e.CvmCapabilityNoCvmRequired)
                    .HasColumnName("CVM_CAPABILITY_NO_CVM_REQUIRED")
                    .HasMaxLength(2);

                entity.Property(e => e.CvmRequiredLimit)
                    .HasColumnName("CVM_REQUIRED_LIMIT")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Ddol)
                    .HasColumnName("DDOL")
                    .HasMaxLength(38);

                entity.Property(e => e.EmvTerminalFloorLimit)
                    .HasColumnName("EMV_TERMINAL_FLOOR_LIMIT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.EnrtyPointTerminalQualifiers)
                    .HasColumnName("ENRTY_POINT_TERMINAL_QUALIFIERS")
                    .HasMaxLength(8);

                entity.Property(e => e.EntryPointAidOptions)
                    .HasColumnName("ENTRY_POINT_AID_OPTIONS")
                    .HasMaxLength(8);

                entity.Property(e => e.EntryPointContactlessTransactionLimit)
                    .HasColumnName("ENTRY_POINT_CONTACTLESS_TRANSACTION_LIMIT")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.EntryPointCvmRequiredLimit)
                    .HasColumnName("ENTRY_POINT_CVM_REQUIRED_LIMIT")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.EntryPointKernelToUse)
                    .HasColumnName("ENTRY_POINT_KERNEL_TO_USE")
                    .HasMaxLength(4);

                entity.Property(e => e.EntryPointReaderContactlessFloorLimit)
                    .HasColumnName("ENTRY_POINT_READER_CONTACTLESS_FLOOR_LIMIT")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.MaxLifetimeOfTornTransactionLogRecord)
                    .HasColumnName("MAX_LIFETIME_OF_TORN_TRANSACTION_LOG_RECORD")
                    .HasMaxLength(4);

                entity.Property(e => e.MaxNumberOfTornTransactionLogRecords)
                    .HasColumnName("MAX_NUMBER_OF_TORN_TRANSACTION_LOG_RECORDS")
                    .HasMaxLength(2);

                entity.Property(e => e.MaxTargetPercUsedForBiasedRandomSel)
                    .HasColumnName("MAX_TARGET_PERC_USED_FOR_BIASED_RANDOM_SEL")
                    .HasMaxLength(2);

                entity.Property(e => e.MessageHoldTime)
                    .HasColumnName("MESSAGE_HOLD_TIME")
                    .HasMaxLength(6);

                entity.Property(e => e.Name)
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.ReaderContactlessFloorLimit)
                    .HasColumnName("READER_CONTACTLESS_FLOOR_LIMIT")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ReaderContactlessTransactionLimitNoOnDevice)
                    .HasColumnName("READER_CONTACTLESS_TRANSACTION_LIMIT_NO_ON_DEVICE")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ReaderContactlessTransactionLimitOnDevice)
                    .HasColumnName("READER_CONTACTLESS_TRANSACTION_LIMIT_ON_DEVICE")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.SecurityCapability)
                    .HasColumnName("SECURITY_CAPABILITY")
                    .HasMaxLength(2);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.TableId).HasColumnName("TABLE_ID");

                entity.Property(e => e.TacDefault)
                    .HasColumnName("TAC_DEFAULT")
                    .HasMaxLength(10);

                entity.Property(e => e.TacDenial)
                    .HasColumnName("TAC_DENIAL")
                    .HasMaxLength(10);

                entity.Property(e => e.TacOnline)
                    .HasColumnName("TAC_ONLINE")
                    .HasMaxLength(10);

                entity.Property(e => e.TargetPercUsedForRandomSelection)
                    .HasColumnName("TARGET_PERC_USED_FOR_RANDOM_SELECTION")
                    .HasMaxLength(2);

                entity.Property(e => e.Tdol)
                    .HasColumnName("TDOL")
                    .HasMaxLength(38);

                entity.Property(e => e.TerminalApplicationVersionNumber)
                    .HasColumnName("TERMINAL_APPLICATION_VERSION_NUMBER")
                    .HasMaxLength(4);

                entity.Property(e => e.TerminalCapabilities)
                    .HasColumnName("TERMINAL_CAPABILITIES")
                    .HasMaxLength(6);

                entity.Property(e => e.TerminalCountryCode)
                    .HasColumnName("TERMINAL_COUNTRY_CODE")
                    .HasMaxLength(10);

                entity.Property(e => e.TerminalType)
                    .HasColumnName("TERMINAL_TYPE")
                    .HasMaxLength(2);

                entity.Property(e => e.ThresholdValueForBiasedRandomSelection)
                    .HasColumnName("THRESHOLD_VALUE_FOR_BIASED_RANDOM_SELECTION")
                    .HasMaxLength(8);

                entity.Property(e => e.TimeOutValue)
                    .HasColumnName("TIME_OUT_VALUE")
                    .HasMaxLength(2);

                entity.Property(e => e.TransactionCurrencyCode)
                    .HasColumnName("TRANSACTION_CURRENCY_CODE")
                    .HasMaxLength(4);

                entity.Property(e => e.TransactionCurrencyExponent)
                    .HasColumnName("TRANSACTION_CURRENCY_EXPONENT")
                    .HasMaxLength(2);

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.EmvProfileInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMV_PROFILE_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.EmvProfileLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_EMV_PROFILE_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.EmvProfile)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMV_PROFILE_STATUS");
            });

            modelBuilder.Entity<Ftp>(entity =>
            {
                entity.ToTable("FTP", "CARDIX");

                entity.Property(e => e.FtpId).HasColumnName("FTP_ID");

                entity.Property(e => e.DestinationFolder)
                    .HasColumnName("DESTINATION_FOLDER")
                    .HasMaxLength(50);

                entity.Property(e => e.Host)
                    .IsRequired()
                    .HasColumnName("HOST")
                    .HasMaxLength(100);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .HasColumnName("NAME")
                    .HasMaxLength(100);

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasColumnName("PASSWORD")
                    .HasMaxLength(100);

                entity.Property(e => e.Port)
                    .HasColumnName("PORT")
                    .HasMaxLength(6);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasColumnName("USERNAME")
                    .HasMaxLength(50);

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.FtpInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FTP_CONSTANT_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.FtpLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_FTP_CONSTANT_LASTUSERID");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Ftp)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<IsoMessage>(entity =>
            {
                entity.ToTable("ISO_MESSAGE", "CARDIX");

                entity.Property(e => e.IsoMessageId).HasColumnName("ISO_MESSAGE_ID");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Message)
                    .IsRequired()
                    .HasColumnName("MESSAGE");
            });

            modelBuilder.Entity<IsoMessageDetail>(entity =>
            {
                entity.ToTable("ISO_MESSAGE_DETAIL", "CARDIX");

                entity.Property(e => e.IsoMessageDetailId).HasColumnName("ISO_MESSAGE_DETAIL_ID");

                entity.Property(e => e.F01)
                    .HasColumnName("F_01")
                    .HasMaxLength(500);

                entity.Property(e => e.F02)
                    .HasColumnName("F_02")
                    .HasMaxLength(500);

                entity.Property(e => e.F03)
                    .HasColumnName("F_03")
                    .HasMaxLength(500);

                entity.Property(e => e.F04)
                    .HasColumnName("F_04")
                    .HasMaxLength(500);

                entity.Property(e => e.F05)
                    .HasColumnName("F_05")
                    .HasMaxLength(500);

                entity.Property(e => e.F06)
                    .HasColumnName("F_06")
                    .HasMaxLength(500);

                entity.Property(e => e.F07)
                    .HasColumnName("F_07")
                    .HasMaxLength(500);

                entity.Property(e => e.F08)
                    .HasColumnName("F_08")
                    .HasMaxLength(500);

                entity.Property(e => e.F09)
                    .HasColumnName("F_09")
                    .HasMaxLength(500);

                entity.Property(e => e.F10)
                    .HasColumnName("F_10")
                    .HasMaxLength(500);

                entity.Property(e => e.F11)
                    .HasColumnName("F_11")
                    .HasMaxLength(500);

                entity.Property(e => e.F12)
                    .HasColumnName("F_12")
                    .HasMaxLength(500);

                entity.Property(e => e.F13)
                    .HasColumnName("F_13")
                    .HasMaxLength(500);

                entity.Property(e => e.F14)
                    .HasColumnName("F_14")
                    .HasMaxLength(500);

                entity.Property(e => e.F15)
                    .HasColumnName("F_15")
                    .HasMaxLength(500);

                entity.Property(e => e.F16)
                    .HasColumnName("F_16")
                    .HasMaxLength(500);

                entity.Property(e => e.F17)
                    .HasColumnName("F_17")
                    .HasMaxLength(500);

                entity.Property(e => e.F18)
                    .HasColumnName("F_18")
                    .HasMaxLength(500);

                entity.Property(e => e.F19)
                    .HasColumnName("F_19")
                    .HasMaxLength(500);

                entity.Property(e => e.F20)
                    .HasColumnName("F_20")
                    .HasMaxLength(500);

                entity.Property(e => e.F21)
                    .HasColumnName("F_21")
                    .HasMaxLength(500);

                entity.Property(e => e.F22)
                    .HasColumnName("F_22")
                    .HasMaxLength(500);

                entity.Property(e => e.F23)
                    .HasColumnName("F_23")
                    .HasMaxLength(500);

                entity.Property(e => e.F24)
                    .HasColumnName("F_24")
                    .HasMaxLength(500);

                entity.Property(e => e.F25)
                    .HasColumnName("F_25")
                    .HasMaxLength(500);

                entity.Property(e => e.F26)
                    .HasColumnName("F_26")
                    .HasMaxLength(500);

                entity.Property(e => e.F27)
                    .HasColumnName("F_27")
                    .HasMaxLength(500);

                entity.Property(e => e.F28)
                    .HasColumnName("F_28")
                    .HasMaxLength(500);

                entity.Property(e => e.F29)
                    .HasColumnName("F_29")
                    .HasMaxLength(500);

                entity.Property(e => e.F30)
                    .HasColumnName("F_30")
                    .HasMaxLength(500);

                entity.Property(e => e.F31)
                    .HasColumnName("F_31")
                    .HasMaxLength(500);

                entity.Property(e => e.F32)
                    .HasColumnName("F_32")
                    .HasMaxLength(500);

                entity.Property(e => e.F33)
                    .HasColumnName("F_33")
                    .HasMaxLength(500);

                entity.Property(e => e.F34)
                    .HasColumnName("F_34")
                    .HasMaxLength(500);

                entity.Property(e => e.F35)
                    .HasColumnName("F_35")
                    .HasMaxLength(500);

                entity.Property(e => e.F36)
                    .HasColumnName("F_36")
                    .HasMaxLength(500);

                entity.Property(e => e.F37)
                    .HasColumnName("F_37")
                    .HasMaxLength(500);

                entity.Property(e => e.F38)
                    .HasColumnName("F_38")
                    .HasMaxLength(500);

                entity.Property(e => e.F39)
                    .HasColumnName("F_39")
                    .HasMaxLength(500);

                entity.Property(e => e.F40)
                    .HasColumnName("F_40")
                    .HasMaxLength(500);

                entity.Property(e => e.F41)
                    .HasColumnName("F_41")
                    .HasMaxLength(500);

                entity.Property(e => e.F42)
                    .HasColumnName("F_42")
                    .HasMaxLength(500);

                entity.Property(e => e.F43)
                    .HasColumnName("F_43")
                    .HasMaxLength(500);

                entity.Property(e => e.F44)
                    .HasColumnName("F_44")
                    .HasMaxLength(500);

                entity.Property(e => e.F45)
                    .HasColumnName("F_45")
                    .HasMaxLength(500);

                entity.Property(e => e.F46)
                    .HasColumnName("F_46")
                    .HasMaxLength(500);

                entity.Property(e => e.F47)
                    .HasColumnName("F_47")
                    .HasMaxLength(500);

                entity.Property(e => e.F48)
                    .HasColumnName("F_48")
                    .HasMaxLength(500);

                entity.Property(e => e.F49)
                    .HasColumnName("F_49")
                    .HasMaxLength(500);

                entity.Property(e => e.F50)
                    .HasColumnName("F_50")
                    .HasMaxLength(500);

                entity.Property(e => e.F51)
                    .HasColumnName("F_51")
                    .HasMaxLength(500);

                entity.Property(e => e.F52)
                    .HasColumnName("F_52")
                    .HasMaxLength(500);

                entity.Property(e => e.F53)
                    .HasColumnName("F_53")
                    .HasMaxLength(500);

                entity.Property(e => e.F54)
                    .HasColumnName("F_54")
                    .HasMaxLength(500);

                entity.Property(e => e.F55)
                    .HasColumnName("F_55")
                    .HasMaxLength(500);

                entity.Property(e => e.F56)
                    .HasColumnName("F_56")
                    .HasMaxLength(500);

                entity.Property(e => e.F57)
                    .HasColumnName("F_57")
                    .HasMaxLength(500);

                entity.Property(e => e.F58)
                    .HasColumnName("F_58")
                    .HasMaxLength(500);

                entity.Property(e => e.F59)
                    .HasColumnName("F_59")
                    .HasMaxLength(500);

                entity.Property(e => e.F60)
                    .HasColumnName("F_60")
                    .HasMaxLength(500);

                entity.Property(e => e.F61)
                    .HasColumnName("F_61")
                    .HasMaxLength(500);

                entity.Property(e => e.F62)
                    .HasColumnName("F_62")
                    .HasMaxLength(500);

                entity.Property(e => e.F63).HasColumnName("F_63");

                entity.Property(e => e.IsoMessageId).HasColumnName("ISO_MESSAGE_ID");

                entity.Property(e => e.F64)
                    .HasColumnName("F_64")
                    .HasMaxLength(500);

                entity.Property(e => e.HostId)
                    .HasColumnName("HOST_ID")
                    .HasMaxLength(50);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InternalErrorMessage)
                    .HasColumnName("INTERNAL_ERROR_MESSAGE")
                    .HasMaxLength(500);

                entity.Property(e => e.InternalResponseCode)
                    .HasColumnName("INTERNAL_RESPONSE_CODE")
                    .HasMaxLength(50);

                entity.Property(e => e.Mti)
                    .HasColumnName("MTI")
                    .HasMaxLength(50);

                entity.Property(e => e.RawIsoMessage).HasColumnName("RAW_ISO_MESSAGE");

                entity.Property(e => e.ResponseCode)
                    .HasColumnName("RESPONSE_CODE")
                    .HasMaxLength(50);

                entity.Property(e => e.SubHeader)
                    .HasColumnName("SUB_HEADER")
                    .HasMaxLength(50);

                entity.Property(e => e.Tpdu)
                    .HasColumnName("TPDU")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Issuer>(entity =>
            {
                entity.ToTable("ISSUER", "CARDIX");

                entity.Property(e => e.IssuerId).HasColumnName("ISSUER_ID");

                entity.Property(e => e.DisplayName)
                    .HasColumnName("DISPLAY_NAME")
                    .HasMaxLength(16);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.IssuerCode)
                    .IsRequired()
                    .HasColumnName("ISSUER_CODE")
                    .HasMaxLength(4);

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.ShortName)
                    .HasColumnName("SHORT_NAME")
                    .HasMaxLength(16);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.IssuerInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ISSUER_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.IssuerLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_ISSUER_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Issuer)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ISSUER_STATUS");
            });

            modelBuilder.Entity<Merchant>(entity =>
            {
                entity.ToTable("MERCHANT", "CARDIX");

                entity.HasIndex(e => e.CountryCodeId)
                    .HasName("IX_COUNTRY_CODE_ID");

                entity.Property(e => e.MerchantId).HasColumnName("MERCHANT_ID");

                entity.Property(e => e.AccountNumber)
                    .HasColumnName("ACCOUNT_NUMBER")
                    .HasMaxLength(50);

                entity.Property(e => e.ChainId).HasColumnName("CHAIN_ID");

                entity.Property(e => e.CountryCodeId).HasColumnName("COUNTRY_CODE_ID");

                entity.Property(e => e.Dba)
                    .HasColumnName("DBA")
                    .HasMaxLength(40);

                entity.Property(e => e.DistributionPassword)
                    .HasColumnName("DISTRIBUTION_PASSWORD")
                    .HasMaxLength(255);

                entity.Property(e => e.Enddate)
                    .HasColumnName("ENDDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Mcc)
                    .IsRequired()
                    .HasColumnName("MCC")
                    .HasMaxLength(4)
                    .IsUnicode(false);

                entity.Property(e => e.Mcg).HasColumnName("MCG");

                entity.Property(e => e.MerchantCode)
                    .IsRequired()
                    .HasColumnName("MERCHANT_CODE")
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.Message)
                    .HasColumnName("MESSAGE")
                    .HasMaxLength(1000);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(40);

                entity.Property(e => e.OtherMessage)
                    .HasColumnName("OTHER_MESSAGE")
                    .HasMaxLength(1000);

                entity.Property(e => e.PaymentDelayTypeId).HasColumnName("PAYMENT_DELAY_TYPE_ID");

                entity.Property(e => e.PaymentTypeValue).HasColumnName("PAYMENT_TYPE_VALUE");

                entity.Property(e => e.Slogan)
                    .HasColumnName("SLOGAN")
                    .HasMaxLength(400);

                entity.Property(e => e.Startdate)
                    .HasColumnName("STARTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Chain)
                    .WithMany(p => p.Merchant)
                    .HasForeignKey(d => d.ChainId)
                    .HasConstraintName("FK_MERCHANT_CHAIN");

                entity.HasOne(d => d.CountryCode)
                    .WithMany(p => p.Merchant)
                    .HasForeignKey(d => d.CountryCodeId)
                    .HasConstraintName("FK_CARDIX.MERCHANT_CARDIX.COUNTRY_CODES_COUNTRY_CODE_ID");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.MerchantInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MERCHANT_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.MerchantLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_MERCHANT_LASTUPDATEUSER");

                entity.HasOne(d => d.McgNavigation)
                    .WithMany(p => p.Merchant)
                    .HasForeignKey(d => d.Mcg)
                    .HasConstraintName("FK_MERCHANT_MERCHANT_CATEGORY_GROUP");

                entity.HasOne(d => d.PaymentDelayType)
                    .WithMany(p => p.MerchantPaymentDelayType)
                    .HasForeignKey(d => d.PaymentDelayTypeId)
                    .HasConstraintName("FK_MERCHANT_PAYMENT_DELAY_TYPE");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.MerchantStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<MerchantCategoryCode>(entity =>
            {
                entity.ToTable("MERCHANT_CATEGORY_CODE", "CARDIX");

                entity.Property(e => e.MerchantCategoryCodeId).HasColumnName("MERCHANT_CATEGORY_CODE_ID");

                entity.Property(e => e.Categorycode)
                    .IsRequired()
                    .HasColumnName("CATEGORYCODE")
                    .HasMaxLength(4);

                entity.Property(e => e.MerchantCategoryGroupId).HasColumnName("MERCHANT_CATEGORY_GROUP_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(255);

                entity.Property(e => e.RiskLevel).HasColumnName("RISK_LEVEL");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.MerchantCategoryGroup)
                    .WithMany(p => p.MerchantCategoryCode)
                    .HasForeignKey(d => d.MerchantCategoryGroupId)
                    .HasConstraintName("FK_MERCHANT_CATEGORY_CODE_MERCHANT_CATEGORY_GROUP");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.MerchantCategoryCode)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MERCHANT_CATEGORY_CODE_STATUS");
            });

            modelBuilder.Entity<MerchantCategoryGroup>(entity =>
            {
                entity.HasKey(e => e.MccGroupId);

                entity.ToTable("MERCHANT_CATEGORY_GROUP", "CARDIX");

                entity.Property(e => e.MccGroupId).HasColumnName("MCC_GROUP_ID");

                entity.Property(e => e.Displayorder).HasColumnName("DISPLAYORDER");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.ShortName)
                    .HasColumnName("SHORT_NAME")
                    .HasMaxLength(10);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.MerchantCategoryGroup)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MERCHANT_CATEGORY_GROUP_STATUS");
            });

            modelBuilder.Entity<MerchantProduct>(entity =>
            {
                entity.HasKey(e => new { e.MerchantId, e.CategoryId, e.ProductId })
                    .HasName("PK_CARDIX.MERCHANT_PRODUCT");

                entity.ToTable("MERCHANT_PRODUCT", "CARDIX");

                entity.HasIndex(e => e.CategoryId)
                    .HasName("IX_CATEGORY_ID");

                entity.HasIndex(e => e.InsertuserId)
                    .HasName("IX_INSERTUSER_ID");

                entity.HasIndex(e => e.LastupdateuserId)
                    .HasName("IX_LASTUPDATEUSER_ID");

                entity.HasIndex(e => e.MerchantId)
                    .HasName("IX_MERCHANT_ID");

                entity.HasIndex(e => e.ProductId)
                    .HasName("IX_PRODUCT_ID");

                entity.Property(e => e.MerchantId).HasColumnName("MERCHANT_ID");

                entity.Property(e => e.CategoryId).HasColumnName("CATEGORY_ID");

                entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Price)
                    .HasColumnName("PRICE")
                    .HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.MerchantProduct)
                    .HasForeignKey(d => d.CategoryId)
                    .HasConstraintName("FK_CARDIX.MERCHANT_PRODUCT_CARDIX.CATEGORY_CATEGORY_ID");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.MerchantProductInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.MERCHANT_PRODUCT_CARDIX.USER_INSERTUSER_ID");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.MerchantProductLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_CARDIX.MERCHANT_PRODUCT_CARDIX.USER_LASTUPDATEUSER_ID");

                entity.HasOne(d => d.Merchant)
                    .WithMany(p => p.MerchantProduct)
                    .HasForeignKey(d => d.MerchantId)
                    .HasConstraintName("FK_CARDIX.MERCHANT_PRODUCT_CARDIX.MERCHANT_MERCHANT_ID");

                entity.HasOne(d => d.Product)
                    .WithMany(p => p.MerchantProduct)
                    .HasForeignKey(d => d.ProductId)
                    .HasConstraintName("FK_CARDIX.MERCHANT_PRODUCT_CARDIX.PRODUCT_PRODUCT_ID");
            });

            modelBuilder.Entity<MigrationHistory>(entity =>
            {
                entity.HasKey(e => new { e.MigrationId, e.ContextKey })
                    .HasName("PK_dbo.__MigrationHistory");

                entity.ToTable("__MigrationHistory");

                entity.Property(e => e.MigrationId).HasMaxLength(150);

                entity.Property(e => e.ContextKey).HasMaxLength(300);

                entity.Property(e => e.Model).IsRequired();

                entity.Property(e => e.ProductVersion)
                    .IsRequired()
                    .HasMaxLength(32);
            });

            modelBuilder.Entity<NetworkMessages>(entity =>
            {
                entity.ToTable("NETWORK_MESSAGES", "LOG");

                entity.Property(e => e.NetworkMessagesId).HasColumnName("NETWORK_MESSAGES_ID");

                entity.Property(e => e.ApkVersion)
                    .HasColumnName("APK_VERSION")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.ErrorMessage).HasColumnName("ERROR_MESSAGE");

                entity.Property(e => e.InternalErrorMessage)
                    .IsRequired()
                    .HasColumnName("INTERNAL_ERROR_MESSAGE")
                    .HasMaxLength(250);

                entity.Property(e => e.InternalResponseCode)
                    .IsRequired()
                    .HasColumnName("INTERNAL_RESPONSE_CODE")
                    .HasMaxLength(4)
                    .IsUnicode(false);

                entity.Property(e => e.IsoMessage)
                    .IsRequired()
                    .HasColumnName("ISO_MESSAGE")
                    .IsUnicode(false);

                entity.Property(e => e.LastParameterDownload)
                    .HasColumnName("LAST_PARAMETER_DOWNLOAD")
                    .HasColumnType("datetime");

                entity.Property(e => e.Mti)
                    .IsRequired()
                    .HasColumnName("MTI")
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.ProcessingCode)
                    .IsRequired()
                    .HasColumnName("PROCESSING_CODE")
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.ResponseCode)
                    .IsRequired()
                    .HasColumnName("RESPONSE_CODE")
                    .HasMaxLength(2)
                    .IsUnicode(false);

                entity.Property(e => e.RetRefno)
                    .HasColumnName("RET_REFNO")
                    .HasMaxLength(12)
                    .IsUnicode(false);

                entity.Property(e => e.Stan)
                    .IsRequired()
                    .HasColumnName("STAN")
                    .HasMaxLength(6)
                    .IsUnicode(false);

                entity.Property(e => e.TerminalCode)
                    .HasColumnName("TERMINAL_CODE")
                    .HasMaxLength(15);

                entity.Property(e => e.TerminalSerialNo)
                    .HasColumnName("TERMINAL_SERIAL_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.TxHostDate)
                    .HasColumnName("TX_HOST_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.TxUtcDate)
                    .HasColumnName("TX_UTC_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Txdate)
                    .HasColumnName("TXDATE")
                    .HasColumnType("datetime");
            });

            modelBuilder.Entity<NlogHistory>(entity =>
            {
                entity.ToTable("NLOG_HISTORY", "LOG");

                entity.Property(e => e.NlogHistoryId).HasColumnName("NLOG_HISTORY_ID");

                entity.Property(e => e.CallSite)
                    .HasColumnName("CALL_SITE")
                    .HasMaxLength(500);

                entity.Property(e => e.Date).HasColumnName("DATE");

                entity.Property(e => e.Exception)
                    .IsRequired()
                    .HasColumnName("EXCEPTION")
                    .IsUnicode(false);

                entity.Property(e => e.Level)
                    .HasColumnName("LEVEL")
                    .HasMaxLength(5);

                entity.Property(e => e.Logger)
                    .HasColumnName("LOGGER")
                    .HasMaxLength(100);

                entity.Property(e => e.MachineName)
                    .IsRequired()
                    .HasColumnName("MACHINE_NAME")
                    .HasMaxLength(100);

                entity.Property(e => e.Message)
                    .HasColumnName("MESSAGE")
                    .IsUnicode(false);

                entity.Property(e => e.StackTrace)
                    .HasColumnName("STACK_TRACE")
                    .IsUnicode(false);

                entity.Property(e => e.Thread)
                    .HasColumnName("THREAD")
                    .HasMaxLength(500);

                entity.Property(e => e.UserName)
                    .HasColumnName("USER_NAME")
                    .HasMaxLength(500);
            });

            modelBuilder.Entity<OTPToken>(entity =>
            {
                entity.ToTable("OTP_TOKEN", "CARDIX");

                entity.Property(e => e.OtpTokenId).HasColumnName("OTP_TOKEN_ID");

                entity.Property(e => e.Code).HasColumnName("CODE");

                entity.Property(e => e.Expiry)
                    .HasColumnName("EXPIRY")
                    .HasColumnType("datetime");

                //entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                //entity.Property(e => e.Lastupdatedate)
                //    .HasColumnName("LASTUPDATEDATE")
                //    .HasColumnType("datetime");

                //entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Status).HasColumnName("STATUS");

            });


            modelBuilder.Entity<Page>(entity =>
            {
                entity.ToTable("PAGE", "CARDIX");

                entity.Property(e => e.PageId).HasColumnName("PAGE_ID");

                entity.Property(e => e.ActionId)
                    .HasColumnName("ACTION_ID")
                    .HasMaxLength(100);

                entity.Property(e => e.ActionName)
                    .HasColumnName("ACTION_NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.AreaName)
                    .HasColumnName("AREA_NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.ControllerName)
                    .HasColumnName("CONTROLLER_NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.IconLeft)
                    .HasColumnName("ICON_LEFT")
                    .HasMaxLength(300);

                entity.Property(e => e.IconRight)
                    .HasColumnName("ICON_RIGHT")
                    .HasMaxLength(300);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Lasupdatedate)
                    .HasColumnName("LASUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(100);

                entity.Property(e => e.OrderNo).HasColumnName("ORDER_NO");

                entity.Property(e => e.ParentId).HasColumnName("PARENT_ID");

                entity.Property(e => e.ParentOrderBy).HasColumnName("PARENT_ORDER_BY");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.PageInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PAGE_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.PageLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_PAGE_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Page)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PAGE_STATUS");
            });

            modelBuilder.Entity<PagePermission>(entity =>
            {
                entity.ToTable("PAGE_PERMISSION", "CARDIX");

                entity.Property(e => e.PagePermissionId).HasColumnName("PAGE_PERMISSION_ID");

                entity.Property(e => e.PageId).HasColumnName("PAGE_ID");

                entity.Property(e => e.PermissionId).HasColumnName("PERMISSION_ID");

                entity.HasOne(d => d.Page)
                    .WithMany(p => p.PagePermission)
                    .HasForeignKey(d => d.PageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PAGE_PERMISSION_PAGE");

                entity.HasOne(d => d.Permission)
                    .WithMany(p => p.PagePermission)
                    .HasForeignKey(d => d.PermissionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PAGE_PERMISSION_PERMISSION");
            });

            modelBuilder.Entity<ParamTableRelations>(entity =>
            {
                entity.HasKey(e => e.RelationId)
                    .HasName("PK_PRM_RELATIONS");

                entity.ToTable("PARAM_TABLE_RELATIONS", "RESPONSE");

                entity.Property(e => e.RelationId).HasColumnName("RELATION_ID");

                entity.Property(e => e.ProcessingCode)
                    .IsRequired()
                    .HasColumnName("PROCESSING_CODE")
                    .HasMaxLength(10);

                entity.Property(e => e.TableId).HasColumnName("TABLE_ID");
            });

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.ToTable("PERMISSION", "CARDIX");

                entity.Property(e => e.PermissionId).HasColumnName("PERMISSION_ID");

                entity.Property(e => e.Displayorder).HasColumnName("DISPLAYORDER");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(100);

                entity.Property(e => e.ObjecttypeId).HasColumnName("OBJECTTYPE_ID");

                entity.Property(e => e.PermissionTypeId).HasColumnName("PERMISSION_TYPE_ID");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.PermissionInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_NEW_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.PermissionLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_PERMISSION_NEW_LASTUPDATEUSER");

                entity.HasOne(d => d.Objecttype)
                    .WithMany(p => p.PermissionObjecttype)
                    .HasForeignKey(d => d.ObjecttypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_NEW_OBJECTTYPE");

                entity.HasOne(d => d.PermissionType)
                    .WithMany(p => p.PermissionPermissionType)
                    .HasForeignKey(d => d.PermissionTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_PERMISSION_TYPE");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.PermissionStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_NEW_STATUS");
            });

            modelBuilder.Entity<PermissionData>(entity =>
            {
                entity.ToTable("PERMISSION_DATA", "CARDIX");

                entity.Property(e => e.PermissionDataId).HasColumnName("PERMISSION_DATA_ID");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.ObjectId).HasColumnName("OBJECT_ID");

                entity.Property(e => e.ObjecttypeId).HasColumnName("OBJECTTYPE_ID");

                entity.Property(e => e.PermissionId).HasColumnName("PERMISSION_ID");

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasColumnName("VALUE")
                    .HasMaxLength(1);

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.PermissionData)
                    .HasForeignKey(d => d.InsertuserId)
                    .HasConstraintName("FK_PERMISSION_DATA_INSERTUSER");

                entity.HasOne(d => d.Objecttype)
                    .WithMany(p => p.PermissionData)
                    .HasForeignKey(d => d.ObjecttypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_DATA_OBJECTTYPE");

                entity.HasOne(d => d.Permission)
                    .WithMany(p => p.PermissionData)
                    .HasForeignKey(d => d.PermissionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_DATA_PERMISSION");
            });

            modelBuilder.Entity<PermissionProperty>(entity =>
            {
                entity.ToTable("PERMISSION_PROPERTY", "CARDIX");

                entity.Property(e => e.PermissionPropertyId).HasColumnName("PERMISSION_PROPERTY_ID");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(100);

                entity.Property(e => e.PermissionId).HasColumnName("PERMISSION_ID");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasColumnName("VALUE")
                    .HasMaxLength(5);

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.PermissionPropertyInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_PROPERTY_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.PermissionPropertyLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_PERMISSION_PROPERTY_LASTUPDATEUSER");

                entity.HasOne(d => d.Permission)
                    .WithMany(p => p.PermissionProperty)
                    .HasForeignKey(d => d.PermissionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_PROPERTY_PERMISSION");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.PermissionProperty)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PERMISSION_PROPERTY_STATUS");
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("PRODUCT", "CARDIX");

                entity.Property(e => e.ProductId).HasColumnName("PRODUCT_ID");

                entity.Property(e => e.Calorie)
                    .HasColumnName("CALORIE")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CategoryId).HasColumnName("CATEGORY_ID");

                entity.Property(e => e.Displayorder).HasColumnName("DISPLAYORDER");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50);

                entity.Property(e => e.Picture)
                    .HasColumnName("PICTURE")
                    .HasMaxLength(250);

                entity.Property(e => e.Price)
                    .HasColumnName("PRICE")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ProductCode)
                    .IsRequired()
                    .HasColumnName("PRODUCT_CODE")
                    .HasMaxLength(50);

                entity.Property(e => e.ShortName)
                    .IsRequired()
                    .HasColumnName("SHORT_NAME")
                    .HasMaxLength(25);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.TaxRate)
                    .HasColumnName("TAX_RATE")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.Upc)
                    .IsRequired()
                    .HasColumnName("UPC")
                    .HasMaxLength(12);

                entity.HasOne(d => d.Category)
                    .WithMany(p => p.Product)
                    .HasForeignKey(d => d.CategoryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PRODUCT_CATEGORY");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.ProductInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PRODUCT_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.ProductLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_PRODUCT_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Product)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PRODUCT_STATUS");
            });

            modelBuilder.Entity<ResponseCodes>(entity =>
            {
                entity.HasKey(e => e.ResponseCodeId)
                    .HasName("PK_RESPONSE_CODE");

                entity.ToTable("RESPONSE_CODES", "CARDIX");

                entity.Property(e => e.ResponseCodeId).HasColumnName("RESPONSE_CODE_ID");

                entity.Property(e => e.InternalErrorMessage)
                    .IsRequired()
                    .HasColumnName("INTERNAL_ERROR_MESSAGE")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.InternalResponseCode)
                    .IsRequired()
                    .HasColumnName("INTERNAL_RESPONSE_CODE")
                    .HasMaxLength(4)
                    .IsUnicode(false);

                entity.Property(e => e.ResponseCode)
                    .IsRequired()
                    .HasColumnName("RESPONSE_CODE")
                    .HasMaxLength(2)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ResponseData>(entity =>
            {
                entity.ToTable("RESPONSE_DATA", "RESPONSE");

                entity.Property(e => e.ResponseDataId).HasColumnName("RESPONSE_DATA_ID");

                entity.Property(e => e.Data)
                    .IsRequired()
                    .HasColumnName("DATA");

                entity.Property(e => e.DataLenght).HasColumnName("DATA_LENGHT");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Part).HasColumnName("PART");
                entity.Property(e => e.IS_NEW_CERTIFICATE).HasColumnName("IS_NEW_CERTIFICATE");

                entity.Property(e => e.TableTypeId).HasColumnName("TABLE_TYPE_ID");

                entity.Property(e => e.TerminalId).HasColumnName("TERMINAL_ID");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.ResponseDataInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RESPONSE_DATA_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.ResponseDataLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_RESPONSE_DATA_LASTUPDATEUSER");

                entity.HasOne(d => d.TableType)
                    .WithMany(p => p.ResponseData)
                    .HasForeignKey(d => d.TableTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RESPONSE_DATA_CONSTANT");

                entity.HasOne(d => d.Terminal)
                    .WithMany(p => p.ResponseData)
                    .HasForeignKey(d => d.TerminalId)
                    .HasConstraintName("FK_RESPONSE_DATA_TERMINAL");
            });

            modelBuilder.Entity<TransactionHost>(entity =>
            {
                entity.ToTable("TRANSACTION_HOST", "CARDIX");
                entity.Property(e => e.PARAM_IP).HasColumnName("PARAM_IP");
                entity.Property(e => e.PARAM_PORT).HasColumnName("PARAM_PORT");
                entity.Property(e => e.FIRST_TRANSACTION_IP).HasColumnName("FIRST_TRANSACTION_IP");
                entity.Property(e => e.FIRST_TRANSACTION_PORT).HasColumnName("FIRST_TRANSACTION_PORT");
                entity.Property(e => e.SECOND_TRANSACTION_IP).HasColumnName("SECOND_TRANSACTION_IP");
                entity.Property(e => e.SECOND_TRANSACTION_PORT).HasColumnName("SECOND_TRANSACTION_PORT");
                entity.Property(e => e.INSERTDATE).HasColumnName("INSERTDATE");
                entity.Property(e => e.INSERTUSER_ID).HasColumnName("INSERTUSER_ID");
                entity.Property(e => e.LASTUPDATEDATE).HasColumnName("LASTUPDATEDATE");
                entity.Property(e => e.LASTUPDATEUSER_ID).HasColumnName("LASTUPDATEUSER_ID");

                entity.HasOne(d => d.Insertuser)
                .WithMany(p => p.TransactionHost)
                .HasForeignKey(d => d.INSERTUSER_ID)
                .HasConstraintName("FK_TRANSACTION_HOST_USER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.LastUpdatedTransactionHosts)
                    .HasForeignKey(d => d.LASTUPDATEUSER_ID)
                    .HasConstraintName("FK_TRANSACTION_HOST_USER1");
            });
                modelBuilder.Entity<Sms>(entity =>
            {
                entity.ToTable("SMS", "NOTIFICATION");

                entity.HasIndex(e => e.SmssenderId)
                    .HasName("IX_SMSSENDER_ID");

                entity.HasIndex(e => e.TerminalId)
                    .HasName("IX_TERMINAL_ID");

                entity.Property(e => e.SmsId).HasColumnName("SMS_ID");

                entity.Property(e => e.Authcode)
                    .HasColumnName("AUTHCODE")
                    .HasMaxLength(10);

                entity.Property(e => e.BatchNo)
                    .HasColumnName("BATCH_NO")
                    .HasMaxLength(10);

                entity.Property(e => e.DeviceType).HasColumnName("DEVICE_TYPE");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Priority).HasColumnName("PRIORITY");

                entity.Property(e => e.ReceiverGsm)
                    .HasColumnName("RECEIVER_GSM")
                    .HasMaxLength(20);

                entity.Property(e => e.Result)
                    .HasColumnName("RESULT")
                    .HasMaxLength(2000);

                entity.Property(e => e.Senddate)
                    .HasColumnName("SENDDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Sendservice)
                    .HasColumnName("SENDSERVICE")
                    .HasMaxLength(200);

                entity.Property(e => e.SmssenderId).HasColumnName("SMSSENDER_ID");

                entity.Property(e => e.Stan)
                    .HasColumnName("STAN")
                    .HasMaxLength(10);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.TerminalId).HasColumnName("TERMINAL_ID");

                entity.Property(e => e.Text).HasColumnName("TEXT");

                entity.Property(e => e.TraceNo)
                    .HasColumnName("TRACE_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.TxAmount)
                    .HasColumnName("TX_AMOUNT")
                    .HasMaxLength(10);

                entity.Property(e => e.TxDate)
                    .HasColumnName("TX_DATE")
                    .HasMaxLength(25);

                entity.HasOne(d => d.Smssender)
                    .WithMany(p => p.Sms)
                    .HasForeignKey(d => d.SmssenderId)
                    .HasConstraintName("FK_NOTIFICATION.SMS_NOTIFICATION.SMSSENDER_SMSSENDER_ID");

                entity.HasOne(d => d.Terminal)
                    .WithMany(p => p.Sms)
                    .HasForeignKey(d => d.TerminalId)
                    .HasConstraintName("FK_NOTIFICATION.SMS_CARDIX.TERMINAL_TERMINAL_ID");
            });

            modelBuilder.Entity<Smssender>(entity =>
            {
                entity.ToTable("SMSSENDER", "NOTIFICATION");

                entity.HasIndex(e => e.InsertuserId)
                    .HasName("IX_INSERTUSER_ID");

                entity.HasIndex(e => e.LastupdateuserId)
                    .HasName("IX_LASTUPDATEUSER_ID");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.Property(e => e.SmssenderId).HasColumnName("SMSSENDER_ID");

                entity.Property(e => e.Data)
                    .IsRequired()
                    .HasColumnName("DATA");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(255);

                entity.Property(e => e.Protocoltype).HasColumnName("PROTOCOLTYPE");

                entity.Property(e => e.SmsTitle)
                    .IsRequired()
                    .HasColumnName("SMS_TITLE")
                    .HasMaxLength(50)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.Successcontroloperator).HasColumnName("SUCCESSCONTROLOPERATOR");

                entity.Property(e => e.Successmessage)
                    .HasColumnName("SUCCESSMESSAGE")
                    .HasMaxLength(30);

                entity.Property(e => e.Url)
                    .IsRequired()
                    .HasColumnName("URL")
                    .HasMaxLength(1000);

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.SmssenderInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .HasConstraintName("FK_NOTIFICATION.SMSSENDER_CARDIX.USER_INSERTUSER_ID");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.SmssenderLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_NOTIFICATION.SMSSENDER_CARDIX.USER_LASTUPDATEUSER_ID");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.Smssender)
                    .HasForeignKey(d => d.Status)
                    .HasConstraintName("FK_NOTIFICATION.SMSSENDER_CARDIX.CONSTANT_STATUS");
            });

            modelBuilder.Entity<Smssenderparameter>(entity =>
            {
                entity.ToTable("SMSSENDERPARAMETER", "NOTIFICATION");

                entity.HasIndex(e => e.SmssenderId)
                    .HasName("IX_SMSSENDER_ID");

                entity.Property(e => e.SmssenderparameterId).HasColumnName("SMSSENDERPARAMETER_ID");

                entity.Property(e => e.Key)
                    .IsRequired()
                    .HasColumnName("KEY")
                    .HasMaxLength(500);

                entity.Property(e => e.SmssenderId).HasColumnName("SMSSENDER_ID");

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasColumnName("VALUE")
                    .HasMaxLength(500);

                entity.HasOne(d => d.Smssender)
                    .WithMany(p => p.Smssenderparameter)
                    .HasForeignKey(d => d.SmssenderId)
                    .HasConstraintName("FK_NOTIFICATION.SMSSENDERPARAMETER_NOTIFICATION.SMSSENDER_SMSSENDER_ID");
            });

            modelBuilder.Entity<TableVersions>(entity =>
            {
                entity.HasKey(e => e.VersionId)
                    .HasName("PK_CARDIX.TABLE_VERSIONS");

                entity.ToTable("TABLE_VERSIONS", "CARDIX");

                entity.Property(e => e.VersionId).HasColumnName("VERSION_ID");

                entity.Property(e => e.TableId).HasColumnName("TABLE_ID");

                entity.Property(e => e.TableVersion)
                    .IsRequired()
                    .HasColumnName("TABLE_VERSION")
                    .HasMaxLength(8);
            });

            modelBuilder.Entity<Terminal>(entity =>
            {
                entity.ToTable("TERMINAL", "CARDIX");

                entity.Property(e => e.TerminalId).HasColumnName("TERMINAL_ID");

                entity.Property(e => e.AccountNumber)
                    .HasColumnName("ACCOUNT_NUMBER")
                    .HasMaxLength(50);

                entity.Property(e => e.AdminPassword)
                    .HasColumnName("ADMIN_PASSWORD")
                    .HasMaxLength(255);

                entity.Property(e => e.ApkVersion)
                    .HasColumnName("APK_VERSION")
                    .HasMaxLength(10);

                entity.Property(e => e.AutoEodMaxHandshalePeriod).HasColumnName("AUTO_EOD_MAX_HANDSHALE_PERIOD");

                entity.Property(e => e.AutoEodMaxHandshaleTryCount).HasColumnName("AUTO_EOD_MAX_HANDSHALE_TRY_COUNT");

                entity.Property(e => e.AutomaticEod).HasColumnName("AUTOMATIC_EOD");

                entity.Property(e => e.AutomaticEodTime).HasColumnName("AUTOMATIC_EOD_TIME");

                entity.Property(e => e.Avs).HasColumnName("AVS");

                entity.Property(e => e.Bat)
                    .HasColumnName("BAT")
                    .HasMaxLength(6);

                entity.Property(e => e.Bonus).HasColumnName("BONUS");

                entity.Property(e => e.Cancel).HasColumnName("CANCEL");

                entity.Property(e => e.Cashback).HasColumnName("CASHBACK");

                entity.Property(e => e.Cless).HasColumnName("CLESS");

                entity.Property(e => e.CommunicationId).HasColumnName("COMMUNICATION_ID");

                entity.Property(e => e.ContactStatisticsStatus).HasColumnName("CONTACT_STATISTICS_STATUS");

                entity.Property(e => e.Credit).HasColumnName("CREDIT");

                entity.Property(e => e.DateOfDeactivation)
                    .HasColumnName("DATE_OF_DEACTIVATION")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateOfInitialization)
                    .HasColumnName("DATE_OF_INITIALIZATION")
                    .HasColumnType("datetime");

                entity.Property(e => e.Debit).HasColumnName("DEBIT");

                entity.Property(e => e.DeliveryTrialPeriod).HasColumnName("DELIVERY_TRIAL_PERIOD");

                entity.Property(e => e.Deposit)
                    .HasColumnName("DEPOSIT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.EcrNo)
                    .HasColumnName("ECR_NO")
                    .HasMaxLength(20);

                entity.Property(e => e.Enddate)
                    .HasColumnName("ENDDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Gift).HasColumnName("GIFT");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Install).HasColumnName("INSTALL");

                entity.Property(e => e.InstallationDate)
                    .HasColumnName("INSTALLATION_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Ksn)
                    .HasColumnName("KSN")
                    .HasMaxLength(50);

                entity.Property(e => e.LastEodDate)
                    .HasColumnName("LAST_EOD_DATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastParameterDownload)
                    .HasColumnName("LAST_PARAMETER_DOWNLOAD")
                    .HasColumnType("datetime");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Logo)
                    .HasColumnName("LOGO")
                    .HasMaxLength(40);

                entity.Property(e => e.MaxAmount)
                    .HasColumnName("MAX_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.MaxTransactionCountInBatch).HasColumnName("MAX_TRANSACTION_COUNT_IN_BATCH");

                entity.Property(e => e.MaximumContactStatisticsInformationAccumulation).HasColumnName("MAXIMUM_CONTACT_STATISTICS_INFORMATION_ACCUMULATION");

                entity.Property(e => e.MaximumNumberOfTriesSent).HasColumnName("MAXIMUM_NUMBER_OF_TRIES_SENT");

                entity.Property(e => e.Mcc)
                    .IsRequired()
                    .HasColumnName("MCC")
                    .HasMaxLength(4)
                    .IsUnicode(false);

                entity.Property(e => e.Mcg).HasColumnName("MCG");

                entity.Property(e => e.MerchantId).HasColumnName("MERCHANT_ID");

                entity.Property(e => e.Message)
                    .HasColumnName("MESSAGE")
                    .HasMaxLength(1000);

                entity.Property(e => e.MinAmount)
                    .HasColumnName("MIN_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.ModelId).HasColumnName("MODEL_ID");

                entity.Property(e => e.MonthlyFee)
                    .HasColumnName("MONTHLY_FEE")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.MonthlyRent)
                    .HasColumnName("MONTHLY_RENT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Moto).HasColumnName("MOTO");

                entity.Property(e => e.Password1)
                    .HasColumnName("PASSWORD_1")
                    .HasMaxLength(255);

                entity.Property(e => e.Password2)
                    .HasColumnName("PASSWORD_2")
                    .HasMaxLength(255);

                entity.Property(e => e.Password3)
                    .HasColumnName("PASSWORD_3")
                    .HasMaxLength(255);

                entity.Property(e => e.PaymentDelayTypeId).HasColumnName("PAYMENT_DELAY_TYPE_ID");

                entity.Property(e => e.PaymentTypeValue).HasColumnName("PAYMENT_TYPE_VALUE");

                entity.Property(e => e.Pin).HasColumnName("PIN");

                entity.Property(e => e.PosApplicationVersion)
                    .HasColumnName("POS_APPLICATION_VERSION")
                    .HasMaxLength(15);

                entity.Property(e => e.Preauth).HasColumnName("PREAUTH");

                entity.Property(e => e.Precomp).HasColumnName("PRECOMP");

                entity.Property(e => e.Prepaid).HasColumnName("PREPAID");

                entity.Property(e => e.Return).HasColumnName("RETURN");

                entity.Property(e => e.Sale).HasColumnName("SALE");

                entity.Property(e => e.Seq)
                    .HasColumnName("SEQ")
                    .HasMaxLength(5);

                entity.Property(e => e.SerialNo)
                    .HasColumnName("SERIAL_NO")
                    .HasMaxLength(50);

                entity.Property(e => e.SlipName)
                    .HasColumnName("SLIP_NAME")
                    .HasMaxLength(40);

                entity.Property(e => e.Slogan)
                    .HasColumnName("SLOGAN")
                    .HasMaxLength(40);

                entity.Property(e => e.Stan)
                    .HasColumnName("STAN")
                    .HasMaxLength(6);

                entity.Property(e => e.Startdate)
                    .HasColumnName("STARTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.StoreNo)
                    .HasColumnName("STORE_NO")
                    .HasMaxLength(20);

                entity.Property(e => e.SubmissionPeriod).HasColumnName("SUBMISSION_PERIOD");

                entity.Property(e => e.TerminalCode)
                    .IsRequired()
                    .HasColumnName("TERMINAL_CODE")
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.Tip).HasColumnName("TIP");

                entity.Property(e => e.TipRange1)
                    .HasColumnName("TIP_RANGE_1")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.TipRange2)
                    .HasColumnName("TIP_RANGE_2")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.TipRange3)
                    .HasColumnName("TIP_RANGE_3")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.TmkIdPrefix)
                    .HasColumnName("TMK_ID_PREFIX")
                    .HasMaxLength(6);

                entity.Property(e => e.TmkIdSeq)
                    .HasColumnName("TMK_ID_SEQ")
                    .HasMaxLength(8);

                entity.Property(e => e.Topup).HasColumnName("TOPUP");

                entity.Property(e => e.TotalAmount)
                    .HasColumnName("TOTAL_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Tpk)
                    .HasColumnName("TPK")
                    .HasMaxLength(50);

                entity.Property(e => e.WaitingTimeAfterManualEod).HasColumnName("WAITING_TIME_AFTER_MANUAL_EOD");

                entity.HasOne(d => d.Communication)
                    .WithMany(p => p.Terminal)
                    .HasForeignKey(d => d.CommunicationId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_COMMUNICATION");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.TerminalInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.TerminalLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_TERMINAL_LASTUPDATEUSER");

                entity.HasOne(d => d.McgNavigation)
                    .WithMany(p => p.Terminal)
                    .HasForeignKey(d => d.Mcg)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_MERCHANT_CATEGORY_GROUP");

                entity.HasOne(d => d.Merchant)
                    .WithMany(p => p.Terminal)
                    .HasForeignKey(d => d.MerchantId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_MERCHANT");

                entity.HasOne(d => d.Model)
                    .WithMany(p => p.TerminalModel)
                    .HasForeignKey(d => d.ModelId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_TERMINAL_MODEL");

                entity.HasOne(d => d.PaymentDelayType)
                    .WithMany(p => p.TerminalPaymentDelayType)
                    .HasForeignKey(d => d.PaymentDelayTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_PAYMENT_DELAY_TYPE");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.TerminalStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

            modelBuilder.Entity<TerminalAcquirerMap>(entity =>
            {
                entity.ToTable("TERMINAL_ACQUIRER_MAP", "CARDIX");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.HasIndex(e => e.TransactionCategoryCodeId)
                    .HasName("IX_TRANSACTION_CATEGORY_CODE_ID");

                entity.Property(e => e.TerminalAcquirerMapId).HasColumnName("TERMINAL_ACQUIRER_MAP_ID");

                entity.Property(e => e.AcquirerId).HasColumnName("ACQUIRER_ID");

                entity.Property(e => e.AcquirerMerchantNo)
                    .IsRequired()
                    .HasColumnName("ACQUIRER_MERCHANT_NO")
                    .HasMaxLength(15)
                    .IsUnicode(false);

                entity.Property(e => e.AcquirerTerminalCode)
                    .IsRequired()
                    .HasColumnName("ACQUIRER_TERMINAL_CODE")
                    .HasMaxLength(8)
                    .IsUnicode(false);

                entity.Property(e => e.BrandShare).HasColumnName("BRAND_SHARE");

                entity.Property(e => e.CancelDailyMaximumAmount)
                    .HasColumnName("CANCEL_DAILY_MAXIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.CancelDailyMaximumCount).HasColumnName("CANCEL_DAILY_MAXIMUM_COUNT");

                entity.Property(e => e.CancelMaximumAmount)
                    .HasColumnName("CANCEL_MAXIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.CancelMaximumCount).HasColumnName("CANCEL_MAXIMUM_COUNT");

                entity.Property(e => e.CancelMinimumAmount)
                    .HasColumnName("CANCEL_MINIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.DefaultCurrency)
                    .IsRequired()
                    .HasColumnName("DEFAULT_CURRENCY")
                    .HasMaxLength(3)
                    .IsUnicode(false);

                entity.Property(e => e.DoktorPosKdvOrani)
                    .HasColumnName("DOKTOR_POS_KDV_ORANI")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.DoktorPosStopajOrani)
                    .HasColumnName("DOKTOR_POS_STOPAJ_ORANI")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Mcc)
                    .IsRequired()
                    .HasColumnName("MCC")
                    .HasMaxLength(4)
                    .IsUnicode(false);

                entity.Property(e => e.Mcg).HasColumnName("MCG");

                entity.Property(e => e.MerchantCity)
                    .IsRequired()
                    .HasColumnName("MERCHANT_CITY")
                    .HasMaxLength(20);

                entity.Property(e => e.MerchantPhone)
                    .IsRequired()
                    .HasColumnName("MERCHANT_PHONE")
                    .HasMaxLength(20);

                entity.Property(e => e.PostCode)
                    .HasColumnName("POST_CODE")
                    .HasMaxLength(10);

                entity.Property(e => e.MerchantSlipAddress)
                    .IsRequired()
                    .HasColumnName("MERCHANT_SLIP_ADDRESS")
                    .HasMaxLength(164);

                entity.Property(e => e.MerchantSlipName)
                    .IsRequired()
                    .HasColumnName("MERCHANT_SLIP_NAME")
                    .HasMaxLength(40);

                entity.Property(e => e.OfflineSurchargeOrani)
                    .HasColumnName("OFFLINE_SURCHARGE_ORANI")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.ReceiptCode)
                    .IsRequired()
                    .HasColumnName("RECEIPT_CODE")
                    .HasMaxLength(2);

                entity.Property(e => e.ReturnDailyMaximumAmount)
                    .HasColumnName("RETURN_DAILY_MAXIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.ReturnDailyMaximumCount).HasColumnName("RETURN_DAILY_MAXIMUM_COUNT");

                entity.Property(e => e.ReturnMaximumAmount)
                    .HasColumnName("RETURN_MAXIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.ReturnMaximumCount).HasColumnName("RETURN_MAXIMUM_COUNT");

                entity.Property(e => e.ReturnMinimumAmount)
                    .HasColumnName("RETURN_MINIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.Rfu)
                    .HasColumnName("RFU")
                    .HasMaxLength(1)
                    .IsUnicode(false);

                entity.Property(e => e.SaleDailyMaximumAmount)
                    .HasColumnName("SALE_DAILY_MAXIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 2)");

                entity.Property(e => e.SaleDailyMaximumCount).HasColumnName("SALE_DAILY_MAXIMUM_COUNT");

                entity.Property(e => e.SaleMaximumAmount)
                    .HasColumnName("SALE_MAXIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.SaleMaximumCount).HasColumnName("SALE_MAXIMUM_COUNT");

                entity.Property(e => e.SaleMinimumAmount)
                    .HasColumnName("SALE_MINIMUM_AMOUNT")
                    .HasColumnType("decimal(18, 4)");

                entity.Property(e => e.SocialSecurityNumber)
                    .IsRequired()
                    .HasColumnName("SOCIAL_SECURITY_NUMBER")
                    .HasMaxLength(11)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.Taxnumber)
                    .IsRequired()
                    .HasColumnName("TAXNUMBER")
                    .HasMaxLength(10)
                    .IsUnicode(false);

                entity.Property(e => e.Taxoffice)
                    .IsRequired()
                    .HasColumnName("TAXOFFICE")
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Tcc)
                    .IsRequired()
                    .HasColumnName("TCC")
                    .HasMaxLength(2);

                entity.Property(e => e.TerminalAutorisationPhone)
                    .IsRequired()
                    .HasColumnName("TERMINAL_AUTORISATION_PHONE")
                    .HasMaxLength(20);

                entity.Property(e => e.TerminalId).HasColumnName("TERMINAL_ID");

                entity.Property(e => e.TerminalSupportPhone)
                    .IsRequired()
                    .HasColumnName("TERMINAL_SUPPORT_PHONE")
                    .HasMaxLength(20);

                entity.Property(e => e.TransactionCategoryCodeId).HasColumnName("TRANSACTION_CATEGORY_CODE_ID");

                entity.HasOne(d => d.Acquirer)
                    .WithMany(p => p.TerminalAcquirerMap)
                    .HasForeignKey(d => d.AcquirerId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_ACQUIRER_MAP_ACQUIRER");

                entity.HasOne(d => d.BrandShareNavigation)
                    .WithMany(p => p.TerminalAcquirerMapBrandShareNavigation)
                    .HasForeignKey(d => d.BrandShare)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_ACQUIRER_MAP_BRAND_SHARE");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.TerminalAcquirerMapInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_ACQUIRER_MAP_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.TerminalAcquirerMapLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_TERMINAL_ACQUIRER_MAP_LASTUPDATEUSER");

                entity.HasOne(d => d.McgNavigation)
                    .WithMany(p => p.TerminalAcquirerMap)
                    .HasForeignKey(d => d.Mcg)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_ACQUIRER_MAP_MERCHANT_CATEGORY_GROUP");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.TerminalAcquirerMapStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_ACQUIRER_MAP_STATUS");

                entity.HasOne(d => d.Terminal)
                    .WithMany(p => p.TerminalAcquirerMap)
                    .HasForeignKey(d => d.TerminalId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TERMINAL_ACQUIRER_MAP_TERMINAL");

                entity.HasOne(d => d.TransactionCategoryCode)
                    .WithMany(p => p.TerminalAcquirerMap)
                    .HasForeignKey(d => d.TransactionCategoryCodeId)
                    .HasConstraintName("FK_CARDIX.TERMINAL_ACQUIRER_MAP_CARDIX.TRANSACTION_CATEGORY_CODE_TRANSACTION_CATEGORY_CODE_ID");
            });

            modelBuilder.Entity<TerminalDevice>(entity =>
            {
                entity.ToTable("TERMINAL_DEVICE", "CARDIX");

                entity.HasIndex(e => e.DeviceType)
                    .HasName("IX_DEVICE_TYPE");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.HasIndex(e => e.TerminalId)
                    .HasName("IX_TERMINAL_ID");

                entity.Property(e => e.TerminalDeviceId).HasColumnName("TERMINAL_DEVICE_ID");

                entity.Property(e => e.DeviceSerialNo).HasColumnName("DEVICE_SERIAL_NO");

                entity.Property(e => e.DeviceType).HasColumnName("DEVICE_TYPE");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.TerminalId).HasColumnName("TERMINAL_ID");

                entity.HasOne(d => d.DeviceTypeNavigation)
                    .WithMany(p => p.TerminalDeviceDeviceTypeNavigation)
                    .HasForeignKey(d => d.DeviceType)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.TERMINAL_DEVICE_CARDIX.CONSTANT_DEVICE_TYPE");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.TerminalDeviceStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.TERMINAL_DEVICE_CARDIX.CONSTANT_STATUS");

                entity.HasOne(d => d.Terminal)
                    .WithMany(p => p.TerminalDevice)
                    .HasForeignKey(d => d.TerminalId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CARDIX.TERMINAL_DEVICE_CARDIX.TERMINAL_TERMINAL_ID");
            });

            modelBuilder.Entity<TransactionCategoryCode>(entity =>
            {
                entity.ToTable("TRANSACTION_CATEGORY_CODE", "CARDIX");

                entity.HasIndex(e => e.Status)
                    .HasName("IX_STATUS");

                entity.Property(e => e.TransactionCategoryCodeId).HasColumnName("TRANSACTION_CATEGORY_CODE_ID");

                entity.Property(e => e.Categorycode)
                    .IsRequired()
                    .HasColumnName("CATEGORYCODE")
                    .HasMaxLength(4);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(255);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.TransactionCategoryCode)
                    .HasForeignKey(d => d.Status)
                    .HasConstraintName("FK_CARDIX.TRANSACTION_CATEGORY_CODE_CARDIX.CONSTANT_STATUS");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("USER", "CARDIX");

                entity.Property(e => e.UserId).HasColumnName("USER_ID");

                entity.Property(e => e.Changepassworddate)
                    .HasColumnName("CHANGEPASSWORDDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasColumnName("EMAIL")
                    .HasMaxLength(100);

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(25);

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasColumnName("PASSWORD")
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.Suffix)
                    .HasColumnName("SUFFIX")
                    .HasMaxLength(25);

                entity.Property(e => e.Surname)
                    .IsRequired()
                    .HasColumnName("SURNAME")
                    .HasMaxLength(25);

                entity.Property(e => e.UserRoleId).HasColumnName("USER_ROLE_ID");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasColumnName("USERNAME")
                    .HasMaxLength(20);

                entity.Property(e => e.UsertypeId).HasColumnName("USERTYPE_ID");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.UserStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull);

                entity.HasOne(d => d.UserRole)
                    .WithMany(p => p.User)
                    .HasForeignKey(d => d.UserRoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_USER_USER_ROLE");

                entity.HasOne(d => d.Usertype)
                    .WithMany(p => p.UserUsertype)
                    .HasForeignKey(d => d.UsertypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_USER_CONSTANT_USERTYPE");
            });

            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("USER_ROLE", "CARDIX");

                entity.Property(e => e.UserRoleId).HasColumnName("USER_ROLE_ID");

                entity.Property(e => e.Insertdate)
                    .HasColumnName("INSERTDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.InsertuserId).HasColumnName("INSERTUSER_ID");

                entity.Property(e => e.Lastupdatedate)
                    .HasColumnName("LASTUPDATEDATE")
                    .HasColumnType("datetime");

                entity.Property(e => e.LastupdateuserId).HasColumnName("LASTUPDATEUSER_ID");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("NAME")
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Status).HasColumnName("STATUS");

                entity.Property(e => e.UsertypeId).HasColumnName("USERTYPE_ID");

                entity.HasOne(d => d.Insertuser)
                    .WithMany(p => p.UserRoleInsertuser)
                    .HasForeignKey(d => d.InsertuserId)
                    .HasConstraintName("FK_USER_ROLE_INSERTUSER");

                entity.HasOne(d => d.Lastupdateuser)
                    .WithMany(p => p.UserRoleLastupdateuser)
                    .HasForeignKey(d => d.LastupdateuserId)
                    .HasConstraintName("FK_USER_ROLE_LASTUPDATEUSER");

                entity.HasOne(d => d.StatusNavigation)
                    .WithMany(p => p.UserRoleStatusNavigation)
                    .HasForeignKey(d => d.Status)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_USER_ROLE_STATUS");

                entity.HasOne(d => d.Usertype)
                    .WithMany(p => p.UserRoleUsertype)
                    .HasForeignKey(d => d.UsertypeId)
                    .HasConstraintName("FK_USER_ROLE_USERTYPE");
            });

            modelBuilder.Entity<UserRolePageMap>(entity =>
            {
                entity.ToTable("USER_ROLE_PAGE_MAP", "CARDIX");

                entity.Property(e => e.UserRolePageMapId).HasColumnName("USER_ROLE_PAGE_MAP_ID");

                entity.Property(e => e.PageId).HasColumnName("PAGE_ID");

                entity.Property(e => e.PermissionId).HasColumnName("PERMISSION_ID");

                entity.Property(e => e.UserRoleId).HasColumnName("USER_ROLE_ID");

                entity.HasOne(d => d.Page)
                    .WithMany(p => p.UserRolePageMap)
                    .HasForeignKey(d => d.PageId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_USER_ROLE_PAGE_MAP_PAGE");

                entity.HasOne(d => d.Permission)
                    .WithMany(p => p.UserRolePageMap)
                    .HasForeignKey(d => d.PermissionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_USER_ROLE_PAGE_MAP_CONSTANT");

                entity.HasOne(d => d.UserRole)
                    .WithMany(p => p.UserRolePageMap)
                    .HasForeignKey(d => d.UserRoleId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_USER_ROLE_PAGE_MAP_USER_ROLE");
            });
        }
    }
}

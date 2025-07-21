using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Certificates
    {
        public long CertificateId { get; set; }
        public string CertificateIssuedTo { get; set; }
        public string CertificateIssuedBy { get; set; }
        public string CertificateFriendlyName { get; set; }
        public string CertificateVersion { get; set; }
        public string CertificateSerialNo { get; set; }
        public string CertificateSignAlgorithm { get; set; }
        public string CertificateIssuer { get; set; }
        public DateTime CertificateValidFrom { get; set; }
        public DateTime CertificateValidTo { get; set; }
        public string CertificateSubject { get; set; }
        public string CertificateThumbprint { get; set; }
        public int CertificateType { get; set; }
        public string CertificateFullData { get; set; }
        public string CertificateFile { get; set; }
        public int CertificateTableId { get; set; }
        public string CertificateDisplayname { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }
        public bool IS_NEW_CERTIFICATE { get; set; }

        public virtual Constant CertificateTypeNavigation { get; set; }
        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
    }
}

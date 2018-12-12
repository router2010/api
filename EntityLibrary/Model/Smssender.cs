using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Smssender
    {
        public Smssender()
        {
            Sms = new HashSet<Sms>();
            Smssenderparameter = new HashSet<Smssenderparameter>();
        }

        public int SmssenderId { get; set; }
        public string Name { get; set; }
        public string SmsTitle { get; set; }
        public string Url { get; set; }
        public int Protocoltype { get; set; }
        public string Data { get; set; }
        public string Successmessage { get; set; }
        public int? Successcontroloperator { get; set; }
        public DateTime Insertdate { get; set; }
        public int InsertuserId { get; set; }
        public DateTime? Lastupdatedate { get; set; }
        public int? LastupdateuserId { get; set; }
        public int Status { get; set; }

        public virtual User Insertuser { get; set; }
        public virtual User Lastupdateuser { get; set; }
        public virtual Constant StatusNavigation { get; set; }
        public virtual ICollection<Sms> Sms { get; set; }
        public virtual ICollection<Smssenderparameter> Smssenderparameter { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace Verisoft.EntityLibrary.Model
{
    public partial class Attachment
    {
        public long AttachmentId { get; set; }
        public long EmailId { get; set; }
        public string Filename { get; set; }
        public string Filepath { get; set; }

        public virtual Email Email { get; set; }
    }
}

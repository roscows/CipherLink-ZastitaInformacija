using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZIProj
{
    public class FileMetadata
    {
        public string OriginalFileName { get; set; }
        public long FileSize { get; set; }
        public string CreationDate { get; set; }
        public string EncryptionAlgorithm { get; set; } 
        public string HashAlgorithm { get; set; } 
        public string HashValue { get; set; }
        public string Sha2Hash { get; set; } 
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedLibrary.Models
{
    public class TempFileContent
    {
        public byte[] Data { get; set; }
        public string FileName { get; set; }
        public string FileContentType { get; set; }
        public TempFileContent(byte[] data, string fileName, string fileContentType) 
        {
            Data = data;
            FileName = fileName;
            FileContentType = fileContentType;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace QuitTracker.Service.Helpers
{
    public class BlobDTO
    {
        public byte[] Content { get; set; }
        public string Name { get; set; }
        public string ContentType { get; set; }

        //For upload files 
        public IFormFile File { get; set; }
        public string Url { get; set; }
    }
}

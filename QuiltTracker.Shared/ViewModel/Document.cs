using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class Document
    {
        public int Id { get; set; }
        public string DocumentName { get; set; }
        public string DocumentExtension { get; set; }
        public string DocumentPath { get; set; }
        public string DocumentSize { get; set; }
        public string DocumentType { get; set; }
        //[NotMapped]
        public string OriginalFileName { get; set; } //Need to add
        [NotMapped]
        public FileType? FileType { get; set; }
    }
}

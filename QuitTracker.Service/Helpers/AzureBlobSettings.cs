using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuitTracker.Service.Helpers
{
    public class AzureBlobSettings
    {
        public string StorageAccountName { get; set; }
        public string ConnectionString { get; set; }
        public string Key { get; set; }
        public string ContainerName { get; set; }
    }
}

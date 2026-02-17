using QuiltTracker.Data.Model.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}

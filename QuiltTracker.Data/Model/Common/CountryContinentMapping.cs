using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Common
{
    public class CountryContinentMapping
    {
        public int Id { get; set; }
        public int? ContinentId { get; set; }
        [ForeignKey("ContinentId")]
        public virtual Continent? Continent { get; set; }
        public int? CountryId { get; set; }
        [ForeignKey("CountryId")]
        public virtual Country? Country { get; set; }
    }
}

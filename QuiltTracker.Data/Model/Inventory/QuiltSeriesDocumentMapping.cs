using QuiltTracker.Shared.ViewModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Inventory
{
    public class QuiltSeriesDocumentMapping
    {
        public int Id { get; set; }
        [ForeignKey("QuiltSeriesId")]
        public virtual QuiltSeries QuiltSeries { get; set; }
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }

    }
}

using QuiltTracker.Shared.ViewModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    public class HelpDocumentMapping : BaseEntity
    {
        public int DocumentId { get; set; }
        [ForeignKey("DocumentId")]
        public virtual Document Document { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Order
{
    public class OrderInfoViewModel
    {
        public int Id { get; set; }
        public int QuiltsAdded { get; set; }
        public int QuiltsRemaining { get; set; }
        public DateTime AddedOn { get; set; }
        public int QuiltTypeId { get; set; }
        public int PartNumberId { get; set; }
        public string PartNum {  get; set; }
        public bool OpenLine { get; set; }
    }
}

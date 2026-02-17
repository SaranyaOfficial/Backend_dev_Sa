using QuiltTracker.Shared.ViewModel.Help;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.User
{
    public class UserLoginReportResponse
    {
        public List<LogInHistoryViewModel> LoginHistories { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasPrevious;
        public bool HasNext;
    }
}

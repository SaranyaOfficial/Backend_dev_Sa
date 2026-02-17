using QuiltTracker.Shared.ViewModel.Help;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuitTracker.Service.IServices
{
    public interface IHelpService
    {
        Task<FAQListViewModel?> GetFAQs();
        Task<FAQViewModel?> GetFAQById(int id);
        Task<int> AddUpdateFAQ(FAQViewModel model);
        Task<int> DeleteFAQ(int id);
    }
}

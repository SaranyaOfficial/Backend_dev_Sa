using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Help;
using QuitTracker.Service.IServices;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FAQController : ControllerBase
    {
        private readonly IHelpService _helpService;
        private readonly BaseViewModel _baseViewModel;
        public FAQController(IHelpService helpService, BaseViewModel baseViewModel)
        {
            this._baseViewModel = baseViewModel;
            this._helpService = helpService;
        }

        [AuthorizeForExistingUser]
        [HttpGet("GetFAQs")]
        public async Task<BaseViewModel> GetFAQs()
        {
            await _helpService.GetFAQs();
            return _baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GetFAQById/{id:int}")]
        public async Task<BaseViewModel> GetFAQById(int id)
        {
            await _helpService.GetFAQById(id);
            return _baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("AddUpdateFAQ")]
        public async Task<BaseViewModel> AddUpdateFAQ([FromBody] FAQViewModel model)
        {
            await _helpService.AddUpdateFAQ(model);
            return _baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpDelete("DeleteFAQ/{id:int}")]
        public async Task<BaseViewModel> DeleteFAQ(int id)
        {
            await _helpService.DeleteFAQ(id);
            return _baseViewModel;
        }
    }
}

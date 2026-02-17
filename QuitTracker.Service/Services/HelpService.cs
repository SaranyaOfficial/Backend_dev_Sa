using AutoMapper;
using QuiltTracker.Data;
using QuiltTracker.Data.Model;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Help;
using QuitTracker.Service.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace QuitTracker.Service.Services
{
    public class HelpService:IHelpService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IMapper _mapper;

        public HelpService(QTDBContext dbContext, BaseViewModel baseViewModel, IMapper mapper)
        {
            this._dbContext = dbContext;
            this._baseViewModel = baseViewModel;
            this._mapper = mapper;
        }

        public async Task<FAQListViewModel?> GetFAQs()
        {
            try
            {
                var faqs = _dbContext.FAQ.ToList();
                var faqVM = new FAQListViewModel();
                faqVM.WebApplicationFAQ = _mapper.Map<List<FAQViewModel>>(faqs.Where(m => m.ApplicationId == 2).ToList());
                faqVM.MobileApplicationFAQ = _mapper.Map<List<FAQViewModel>>(faqs.Where(m => m.ApplicationId == 1).ToList());
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 1, faqVM);
                return faqVM;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<FAQViewModel?> GetFAQById(int id)
        {
            try
            {
                var faq = _dbContext.FAQ.FirstOrDefault(x => x.Id == id);
                if (faq == null)
                {
                    _baseViewModel.ChangeState("FAQ not found.", HttpStatusCode.BadRequest);
                    return null;
                }
                else
                {
                    var faqVM = _mapper.Map<FAQViewModel>(faq);
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, faqVM);
                    return faqVM;
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<int> AddUpdateFAQ(FAQViewModel model)
        {
            int retVal = 0;
            try
            {
                if (model == null)
                {
                    _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.BadRequest);
                }
                else
                {
                    if (model.Id > 0)
                    {
                        var faq = _dbContext.FAQ.FirstOrDefault(m => m.Id == model.Id);
                        if (faq != null)
                        {
                            _mapper.Map<FAQViewModel, FAQ>(model, faq);
                            await _dbContext.SaveChangesAsync();
                            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: faq.Id);
                        }
                        else
                        {
                            _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.BadRequest);
                        }
                    }
                    else
                    {
                        var faq = _mapper.Map<FAQ>(model);
                        await _dbContext.FAQ.AddAsync(faq);
                        retVal = await _dbContext.SaveChangesAsync();
                        if (retVal > 0)
                            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.Created, id: faq.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);

            }
            return retVal;
        }
        public async Task<int> DeleteFAQ(int id)
        {
            int retVal = 0;
            try
            {
                var faq = _dbContext.FAQ.FirstOrDefault(x => x.Id == id);
                if (faq == null)
                {
                    _baseViewModel.ChangeState("FAQ not found.", HttpStatusCode.BadRequest);
                }
                else
                {
                    _dbContext.FAQ.Remove(faq);
                    await _dbContext.SaveChangesAsync();
                    _baseViewModel.ChangeState("FAQ removed successfully.", HttpStatusCode.OK);
                    retVal = 1;
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);

            }
            return retVal;
        }
    }
}

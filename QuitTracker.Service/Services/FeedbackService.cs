using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using QuiltTracker.Data;
using QuiltTracker.Data.Model;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Feedback;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class FeedbackService : IFeedbackService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IMailService _mailService;
        private readonly IConfiguration _configuration;
        private readonly IParameterValidatorService _parameterValidator;

        public FeedbackService(QTDBContext dbContext, IConfiguration configuration, BaseViewModel baseViewModel, IMailService mailService, IParameterValidatorService parameterValidator)
        {
            _configuration = configuration;
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _mailService = mailService;
            _parameterValidator = parameterValidator;
        }

        public async Task<bool?> AddFeedback(UserFeedbackViewModel model, int userId, string role)
        {
            try
            {
                if (string.IsNullOrEmpty(model.Description))
                {
                    _baseViewModel.ChangeState("please add something to feedback.", HttpStatusCode.BadRequest);
                    return false;
                }
                var user = _dbContext.User.FirstOrDefault(m => m.Id == userId);
                if (user == null || user.UserMappings == null)
                {
                    _baseViewModel.ChangeState("Invalid User", HttpStatusCode.BadRequest);
                    return false;
                }
                else
                {
                    model.Title = model.Title ?? "User Feedback";
                    string customerName = user.UserMappings.CustGroup.Name;
                    UserFeedback userFeedback = new();
                    userFeedback.UserId = userId;
                    userFeedback.Title = model.Title;
                    userFeedback.Description = model.Description;
                    userFeedback.CreatedDate = DateTime.Now;
                    await _dbContext.UserFeedback.AddAsync(userFeedback);
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                    {
                        List<string> toEmails = new List<string>();
                        var distributionList = _dbContext.DistributionList.Where(d => (d.EmailScenarioId == 5) && !d.isDeleted).ToList();
                        foreach (var distribution in distributionList)
                        {
                            var distributionMembers = distribution.DistributionListMembers.ToList();
                            foreach (var member in distributionMembers)
                            {
                                var emailuser = _dbContext.Users.FirstOrDefault(u => u.Id == member.GroupMemberId && !u.isDeleted);
                                string toEmail = emailuser?.Email;
                                toEmails.Add(toEmail);
                            }
                        }
                        //string email = _configuration["UserFeedbackEmail"];
                        if (toEmails.Count > 0)
                        {
                            var requestMail = new MailRequest()
                            {
                                ToEmail = String.Join(",", toEmails),
                                Subject = model.Title,
                                Body = model.Description
                            };
                            using var streamReader = new StreamReader("Templates/UserFeedback.html");
                            var mailContent = await streamReader.ReadToEndAsync();
                            mailContent = mailContent.Replace("@@CustomerName@@", $"{customerName}");
                            mailContent = mailContent.Replace("@@Feedback@@", requestMail.Body);

                            await _mailService.SendEmailAsync(requestMail, mailContent);
                        }
                        _baseViewModel.ChangeState("Feedback Added", HttpStatusCode.OK);
                        return true;
                    }
                }
                _baseViewModel.ChangeState("Could not add Feedback.", HttpStatusCode.InternalServerError);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return false;
            }
        }

        public async Task<PagedList<UserFeedbackModel>> GetUserFeedbackAsync(FeedbackParameters parameters)
        {
            try
            {
                List<UserFeedbackModel> userFeedbackModels = new();
                if (parameters.CustGroupId > 0 && !_parameterValidator.ValidateParameters(custGroupIds: new() { parameters.CustGroupId }))
                {
                    return null;
                }
                if (parameters.LocationIds != null && !_parameterValidator.ValidateParameters(locatIds: parameters.LocationIds.ToList()))
                {
                    return null;
                }

                IEnumerable<int> userIds = await GetUserIdList(parameters);
                List<UserFeedback> resp = UserFeedbackList(parameters, userIds);

                foreach (var userFeedback in resp)
                {
                    UserFeedbackModel userFeedbackModel = new();
                    userFeedbackModel.Title = userFeedback.Title;
                    userFeedbackModel.Description = userFeedback.Description;
                    userFeedbackModel.CreatedDate = userFeedback.CreatedDate;
                    userFeedbackModel.Customer = userFeedback.User.UserMappings?.CustGroup?.Name
                              ?? userFeedback.User.UserMappings?.Customer?.Name
                              ?? "";
                    userFeedbackModel.Location = userFeedback.User.UserMappings?.Location?.Name ?? "";
                    userFeedbackModels.Add(userFeedbackModel);
                }

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                var userFeedbackPagedList = PagedList<UserFeedbackModel>.ToPagedList(userFeedbackModels, parameters.PageNumber, parameters.PageSize);
                return userFeedbackPagedList;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }

        }

        private List<UserFeedback> UserFeedbackList(FeedbackParameters parameters, IEnumerable<int> userIds)
        {
            List<UserFeedback> resp = new List<UserFeedback>();
            if (parameters.StartDate != null && parameters.EndDate != null)
            {
                resp = _dbContext.UserFeedback.Where(l => userIds.Contains(l.UserId) && l.CreatedDate.Value.Date >= parameters.StartDate && l.CreatedDate.Value.Date <= parameters.EndDate).ToList();
            }
            else if (parameters.StartDate != null)
            {
                resp = _dbContext.UserFeedback.Where(l => userIds.Contains(l.UserId) && l.CreatedDate.Value.Date >= parameters.StartDate).ToList();
            }
            else if (parameters.EndDate != null)
            {
                resp = _dbContext.UserFeedback.Where(l => userIds.Contains(l.UserId) && l.CreatedDate.Value.Date <= parameters.EndDate).ToList();
            }
            else
            {
                resp = _dbContext.UserFeedback.Where(l => userIds.Contains(l.UserId)).ToList();
            }
            return resp.OrderByDescending(m => m.CreatedDate).ToList();
        }

        private async Task<IEnumerable<int>> GetUserIdList(FeedbackParameters parameters)
        {
            IEnumerable<int> userIds;

            userIds = await _dbContext.UserMappings.Where(m => parameters.CustGroupId > 0 ? m.CustGroupId == parameters.CustGroupId : true).Select(m => m.UserId).ToListAsync();

            if (parameters.LocationIds != null && parameters.LocationIds.Length > 0)
            {
                userIds = await _dbContext.UserMappings.Where(m => parameters.LocationIds.Contains(m.Location.Id)).Select(m => m.UserId).ToListAsync();
            }

            return userIds;
        }
    }
}

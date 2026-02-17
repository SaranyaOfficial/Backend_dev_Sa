using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.DistributionList;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class DistributionService : IDistributionService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        private readonly IMailService _mailService;

        public DistributionService(QTDBContext dbContext, IMapper mapper, BaseViewModel baseViewModel, IMailService mailService)
        {
            this._dbContext = dbContext;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
            this._mailService = mailService;
        }

        //public async Task<IQueryable<DistributionList>> GetDistributionListsAsync(string? role, int custGroupId, string? sortBy, string searchBy = "", int pageNumber = 1, int pageSize = 10, bool SortDescendingOrder = false)
        //{
        //    try
        //    {
        //        IQueryable<DistributionList> distributionLists = null;
        //        List<int> userIds = new();
        //        if (!string.IsNullOrEmpty(role))
        //        {
        //            switch (role)
        //            {
        //                case UserRole.MasterAdmin:
        //                    distributionLists = _dbContext.DistributionList
        //                        //.Include(m=>m.Owner).ThenInclude(m=>m.UserMappings)
        //                        .Include(m=>m.Owner).ThenInclude(m=>m.UserProperties)
        //                        .Where(l => !l.isDeleted
        //                                                                && (l.Owner.UserProperties.FullName.ToLower().Contains(parameters.SearchBy.ToLower())
        //                                                                    || l.Name.ToLower().Contains(parameters.SearchBy.ToLower())
        //                                                                    )).AsQueryable();
        //                    break;
        //                case UserRole.ConsignmentAdmin:
        //                    userIds = _dbContext.UserRoles.Where(u => u.RoleId == (int)UserRoleEnum.ConsignmentAdmin).Select(u => u.UserId).ToList();
        //                    distributionLists = _dbContext.DistributionList
        //                        .Include(m => m.Owner).ThenInclude(m => m.UserProperties)
        //                        .Where(l => !l.isDeleted
        //                                                                                && (userIds.Contains(l.OwnerId ?? 0) && (l.Owner.UserProperties.FullName.ToLower().Contains(parameters.SearchBy.ToLower())
        //                                                                                    || l.Name.ToLower().Contains(parameters.SearchBy.ToLower()))
        //                                                                                    )).AsQueryable();
        //                    break;
        //                case UserRole.CustomerAdmin:
        //                case UserRole.GlobalCompanyAdmin:
        //                    distributionLists = _dbContext.DistributionList
        //                        .Include(m => m.Owner).ThenInclude(m => m.UserMappings)
        //                        .Include(m => m.Owner).ThenInclude(m => m.UserProperties)
        //                        .Where(l => !l.isDeleted
        //                                                                               && (l.Owner.UserMappings.CustGroupId == custGroupId && (l.Owner.UserProperties.FullName.ToLower().Contains(parameters.SearchBy.ToLower())
        //                                                                                   || l.Name.ToLower().Contains(parameters.SearchBy.ToLower()))
        //                                                                                   )).AsQueryable();

        //                    break;
        //            }
        //        }
        //        //var  distributionLists.Select(l => new DistributionList
        //        // {
        //        //     Id = l.Id,
        //        //     Name = l.Name,
        //        //     OwnerId = l.OwnerId,
        //        //     Owner = l.Owner,
        //        //     EmailScenarioId = l.EmailScenarioId,
        //        //     EmailScenario = l.EmailScenario,
        //        //     DistributionListMembers = l.DistributionListMembers.Where(m => !m.isDeleted).ToList(),
        //        //     CreatedDate = l.CreatedDate
        //        // });
        //        // 🔥 Apply sorting based on request parameters

        //        // -------------------------------Add for Sorting Logic--------------------------//
        //        if (!string.IsNullOrEmpty(parameters.SortByColumn))
        //        {
        //            bool desc = parameters.SortDescendingOrder;

        //            switch (parameters.SortByColumn.ToLower())
        //            {
        //                case "name":
        //                    distributionLists = desc
        //                        ? distributionLists.OrderByDescending(x => x.Name)
        //                        : distributionLists.OrderBy(x => x.Name);
        //                    break;

        //                case "fullname":
        //                    distributionLists = desc
        //                        ? distributionLists.OrderByDescending(x => x.Owner.UserProperties.FullName)
        //                        : distributionLists.OrderBy(x => x.Owner.UserProperties.FullName);
        //                    break;

        //                case "createddate":
        //                    distributionLists = desc
        //                        ? distributionLists.OrderByDescending(x => x.CreatedDate)
        //                        : distributionLists.OrderBy(x => x.CreatedDate);
        //                    break;
        //            }
        //        }

        //        var pagedList = PagedList<DistributionList>.ToPagedQueryable(distributionLists, parameters.PageNumber, parameters.PageSize);

        //        _baseViewModel.Data = new
        //        {
        //            pagedList.TotalCount,
        //            pagedList.PageNumber,
        //            pagedList.PageSize,
        //            pagedList.TotalPages,
        //            pagedList.HasPrevious,
        //            pagedList.HasNext,
        //            DistributionLists = _mapper.Map<List<DistributionListViewModel>>(pagedList)
        //        };

        //        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, _baseViewModel.Data);
        //        return distributionLists;
        //    }
        //    catch (Exception ex)
        //    {
        //        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
        //        _baseViewModel.Exception = BaseViewModel.MapException(ex);
        //        return null;
        //    }
        //}

        //public async Task<BaseViewModel> GetDistributionListsAsync(string role,int custGroupId,string sortByColumn, string searchBy = "",int pageNumber = 1,int pageSize = 10,bool SortDescendingOrder = false)
        //{
        //    try
        //    {
        //        IQueryable<DistributionList> query;

        //        searchBy = searchBy?.ToLower() ?? "";

        //        // ROLE FILTERS
        //        switch (role)
        //        {
        //            case UserRole.MasterAdmin:
        //                query = _dbContext.DistributionList
        //                    .Include(x => x.Owner).ThenInclude(x => x.UserProperties)
        //                    .Where(x => !x.isDeleted &&
        //                        (x.Name.ToLower().Contains(searchBy) ||
        //                         x.Owner.UserProperties.FullName.ToLower().Contains(searchBy)));
        //                break;

        //            case UserRole.ConsignmentAdmin:
        //                var userIds = _dbContext.UserRoles
        //                    .Where(u => u.RoleId == (int)UserRoleEnum.ConsignmentAdmin)
        //                    .Select(u => u.UserId)
        //                    .ToList();

        //                query = _dbContext.DistributionList
        //                    .Include(x => x.Owner).ThenInclude(x => x.UserProperties)
        //                    .Where(x => !x.isDeleted &&
        //                        userIds.Contains(x.OwnerId ?? 0) &&
        //                        (x.Name.ToLower().Contains(searchBy) ||
        //                         x.Owner.UserProperties.FullName.ToLower().Contains(searchBy)));
        //                break;

        //            case UserRole.CustomerAdmin:
        //            case UserRole.GlobalCompanyAdmin:
        //                query = _dbContext.DistributionList
        //                    .Include(x => x.Owner).ThenInclude(x => x.UserMappings)
        //                    .Include(x => x.Owner).ThenInclude(x => x.UserProperties)
        //                    .Where(x => !x.isDeleted &&
        //                        x.Owner.UserMappings.CustGroupId == custGroupId &&
        //                        (x.Name.ToLower().Contains(searchBy) ||
        //                         x.Owner.UserProperties.FullName.ToLower().Contains(searchBy)));
        //                break;

        //            default:
        //                query = _dbContext.DistributionList
        //                    .Include(x => x.Owner).ThenInclude(x => x.UserProperties)
        //                    .Where(x => !x.isDeleted);
        //                break;
        //        }

        //        // 🔥 SORTING
        //        switch (sortByColumn?.ToLower())
        //        {
        //            case "name":
        //                query = SortDescendingOrder ? query.OrderByDescending(x => x.Name)
        //                                       : query.OrderBy(x => x.Name);
        //                break;

        //            case "ownername":
        //                query = SortDescendingOrder
        //                    ? query.OrderByDescending(x => x.Owner.UserProperties.FullName)
        //                    : query.OrderBy(x => x.Owner.UserProperties.FullName);
        //                break;

        //            case "createddate":
        //                query = SortDescendingOrder
        //                    ? query.OrderByDescending(x => x.CreatedDate)
        //                    : query.OrderBy(x => x.CreatedDate);
        //                break;

        //            default:
        //                // DEFAULT SORT (like quilt)
        //                query = SortDescendingOrder
        //                    ? query.OrderByDescending(x => x.Name)
        //                    : query.OrderBy(x => x.Name);
        //                break;
        //        }

        //        // 🔥 PAGINATION (same as quilt)
        //        var pagedList = PagedList<DistributionList>.ToPagedQueryable(query, pageNumber, pageSize);

        //        var data = new
        //        {
        //            TotalCount = pagedList.TotalCount,
        //            PageNumber = pagedList.PageNumber,
        //            PageSize = pagedList.PageSize,
        //            TotalPages = pagedList.TotalPages,
        //            HasPrevious = pagedList.HasPrevious,
        //            HasNext = pagedList.HasNext,
        //            DistributionLists = _mapper.Map<List<DistributionListViewModel>>(pagedList)
        //        };

        //        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
        //    }
        //    catch (Exception ex)
        //    {
        //        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
        //        _baseViewModel.Exception = BaseViewModel.MapException(ex);
        //    }

        //    return _baseViewModel;
        //}

        public async Task<IQueryable<DistributionList>> GetDistributionListsAsync(string? role, int custGroupId, PagingParameters parameters)
        {
            try
            {
                IQueryable<DistributionList> distributionLists = null;
                List<int> userIds = new();
                string search = parameters.SearchBy?.ToLower() ?? "";
                if (!string.IsNullOrEmpty(role))
                {
                    switch (role)
                    {
                        case UserRole.MasterAdmin:
                            distributionLists = _dbContext.DistributionList.Where(l => !l.isDeleted
                                                                        && (l.Owner.UserProperties.FullName.ToLower().Contains(parameters.SearchBy.ToLower())
                                                                            || l.Name.ToLower().Contains(parameters.SearchBy.ToLower())
                                                                            )).AsQueryable();
                            break;
                        case UserRole.ConsignmentAdmin:
                            userIds = _dbContext.UserRoles.Where(u => u.RoleId == (int)UserRoleEnum.ConsignmentAdmin).Select(u => u.UserId).ToList();
                            distributionLists = _dbContext.DistributionList.Where(l => !l.isDeleted
                                                                                        && (userIds.Contains(l.OwnerId ?? 0) && (l.Owner.UserProperties.FullName.ToLower().Contains(parameters.SearchBy.ToLower())
                                                                                            || l.Name.ToLower().Contains(parameters.SearchBy.ToLower()))
                                                                                            )).AsQueryable();
                            break;
                        case UserRole.CustomerAdmin:
                        case UserRole.GlobalCompanyAdmin:
                            distributionLists = _dbContext.DistributionList.Where(l => !l.isDeleted
                                                                                       && (l.Owner.UserMappings.CustGroupId == custGroupId && (l.Owner.UserProperties.FullName.ToLower().Contains(parameters.SearchBy.ToLower())
                                                                                           || l.Name.ToLower().Contains(parameters.SearchBy.ToLower()))
                                                                                           )).AsQueryable();

                            break;
                    }
                }
                //  ADD SORTING 


                switch (parameters.SortByColumn?.ToLower())
                {
                    case "name":
                        distributionLists = parameters.SortDescendingOrder
                            ? distributionLists.OrderByDescending(x => x.Name)
                            : distributionLists.OrderBy(x => x.Name);
                        break;

                    case "ownername":
                        distributionLists = parameters.SortDescendingOrder
                            ? distributionLists.OrderByDescending(x => x.Owner.UserProperties.FullName)
                            : distributionLists.OrderBy(x => x.Owner.UserProperties.FullName);
                        break;

                    case "createddate":
                        distributionLists = parameters.SortDescendingOrder
                            ? distributionLists.OrderByDescending(x => x.CreatedDate)
                            : distributionLists.OrderBy(x => x.CreatedDate);
                        break;

                    default:
                        // Default sort by name
                        distributionLists = parameters.SortDescendingOrder
                            ? distributionLists.OrderByDescending(x => x.Name)
                            : distributionLists.OrderBy(x => x.Name);
                        break;
                }
                //var  distributionLists.Select(l => new DistributionList
                // {
                //     Id = l.Id,
                //     Name = l.Name,
                //     OwnerId = l.OwnerId,
                //     Owner = l.Owner,
                //     EmailScenarioId = l.EmailScenarioId,
                //     EmailScenario = l.EmailScenario,
                //     DistributionListMembers = l.DistributionListMembers.Where(m => !m.isDeleted).ToList(),
                //     CreatedDate = l.CreatedDate
                // });

                var pagedList = PagedList<DistributionList>.ToPagedQueryable(distributionLists, parameters.PageNumber, parameters.PageSize);
                _baseViewModel.Data = new
                {
                    pagedList.TotalCount,
                    pagedList.PageNumber,
                    pagedList.PageSize,
                    pagedList.TotalPages,
                    pagedList.HasPrevious,
                    pagedList.HasNext,
                    DistributionLists = _mapper.Map<List<DistributionListViewModel>>(pagedList)
                };

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, _baseViewModel.Data);
                return distributionLists;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<DistributionList> GetDistributionListByIdAsync(int id,int userId)
        {

            try
            {
                var userMapping=_dbContext.UserMappings.FirstOrDefault(m=>m.UserId== userId);
                if (userMapping == null)
                {
                    _baseViewModel.ChangeState("Invalid User.", HttpStatusCode.BadRequest, id: id);
                    return null;
                }
                
                var distributionList = await _dbContext.DistributionList.Where(l => l.Id == id && !l.isDeleted)
                                                                        .Select(l => new DistributionList
                                                                        {
                                                                            Id = l.Id,
                                                                            Name = l.Name,
                                                                            OwnerId = l.OwnerId,
                                                                            Owner = l.Owner,
                                                                            EmailScenarioId = l.EmailScenarioId,
                                                                            EmailScenario = l.EmailScenario,
                                                                            DistributionListMembers = l.DistributionListMembers.Where(m => !m.isDeleted).ToList(),
                                                                            CreatedDate = l.CreatedDate
                                                                        })
                                                                         .FirstOrDefaultAsync();
                if(userMapping.User.UserProperties.RoleId==(int)UserRoleEnum.GlobalCompanyAdmin || userMapping.User.UserProperties.RoleId == (int)UserRoleEnum.CustomerAdmin)
                {
                    if(distributionList != null && distributionList.Owner.UserMappings.CustGroupId != userMapping.CustGroupId)
                    {
                        _baseViewModel.ChangeState(BaseViewModel.UnAuthrizeAccess, HttpStatusCode.Unauthorized, id: id);
                        return null;
                    }
                }
                if (distributionList == null)
                    _baseViewModel.ChangeState("Distribution list not found.", HttpStatusCode.BadRequest, id: id);
                else
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: id);

                return distributionList;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<DistributionList> AddDistributionListAsync(AddDistributionListViewModel model, int userId)
        {
            try
            {
                if (model.OwnerId != userId)
                {
                    _baseViewModel.ChangeState(BaseViewModel.UnAuthrizeAccess, HttpStatusCode.Unauthorized, id: model.OwnerId);
                    return null;
                }

                if (model.Id > 0 && !await DistributionListExists(model.Id))
                {
                    _baseViewModel.ChangeState("Distribution list not found.", HttpStatusCode.BadRequest, id: model.Id);
                    return null;
                }
                if (model.Id <= 0)
                {
                    var distributionListModel = _mapper.Map<DistributionList>(model);
                    await _dbContext.DistributionList.AddAsync(distributionListModel);
                    var added = await _dbContext.SaveChangesAsync();
                    if (added > 0)
                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.Created, id: distributionListModel.Id);
                    else
                        throw new Exception("Could not add distribution list.");

                    return distributionListModel;
                }
                var updatedList = await _dbContext.DistributionList.FirstOrDefaultAsync(l => l.Id == model.Id && !l.isDeleted);
                if (updatedList != null)
                {
                    updatedList.Name = model.Name;
                    updatedList.EmailScenarioId = model.EmailScenarioId;
                    foreach (var member in model.DistributionListMembers)
                    {
                        if (!updatedList.DistributionListMembers.Any(m => m.GroupMemberId == member.GroupMemberId))
                            updatedList.DistributionListMembers.Add(_mapper.Map<DistributionListMember>(member));
                    }
                    var newMembers = model.DistributionListMembers.Select(m => m.GroupMemberId);
                    var existingMembers = updatedList.DistributionListMembers.Where(m => m.GroupMemberId.HasValue).Select(m => m.GroupMemberId.Value).ToArray();
                    var ids = existingMembers.Except(newMembers);
                    if (ids.Any())
                    {
                        foreach (var id in ids)
                        {
                            var member = updatedList.DistributionListMembers.Where(m => m.GroupMemberId == id).FirstOrDefault();
                            if (member != null)
                            {
                                updatedList.DistributionListMembers.Remove(member);
                            }
                        }
                    }
                    var updated = await _dbContext.SaveChangesAsync();
                    if (updated > 0)
                        _baseViewModel.ChangeState("Distribution list updated successfully.", HttpStatusCode.OK, id: updatedList.Id);
                    else
                        _baseViewModel.ChangeState("No changes made to distribution list.", HttpStatusCode.NotModified, id: updatedList.Id);
                }
                return updatedList;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<DistributionList> DeleteDistributionListAsync(int id, int userId)
        {
            try
            {
                var deletedList = await _dbContext.DistributionList.FirstOrDefaultAsync(l => l.Id == id && !l.isDeleted);
                if (deletedList != null && deletedList.OwnerId != userId)
                {
                    _baseViewModel.ChangeState(BaseViewModel.UnAuthrizeAccess, HttpStatusCode.Unauthorized, id: id);
                    return null;
                }
                if (deletedList == null)
                {
                    _baseViewModel.ChangeState("Distribution list not found.", HttpStatusCode.BadRequest, id: id);
                    return null;
                }

                deletedList.isDeleted = true;
                var deleted = await _dbContext.SaveChangesAsync();
                if (deleted > 0)
                    _baseViewModel.ChangeState("Distribution list deleted successfully.", HttpStatusCode.OK, id: deletedList.Id);
                else
                    _baseViewModel.ChangeState("Could not delete distribution list.", HttpStatusCode.NotModified, id: deletedList.Id);

                return deletedList;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> DistributionListExists(int id)
        {
            try
            {
                return await _dbContext.DistributionList.AnyAsync(l => l.Id == id && !l.isDeleted);
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        public async Task<IEnumerable<EmailScenario>> GetEmailScenariosAsync()
        {
            try
            {
                var emailScenarios = await _dbContext.EmailScenarios.ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return emailScenarios;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<EmailScenario> GetEmailScenarioByIdAsync(int id)
        {
            try
            {
                var emailScenario = await _dbContext.EmailScenarios.FindAsync(id);
                if (emailScenario == null)
                    _baseViewModel.ChangeState("Email scenario not found.", HttpStatusCode.NotFound, id: id);

                else
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: id);

                return emailScenario;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> AddMailReplenishedOrder(ReplenishedOrderModel model)
        {
            try
            {
                var replenishedOrderModel = _mapper.Map<ReplenishedOrder>(model);
                await _dbContext.ReplenishedOrder.AddAsync(replenishedOrderModel);
                var saved = await _dbContext.SaveChangesAsync();
                if (saved <= 0)
                    return false;

                var userDetail = _dbContext.Users.FirstOrDefault(u => u.Id == model.UserId && !u.isDeleted);
                var locationThresholdValue = await _dbContext.LocationThreshold.FirstOrDefaultAsync(q => q.Id == model.ThresholdId);

                if (locationThresholdValue != null && userDetail != null && model.IsAccepted)
                {
                    List<string> toEmails = new();
                    var distributionList = _dbContext.DistributionList.Where(d => d.EmailScenarioId == 6 && !d.isDeleted).ToList();
                    foreach (var distribution in distributionList)
                    {
                        var distributionMembers = distribution.DistributionListMembers.ToList();
                        foreach (var member in distributionMembers)
                        {
                            var user = _dbContext.Users.FirstOrDefault(u => u.Id == member.GroupMemberId && !u.isDeleted);
                            string toEmail = user?.Email;
                            toEmails.Add(toEmail);
                        }
                    }
                    var requestMail = new GroupMailRequest
                    {
                        ToEmails = toEmails,
                        Subject = "Replenishment Order Request",
                        CCEmail = userDetail.Email
                    };
                    using var streamReader = new StreamReader("Templates/ReplenishedOrderEmail.html");
                    var mailContent = await streamReader.ReadToEndAsync();
                    mailContent = mailContent.Replace("@@customerName@@", userDetail.FirstName + " " + userDetail.LastName);
                    mailContent = mailContent.Replace("@@locationValue@@", User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(locationThresholdValue.Location?.NickName) ? locationThresholdValue.Location?.NickName : locationThresholdValue.Location?.Name);
                    mailContent = mailContent.Replace("@@PartNumber@@", locationThresholdValue.InventoryMappings?.PartNumber);
                    mailContent = mailContent.Replace("@@CustomerFacingDescription@@", locationThresholdValue.InventoryMappings?.CustomerFacingDescription);
                    mailContent = mailContent.Replace("@@ReplenishmentQuantity@@", locationThresholdValue.Quantity.ToString());
                    await _mailService.SendGroupEmailAsync(requestMail, mailContent);
                    _baseViewModel.ChangeStatePopup("Mail Sent Successfully.", HttpStatusCode.OK);
                }
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }
    }
}

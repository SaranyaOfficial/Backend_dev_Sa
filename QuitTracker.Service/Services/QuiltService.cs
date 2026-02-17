using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Common;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Data.Model.Repair;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class QuiltService : IQuiltService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IMapper _mapper;
        private readonly IMailService _mailService;
        private readonly IParameterValidatorService _parameterValidator;
        public QuiltService(QTDBContext dbContext, BaseViewModel baseViewModel, IMapper mapper, IMailService mailService, IParameterValidatorService parameterValidator)
        {
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _mapper = mapper;
            _mailService = mailService;
            _parameterValidator = parameterValidator;
        }

        public async Task<BaseViewModel> GetQuiltsAsync(int quiltTypeId, int quiltStatusId, string role, int userId, string? sortBy, string searchBy = "", int pageNumber = 1, int pageSize = 10, bool SortDescendingOrder = false)
        {
            try
            {
                int locationId = 0;
                IQueryable<Quilt> quilts;
                //if (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser)
                //{
                //    var usermapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                //    if (usermapping != null) { locationId = (int)(usermapping.LocationId ?? 0); }
                //    quilts = _dbContext.Quilts.Where(c => !c.isDeleted && (locationId == 0 || c.LocationId == locationId)
                //                     && (c.SerialNumber.ToLower().Contains(searchBy)
                //                       ) && (c.PalletId == null || c.PalletId == 0) && (c.QuiltStatusId > 3 || c.QuiltStatusId == 1) && c.QuiltStatusId != 12 && (c.AssignedToCustomer != true)).AsQueryable();

                //}
                //else
                //{
                quilts = _dbContext.Quilts.Where(c => !c.isDeleted && (locationId == 0 || c.LocationId == locationId)
                                                     && (c.SerialNumber.ToLower().Contains(searchBy)
                                                       ) && (c.PalletId == null || c.PalletId == 0) && (c.QuiltStatusId == (int)InventoryStatusEnum.OnHand || c.QuiltStatusId == (int)InventoryStatusEnum.Inspection 
                                                       || c.QuiltStatusId == (int)InventoryStatusEnum.Cleaning || c.QuiltStatusId == (int)InventoryStatusEnum.Repairing) && (c.AssignedToCustomer != true) && c.LocationId != null).AsQueryable();
                //}
                if (quiltStatusId > 0)
                    quilts = quilts.Where(q => q.QuiltStatusId == quiltStatusId).AsQueryable();
                if (quiltTypeId > 0)
                    quilts = quilts.Where(q => q.QuiltTypeId == quiltTypeId).AsQueryable();
                switch (sortBy)
                {
                    case "serial_number":
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.SerialNumber).AsQueryable() : quilts.OrderByDescending(q => q.SerialNumber).AsQueryable();
                        break;
                    case "quilt_type":
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.QuiltType.Type).AsQueryable() : quilts.OrderByDescending(q => q.QuiltType.Type).AsQueryable();
                        break;
                    case "quilt_status":
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.QuiltStatus.Status).AsQueryable() : quilts.OrderByDescending(q => q.QuiltStatus.Status).AsQueryable();
                        break;
                    case "assigned_date":
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.AssignedDate).AsQueryable() : quilts.OrderByDescending(q => q.AssignedDate).AsQueryable();
                        break;
                    default:
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.SerialNumber).AsQueryable() : quilts.OrderByDescending(q => q.SerialNumber).AsQueryable();
                        break;
                }
                var pagedList = PagedList<Quilt>.ToPagedQueryable(quilts, pageNumber, pageSize);
                var data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Quilts = _mapper.Map<List<QuiltViewModel>>(pagedList)
                };
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
            }
            return _baseViewModel;
        }

        public async Task<BaseViewModel> GetInActiveQuiltsAsync(int quiltTypeId, int quiltStatusId, int retiredStatusId, string? sortBy, string searchBy = "", int pageNumber = 1, int pageSize = 10, bool SortDescendingOrder = false)
        {
            try
            {
                var quilts = _dbContext.Quilts.Where(c => !c.isDeleted
                                                    && (c.SerialNumber.ToLower().Contains(searchBy)
                                                       ) && (c.PalletId == null || c.PalletId == 0) && c.QuiltStatusId > 3 && (c.QuiltStatusId == (int)InventoryStatusEnum.InActive || c.QuiltStatusId == (int)InventoryStatusEnum.Lost || c.QuiltStatusId == (int)InventoryStatusEnum.Retired) && (c.AssignedToCustomer != true)).AsQueryable();

                if (quiltTypeId > 0)
                    quilts = quilts.Where(q => q.QuiltTypeId == quiltTypeId).AsQueryable();
                if (quiltStatusId == 101)
                    quilts = quilts.Where(q => q.RetiredStatusId == (int)InventoryStatusEnum.Damaged);
                else if (quiltStatusId == 102)
                    quilts = quilts.Where(q => q.RetiredStatusId == (int)InventoryStatusEnum.Lost);
                else if (quiltStatusId == 103)
                    quilts = quilts.Where(q => q.RetiredStatusId == (int)InventoryStatusEnum.RePurposed);
                else if (quiltStatusId > 0)
                    quilts = quilts.Where(q => q.QuiltStatusId == quiltStatusId).AsQueryable();
                //if (retiredStatusId > 0)
                //    quilts = quilts.Where(q => q.RetiredStatusId == retiredStatusId).AsQueryable();

                switch (sortBy)
                {
                    case "serial_number":
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.SerialNumber).AsQueryable() : quilts.OrderByDescending(q => q.SerialNumber).AsQueryable();
                        break;
                    case "quilt_type":
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.QuiltType.Type).AsQueryable() : quilts.OrderByDescending(q => q.QuiltType.Type).AsQueryable();
                        break;
                    case "quilt_status":
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.QuiltStatus.Status).AsQueryable() : quilts.OrderByDescending(q => q.QuiltStatus.Status).AsQueryable();
                        break;
                    case "assigned_date":
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.AssignedDate).AsQueryable() : quilts.OrderByDescending(q => q.AssignedDate).AsQueryable();
                        break;
                    default:
                        quilts = !SortDescendingOrder ? quilts.OrderBy(q => q.SerialNumber).AsQueryable() : quilts.OrderByDescending(q => q.SerialNumber).AsQueryable();
                        break;
                }

                var pagedList = PagedList<Quilt>.ToPagedQueryable(quilts, pageNumber, pageSize);
                var data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Quilts = _mapper.Map<List<QuiltViewModel>>(pagedList)
                };
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
            }
            return _baseViewModel;
        }
        /*
        public async Task<bool> UpdateQuiltStatusAsync(int[] quiltIds, int quiltStatusId, int userType, int retiredStatusId = 0, List<int> quiltRepairTypes = null)
        {
            try
            {
                List<string> toEmails = new();
                string quiltSerialNumbers = null;
                var quiltStatus = await _dbContext.QuiltStatuses.FirstOrDefaultAsync(q => q.Id == quiltStatusId);
                if (quiltStatus == null)
                {
                    _baseViewModel.ChangeState("Selected Quilt Status Does Not Exist", HttpStatusCode.BadRequest);
                    return false;
                }

                foreach (int id in quiltIds)
                {
                    bool retValue = await UpdateQuiltStatus(quiltStatusId, userType, id, quiltStatus, retiredStatusId);
                    if (!retValue)
                    {
                        return false;
                    }
                }
                _dbContext.SaveChanges();
                if (quiltSerialNumbers != null)
                {
                    var distributionList = _dbContext.DistributionList.Where(d => d.EmailScenarioId == 4 && !d.isDeleted).ToList();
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
                    var requestMail = new GroupMailRequest()
                    {
                        ToEmails = toEmails,
                        Subject = "Quilt Status Update"
                    };
                    using var streamReader = new StreamReader("Templates/ReconciledQuiltsEmail.html");
                    var mailContent = await streamReader.ReadToEndAsync();
                    mailContent = mailContent.Replace("@@QuiltSerialNumbers@@", quiltSerialNumbers);
                    await _mailService.SendGroupEmailAsync(requestMail, mailContent);
                }

                if (quiltRepairTypes != null && quiltRepairTypes.Count > 0)
                {
                    await ProcessRepairTypesAfterStatusUpdateAsync(quiltIds, quiltRepairTypes);
                }

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }
        */
        public async Task<bool> UpdateQuiltStatusAsync(int[] quiltIds, int quiltStatusId, int userType, int retiredStatusId = 0, List<int> quiltRepairTypes = null)
        {
            try
            {
                List<string> toEmails = new();
                string quiltSerialNumbers = null;
                var quiltStatus = await _dbContext.QuiltStatuses.FirstOrDefaultAsync(q => q.Id == quiltStatusId);
                if (quiltStatus == null)
                {
                    _baseViewModel.ChangeState("Selected Quilt Status Does Not Exist", HttpStatusCode.BadRequest);
                    return false;
                }

                foreach (int id in quiltIds)
                {
                    bool retValue = await UpdateQuiltStatus(quiltStatusId, userType, id, quiltStatus, retiredStatusId);
                    if (!retValue)
                    {
                        return false;
                    }
                }

                // Save the status & history changes made in UpdateQuiltStatus
                _dbContext.SaveChanges();

                if (quiltSerialNumbers != null)
                {
                    var distributionList = _dbContext.DistributionList.Where(d => d.EmailScenarioId == 4 && !d.isDeleted).ToList();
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
                    var requestMail = new GroupMailRequest()
                    {
                        ToEmails = toEmails,
                        Subject = "Quilt Status Update"
                    };
                    using var streamReader = new StreamReader("Templates/ReconciledQuiltsEmail.html");
                    var mailContent = await streamReader.ReadToEndAsync();
                    mailContent = mailContent.Replace("@@QuiltSerialNumbers@@", quiltSerialNumbers);
                    await _mailService.SendGroupEmailAsync(requestMail, mailContent);
                }

                // IMPORTANT: call the repair-type processor with the quiltStatusId so it can clear or update correctly.
                if ((quiltRepairTypes != null && quiltRepairTypes.Count > 0) || quiltStatusId == 4) // 4 = On Hand
                {
                    await ProcessRepairTypesAfterStatusUpdateAsync(quiltIds, quiltRepairTypes, quiltStatusId);
                }

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        public async Task<bool> UpdateQuiltStatus(int quiltStatusId, int userType, int quiltId, QuiltStatus quiltStatus, int retiredStatusId = 0)
        {
            if (userType == 3 && quiltStatusId != (int)InventoryStatusEnum.Retired && quiltStatusId != (int)InventoryStatusEnum.Cleaning
                && quiltStatusId != (int)InventoryStatusEnum.Damaged)
            {
                _baseViewModel.ChangeState($"You are not Authorized to Change Quilt Status to {quiltStatus.Status}", HttpStatusCode.BadRequest);
                return false;
            }

            var quilt = await _dbContext.Quilts.FirstOrDefaultAsync(q => !(q.isDeleted) && (q.Id == quiltId));
            if (quilt != null)
            {
                if (quilt.PalletId != null)
                {
                    _baseViewModel.ChangeState($"Quilt status can't be changed. Quilt {quilt.SerialNumber} is part of pallet {quilt.Pallet?.SerialNumber}", HttpStatusCode.BadRequest);
                    return false;
                }
                if (quilt.QuiltStatusId == (int)InventoryStatusEnum.Shipped)
                {
                    _baseViewModel.ChangeState($"Quilt Status can't be changed from Shipped", HttpStatusCode.BadRequest);
                    return false;
                }
                if (((quilt.QuiltStatusId >= 4 && quilt.QuiltStatusId <= 6) || quilt.QuiltStatusId == 9) && ((quiltStatusId >= 7 && quiltStatusId <= 8) || quiltStatusId == 10))
                {
                    //quiltSerialNumbers = quiltSerialNumbers + quilt.SerialNumber + "; ";
                }
                if (quiltStatusId == (int)InventoryStatusEnum.Retired)
                {
                    if (retiredStatusId > 0 && (retiredStatusId == (int)InventoryStatusEnum.RePurposed
                        || retiredStatusId == (int)InventoryStatusEnum.Damaged || retiredStatusId == (int)InventoryStatusEnum.Lost))
                    {
                        quilt.RetiredStatusId = retiredStatusId;
                        quilt.RetiredStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == retiredStatusId);
                    }
                    else
                    {
                        _baseViewModel.ChangeState($"Invalid status for retired quilt", HttpStatusCode.BadRequest);
                        return false;
                    }
                }
                if (quilt.QuiltStatusId == (int)InventoryStatusEnum.InActive || quilt.QuiltStatusId == (int)InventoryStatusEnum.Lost || quilt.QuiltStatusId == (int)InventoryStatusEnum.Retired)
                {
                    quilt.ProtectedCount = 0;
                    quilt.IsPrivate = false;
                    _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPrivateQuilt, Reference = $"{quilt.Id}" });
                    quilt.CustomerId = null;
                    var quiltlocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.QuiltId == quiltId);
                    quilt.LocationId = quiltlocation?.LocationId;
                }
                if (userType == 3)
                {
                    var quiltMapping = _dbContext.QuiltMappings.FirstOrDefault(q => q.QuiltId == quiltId && q.Active && !q.isDeleted);
                    var quiltlocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.QuiltId == quiltId && q.Active && !q.isDeleted);
                    if (quiltMapping == null || quiltlocation == null)
                    {
                        _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} is not in your inventory.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    else
                    {

                        if (quiltlocation.QuiltStatusId == (int)InventoryStatusEnum.Retired || quiltlocation.QuiltStatusId == (int)InventoryStatusEnum.Cleaning)
                        {
                            _baseViewModel.ChangeState($"Quilt Status can't be changed from Retired/Cleaning", HttpStatusCode.BadRequest);
                            return false;
                        }
                        if ((quiltlocation.QuiltStatusId == (int)InventoryStatusEnum.InActive || quiltlocation.QuiltStatusId == (int)InventoryStatusEnum.Damaged) && quiltStatusId != (int)InventoryStatusEnum.Retired)
                        {
                            _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} status can only changed to Retired.", HttpStatusCode.BadRequest);
                            return false;
                        }
                        quiltMapping.QuiltStatusId = quiltStatusId;
                        quiltlocation.QuiltStatusId = quiltStatusId;

                    }
                }
                else
                {
                    quilt.QuiltStatusId = quiltStatusId;
                    _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltId, QuiltStatusId = quiltStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{quiltStatusId}" });
                    if (quiltStatusId >= 4 && quiltStatusId <= 7)
                    {
                        var quiltMappings = _dbContext.QuiltMappings.Where(q => q.Quilt.Id == quiltId && (q.Active || !q.isDeleted)).ToList();
                        foreach (var quiltMapping in quiltMappings)
                        {
                            quiltMapping.isDeleted = true;
                            quiltMapping.Active = false;
                        }
                        var quiltLocations = _dbContext.QuiltLocations.Where(q => q.Quilt.Id == quiltId && (q.Active || !q.isDeleted)).ToList();
                        foreach (var quiltLocation in quiltLocations)
                        {
                            quiltLocation.isDeleted = true;
                            quiltLocation.Active = false;
                        }
                    }
                    if (quiltStatusId == (int)InventoryStatusEnum.Retired)
                    {
                        quilt.IsPrivate = false;
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quilt.Id, QuiltActionId = (int)QuiltActionEnum.RemovedFromPrivateQuilt, Reference = $"{quilt.Id}" });
                        quilt.CustomerId = null;
                    }
                }
                //Changes added to change Inspection,Cleaning,Damaged & Repairing Count
                switch (quiltStatusId)
                {
                    case 5:
                        quilt.Inspection++;
                        break;
                    case 6:
                        quilt.Cleaning++;
                        break;
                    case 8:
                        quilt.Damaged++;
                        break;
                    case 9:
                        quilt.Repairing++;
                        break;
                }
                // below changes by Iyappan
                var startOfCurrentSecond = new DateTime(DateTime.UtcNow.Year,
                                        DateTime.UtcNow.Month,
                                        DateTime.UtcNow.Day,
                                        DateTime.UtcNow.Hour,
                                        DateTime.UtcNow.Minute,
                                        DateTime.UtcNow.Second);

                var existingHistory = await _dbContext.QuiltHistory
            .AnyAsync(h => h.QuiltId == quiltId &&
                           h.QuiltActionId == (int)QuiltActionEnum.StatusChangedTo &&
                           h.QuiltStatusId == quiltStatusId &&
                           h.Reference == $"{quiltStatusId}");
                if (!existingHistory)
                {
                    _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = quiltId, QuiltStatusId = quiltStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{quiltStatusId}" });
                }

            }
            else
            {
                _baseViewModel.ChangeState("List of Quilt Ids is not correct", HttpStatusCode.BadRequest);
                return false;
            }
            return true;
        }
        /*
        private async Task ProcessRepairTypesAfterStatusUpdateAsync(
            int[] quiltIds,
            List<int> repairTypeIds
        )
        {
            if (repairTypeIds == null || repairTypeIds.Count == 0) return;

            var utcNow = DateTime.UtcNow;

            // Load all repair types
            var repairTypes = await _dbContext.RepairTypes
                .Where(r => repairTypeIds.Contains(r.RepairTypeId) && r.IsActive)
                .ToListAsync();

            if (!repairTypes.Any()) return;

            foreach (var quiltId in quiltIds)
            {
                // Remove existing QuiltRepairTypes for this quilt
                var existingRepairTypes = await _dbContext.QuiltRepairTypes
                    .Where(qr => qr.QuiltId == quiltId)
                    .ToListAsync();

                if (existingRepairTypes.Any())
                {
                    _dbContext.QuiltRepairTypes.RemoveRange(existingRepairTypes);
                }

                // Find the latest QuiltHistory record for this quilt where status changed
                var lastQuiltHistory = await _dbContext.QuiltHistory
                    .Where(qh => qh.QuiltId == quiltId && qh.QuiltActionId == (int)QuiltActionEnum.StatusChangedTo)
                    .OrderByDescending(qh => qh.CreatedDate)
                    .FirstOrDefaultAsync();

                if (lastQuiltHistory == null)
                    continue;

                // Insert new QuiltRepairTypes and QuiltRepairTypeHistories
                foreach (var rt in repairTypes)
                {
                    _dbContext.QuiltRepairTypes.Add(new QuiltRepairType
                    {
                        QuiltId = quiltId,
                        RepairTypeId = rt.RepairTypeId,
                        CreatedDate = utcNow,
                        UpdatedDate = utcNow
                    });

                    _dbContext.QuiltRepairTypeHistories.Add(new QuiltRepairTypeHistory
                    {
                        QuiltHistoryId = lastQuiltHistory.Id,
                        RepairTypeId = rt.RepairTypeId,
                        CreatedDate = utcNow,
                        UpdatedDate = utcNow
                    });
                }
            }

            await _dbContext.SaveChangesAsync();
        }*/
        private async Task ProcessRepairTypesAfterStatusUpdateAsync(
            int[] quiltIds,
            List<int> repairTypeIds,
            int quiltStatusId
        )
        {
            // nothing to do
            if (quiltIds == null || quiltIds.Length == 0) return;

            var utcNow = DateTime.UtcNow;

            // If status changed to On Hand (4) -> clear all QuiltRepairTypes for the specified quilt(s)
            if (quiltStatusId == 4)
            {
                // Delete all QuiltRepairTypes matching any of the quiltIds
                var toRemove = await _dbContext.QuiltRepairTypes
                    .Where(qr => quiltIds.Contains(qr.QuiltId))
                    .ToListAsync();

                if (toRemove.Any())
                {
                    _dbContext.QuiltRepairTypes.RemoveRange(toRemove);
                    await _dbContext.SaveChangesAsync();
                }

                // Per your requirement, only clear QuiltRepairType table for On Hand — do not add new ones.
                return;
            }

            // For non-OnHand statuses: if no repair types supplied, nothing to do
            if (repairTypeIds == null || repairTypeIds.Count == 0) return;

            // Load valid/active repair types once
            var repairTypes = await _dbContext.RepairTypes
                .Where(r => repairTypeIds.Contains(r.RepairTypeId) && r.IsActive)
                .ToListAsync();

            if (!repairTypes.Any()) return;

            foreach (var quiltId in quiltIds)
            {
                // Remove existing QuiltRepairTypes for this quilt (delete all matching quiltId)
                var existingRepairTypes = await _dbContext.QuiltRepairTypes
                    .Where(qr => qr.QuiltId == quiltId)
                    .ToListAsync();

                if (existingRepairTypes.Any())
                {
                    _dbContext.QuiltRepairTypes.RemoveRange(existingRepairTypes);
                }

                // Find the latest QuiltHistory record for this quilt where status changed (if present)
                var lastQuiltHistory = await _dbContext.QuiltHistory
                    .Where(qh => qh.QuiltId == quiltId && qh.QuiltActionId == (int)QuiltActionEnum.StatusChangedTo)
                    .OrderByDescending(qh => qh.CreatedDate)
                    .FirstOrDefaultAsync();

                // Add new QuiltRepairTypes and QuiltRepairTypeHistories (history only if lastQuiltHistory exists)
                foreach (var rt in repairTypes)
                {
                    _dbContext.QuiltRepairTypes.Add(new QuiltRepairType
                    {
                        QuiltId = quiltId,
                        RepairTypeId = rt.RepairTypeId,
                        CreatedDate = utcNow,
                        UpdatedDate = utcNow
                    });

                    if (lastQuiltHistory != null)
                    {
                        _dbContext.QuiltRepairTypeHistories.Add(new QuiltRepairTypeHistory
                        {
                            QuiltHistoryId = lastQuiltHistory.Id,
                            RepairTypeId = rt.RepairTypeId,
                            CreatedDate = utcNow,
                            UpdatedDate = utcNow
                        });
                    }
                }
            }

            await _dbContext.SaveChangesAsync();
        }


        public async Task<bool> GetQuiltPalletDetailsAsync(QuiltPalletFilterParameters parameters, int userType)
        {
            try
            {
                if (parameters == null || (parameters != null && parameters.individualQuiltPallets && parameters.individualQuiltsOnly))
                {
                    _baseViewModel.ChangeState("Bad Request", HttpStatusCode.BadRequest);
                    return false;
                }
                else
                {
                    if (parameters.SerialNumbers != null && parameters.SerialNumbers.Length > 0)
                    {
                        var serials = parameters.SerialNumbers.Select(m => m.Trim()).ToArray();
                        var quilts = _dbContext.Quilts.Where(q => serials.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                        var pallets = _dbContext.Pallets.Include(m=>m.Quilts).Where(q => serials.Contains(q.SerialNumber) && !q.isDeleted).ToList();
                        var validQuiltSerialNumbers = quilts.Select(m => m.SerialNumber);
                        var validPalletSerialNumbers = pallets.Select(m => m.SerialNumber);
                        var palletIds = pallets.Select(m => m.Id);
                        var palletMappings = _dbContext.PalletMappings.Where(p => validPalletSerialNumbers.Contains(p.Pallet.SerialNumber)).ToList();
                        var currentQuiltLocations = _dbContext.QuiltLocations.Include(m=>m.Order).Include(m=>m.Order.Customer).Where(p => (validQuiltSerialNumbers.Contains(p.Quilt.SerialNumber) || (p.Quilt.PalletId.HasValue && palletIds.Contains(p.Quilt.PalletId.Value))) && p.Active && !p.isDeleted).ToList();
                        var quiltStatuses = _dbContext.QuiltStatuses.ToList();
                        List<QuiltPalletViewModel> quiltPalletDetails = new();
                        int previousCustomerId = -1;
                        int previousOrderId = -1;
                        if (parameters.individualQuiltsOnly)
                        {
                            foreach (var serialNumber in parameters.SerialNumbers)
                            {
                                var quilt =  quilts.FirstOrDefault(q => q.SerialNumber == serialNumber.Trim());
                                if (quilt != null)
                                {
                                    if (!quilt.PalletId.HasValue)
                                    {
                                        var location = currentQuiltLocations.FirstOrDefault(m => m.QuiltId == quilt.Id && m.Active && !m.isDeleted);
                                        var data = new QuiltPalletViewModel
                                        {
                                            Id = quilt.Id,
                                            SerialNumber = quilt.SerialNumber,
                                            Quilts = null,
                                            StatusId = location != null ? location.QuiltStatusId : quilt.QuiltStatusId,
                                            Status = location != null ? location.QuiltStatus?.Status : quilt.QuiltStatus?.Status,
                                            TypeId = quilt.QuiltTypeId,
                                            Type = quilt.QuiltType?.Type,
                                            MasterQuiltTypeId = quilt.QuiltType?.MasterQuiltType?.Id,
                                            LocationId = location?.LocationId,
                                            AssignedToCustomer = quilt.AssignedToCustomer ?? false
                                        };
                                        if (parameters.customerDetailsRequired && location != null)
                                        {
                                            //var quiltMapping = _dbContext.QuiltMappings.FirstOrDefault(q => q.Quilt == quilt && !q.isDeleted);
                                            var order = location?.Order;
                                            if (order == null)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is not mapped to any order.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            var customer = order.Customer;
                                            //var customer = _dbContext.Customers.FirstOrDefault(c => c.Id == order.CustomerId && !c.isDeleted);
                                            if (customer == null)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is not mapped to any customer.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            data.OrderId = order.Id;
                                            data.CustomerId = order.CustomerId;
                                            data.CustomerName = customer.Name;
                                            data.OrderNumber = order.OrderNumber;
                                            data.OrderStatusId = order.OrderStatusId;
                                            data.OrderStatus = order.OrderStatus?.Status;
                                            if (previousCustomerId != order.CustomerId && previousCustomerId != -1)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' can't be received for this customer at this time due to belonging to a different customer.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            if (previousOrderId != order.Id && previousOrderId != -1)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is not mapped to the same order.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            previousCustomerId = order.CustomerId;
                                            previousOrderId = order.Id;
                                        }
                                        quiltPalletDetails.Add(data);

                                    }
                                    else
                                    {
                                        _baseViewModel.ChangeState($"Serial Number '{serialNumber}' belongs to a pallet.", HttpStatusCode.BadRequest);
                                        return false;
                                    }
                                }
                                else
                                {
                                    _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is invalid.", HttpStatusCode.BadRequest);
                                    return false;
                                }
                            }
                        }
                        else
                        {
                            foreach (var serialNumber in parameters.SerialNumbers)
                            {
                                var quilt = quilts.FirstOrDefault(q => q.SerialNumber == serialNumber.Trim());
                                if (quilt == null)
                                {
                                    var pallet = pallets.FirstOrDefault(q => q.SerialNumber.Equals(serialNumber.Trim()));
                                    if (pallet == null)
                                    {
                                        _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is invalid.", HttpStatusCode.BadRequest);
                                        return false;
                                    }
                                    else
                                    {
                                        var data = new QuiltPalletViewModel
                                        {
                                            Id = pallet.Id,
                                            SerialNumber = pallet.SerialNumber,
                                            StatusId = pallet.PalletStatus?.Id,
                                            Status = pallet.PalletStatus?.Status,
                                            //AssignedToCustomer = !pallet.Quilts.Any(m=>m.AssignedToCustomer ?? false),
                                            Quilts = _mapper.Map<List<QuiltViewModel>>(pallet.Quilts),
                                            TotalQuilts = (pallet.IsMockPallet == true) ? pallet.TotalQuilts : pallet.Quilts.Count()
                                        };
                                        var mapping = palletMappings.FirstOrDefault(m => m.Pallet.Id == pallet.Id);
                                        QuiltStatus? mappingStatus=null;
                                        if (mapping != null)
                                        {
                                            mappingStatus = quiltStatuses.FirstOrDefault(m => m.Id == mapping.PalletStatusId);
                                        }
                                        if (pallet.IsMockPallet == true)
                                        {
                                            data.IsMockPallet = true;

                                            if (mapping != null)
                                            {
                                                data.CustomerId = mapping.CompanyId;
                                                data.CustGroupId = mapping.CustomerGroupId;
                                            }
                                            else
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is a Invalid mock pallet.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            quiltPalletDetails.Add(data);
                                            if (parameters.SerialNumbers.Length > 1)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is a mock pallet. Receive it individually.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            else
                                                continue;
                                        }
                                        var quiltsInPallet = data.Quilts;
                                        foreach (var quiltInPallet in quiltsInPallet)
                                        {
                                            if (mappingStatus != null)
                                            {
                                                quiltInPallet.QuiltStatusId = mappingStatus.Id;
                                                quiltInPallet.QuiltStatus = mappingStatus.Status;
                                            }
                                            if (parameters.customerDetailsRequired)
                                            {
                                                var quiltLocation = currentQuiltLocations.FirstOrDefault(q => q.QuiltId == quiltInPallet.Id && !q.isDeleted);
                                                if (quiltLocation == null)
                                                {
                                                    break;
                                                }
                                                var order = quiltLocation?.Order;
                                                if (order == null)
                                                {
                                                    _baseViewModel.ChangeState($"Serial Number '{serialNumber}' has the quilt '{quiltInPallet.SerialNumber}' which is not mapped to any order.", HttpStatusCode.BadRequest);
                                                    return false;
                                                }
                                                //var customer = _dbContext.Customers.FirstOrDefault(c => c.Id == order.CustomerId && !c.isDeleted);
                                                var customer = order.Customer;
                                                if (customer == null)
                                                {
                                                    _baseViewModel.ChangeState($"Serial Number '{serialNumber}' has the quilt '{quiltInPallet.SerialNumber}' which is not mapped to any order.", HttpStatusCode.BadRequest);
                                                    return false;
                                                }
                                                data.OrderId = order.Id;
                                                data.CustomerId = order.CustomerId;
                                                data.CustomerName = customer.Name;
                                                data.OrderNumber = order.OrderNumber;
                                                data.OrderStatusId = order.OrderStatusId;
                                                data.OrderStatus = order.OrderStatus?.Status;
                                                if (previousCustomerId != order.CustomerId && previousCustomerId != -1)
                                                {
                                                    _baseViewModel.ChangeState($"Serial Number '{serialNumber}' has the quilt '{quiltInPallet.SerialNumber}' which is not mapped to same customer in the quilts list.", HttpStatusCode.BadRequest);
                                                    return false;
                                                }
                                                if (previousOrderId != order.Id && previousOrderId != -1)
                                                {
                                                    _baseViewModel.ChangeState($"Serial Number '{serialNumber}' has the quilt '{quiltInPallet.SerialNumber}' which is not mapped to same order in the quilts list.", HttpStatusCode.BadRequest);
                                                    return false;
                                                }
                                                previousCustomerId = order.CustomerId;
                                                previousOrderId = order.Id;
                                            }
                                        }
                                        //data.Quilts= quiltsInPallet;
                                        quiltPalletDetails.Add(data);
                                    }
                                }
                                else
                                {
                                    if (quilt.PalletId.HasValue && parameters.individualQuiltPallets)
                                    {
                                        _baseViewModel.ChangeState($"Serial Number '{serialNumber}' belongs to a pallet.", HttpStatusCode.BadRequest);
                                        return false;
                                        //    var pallet = await _dbContext.Pallets.FirstOrDefaultAsync(q => q.Id.Equals(quilt.PalletId.Value));
                                        //    if (pallet == null)
                                        //    {
                                        //        var data = new QuiltPalletViewModel()
                                        //        {
                                        //            Id = quilt.Id,
                                        //            SerialNumber = quilt.SerialNumber,
                                        //            Quilts = null,
                                        //            StatusId = quilt.QuiltStatusId,
                                        //            Status = quilt.QuiltStatus?.Status,
                                        //            TypeId = quilt.QuiltTypeId,
                                        //            Type = quilt.QuiltType?.Type
                                        //        };
                                        //        quiltPalletDetails.Add(data);
                                        //    }
                                        //    else
                                        //    {
                                        //        var data = new QuiltPalletViewModel()
                                        //        {
                                        //            Id = pallet.Id,
                                        //            SerialNumber = pallet.SerialNumber,
                                        //            StatusId = pallet.PalletStatus?.Id,
                                        //            Status = pallet.PalletStatus?.Status,
                                        //            Quilts = _mapper.Map<List<QuiltViewModel>>(pallet.Quilts)
                                        //        };
                                        //        quiltPalletDetails.Add(data);
                                        //    }
                                    }
                                    else
                                    {
                                        var location = currentQuiltLocations.FirstOrDefault(m => m.QuiltId == quilt.Id && m.Active && !m.isDeleted);
                                        var data = new QuiltPalletViewModel
                                        {
                                            Id = quilt.Id,
                                            SerialNumber = quilt.SerialNumber,
                                            Quilts = null,
                                            StatusId = location != null ? location.QuiltStatusId : quilt.QuiltStatusId,
                                            Status = location != null ? location.QuiltStatus?.Status : quilt.QuiltStatus?.Status,
                                            TypeId = quilt.QuiltTypeId,
                                            Type = quilt.QuiltType?.Type,
                                            MasterQuiltTypeId = quilt.QuiltType?.MasterQuiltType?.Id,
                                            LocationId = location?.LocationId,
                                            AssignedToCustomer = quilt.AssignedToCustomer ?? false
                                        };
                                        if (parameters.customerDetailsRequired && location != null)
                                        {
                                            //var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt == quilt && q.Active && !q.isDeleted);
                                            var order = location?.Order;
                                            if (order == null)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is not mapped to any order.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            //var customer = _dbContext.Customers.FirstOrDefault(c => c.Id == order.CustomerId && !c.isDeleted);
                                            var customer = order.Customer;
                                            if (customer == null)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is not mapped to any customer.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            data.OrderId = order.Id;
                                            data.CustomerId = order.CustomerId;
                                            data.CustomerName = customer.Name;
                                            data.OrderNumber = order.OrderNumber;
                                            data.OrderStatusId = order.OrderStatusId;
                                            data.OrderStatus = order.OrderStatus?.Status;
                                            if (previousCustomerId != order.CustomerId && previousCustomerId != -1)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' can't be received for this customer at this time due to belonging to a different customer.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            if (previousOrderId != order.Id && previousOrderId != -1)
                                            {
                                                _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is not mapped to the same order.", HttpStatusCode.BadRequest);
                                                return false;
                                            }
                                            previousCustomerId = order.CustomerId;
                                            previousOrderId = order.Id;
                                        }
                                        quiltPalletDetails.Add(data);
                                    }

                                }
                            }
                        }
                        _baseViewModel.ChangeState("Success", HttpStatusCode.OK, 0, quiltPalletDetails);
                        return true;
                    }
                    else
                    {
                        _baseViewModel.ChangeState("Invalid serialNumber", HttpStatusCode.BadRequest);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }
        public async Task<IEnumerable<QuiltPalletViewModel>> GetDetailsByOrderNumberAsync(string orderNumber, bool showAll)
        {
            try
            {
                IList<QuiltPalletViewModel> palletquiltViewModels = new List<QuiltPalletViewModel>();

                if (orderNumber == null)
                {
                    _baseViewModel.ChangeState($"Please enter valid order number", HttpStatusCode.BadRequest);
                    return null;
                }
                else
                {
                    // foreach (var o in orderNumber)
                    // {
                    var order = _dbContext.Orders.FirstOrDefault(o => o.OrderNumber == orderNumber && !o.isDeleted && o.Active);
                    if (order != null)
                    {
                        List<int> custIds = new List<int> { order.CustomerId };
                        if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                        {
                            return null;
                        }
                    }
                    if (await _dbContext.PalletMappings.AnyAsync(p => p.Order.OrderNumber == orderNumber && !p.isDeleted))
                    {
                        var pallets = await _dbContext.PalletMappings.Where(p => p.Order.OrderNumber.ToLower() == orderNumber.ToLower() && !p.isDeleted && (showAll ? (p.Pallet.PalletStatus.Id == (int)InventoryStatusEnum.ReadyToShip || p.Pallet.PalletStatus.Id == (int)InventoryStatusEnum.Shipped || p.Pallet.PalletStatus.Id == (int)InventoryStatusEnum.Received) : p.Pallet.PalletStatus.Id == (int)InventoryStatusEnum.ReadyToShip)).ToListAsync();

                        foreach (var pallet in pallets)
                        {
                            var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == pallet.Order.CustomerId);
                            QuiltPalletViewModel model = new();
                            IEnumerable<QuiltViewModel> quiltDetails = new List<QuiltViewModel>();
                            model.SerialNumber = pallet.Pallet.SerialNumber;
                            model.OrderNumber = orderNumber;
                            model.TypeId = pallet.Order.OrderType.Id;
                            model.Type = pallet.Order.OrderType.Type;
                            model.StatusId = pallet.Pallet.PalletStatus.Id;
                            model.Status = pallet.Pallet.PalletStatus.Status;
                            model.OrderStatus = pallet.Order.OrderStatus.Status;
                            model.CustomerId = customer.Id;
                            model.CustomerName = customer.Name;
                            model.OrderId = pallet.Order.Id;
                            model.MasterQuiltTypeId = null;
                            model.Quilts = _mapper.Map<List<QuiltViewModel>>(pallet.Pallet.Quilts);
                            model.TotalQuilts = pallet.Pallet.TotalQuilts;
                            palletquiltViewModels.Add(model);

                        }
                        //_baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                        //return palletquiltViewModels;
                    }

                    if (await _dbContext.QuiltMappings.AnyAsync(q => q.Order.OrderNumber == orderNumber && !q.isDeleted && (showAll ? (q.QuiltStatusId == (int)InventoryStatusEnum.ReadyToShip || q.QuiltStatusId == (int)InventoryStatusEnum.Shipped || q.QuiltStatusId == (int)InventoryStatusEnum.Received) : q.QuiltStatusId == (int)InventoryStatusEnum.ReadyToShip) && q.Active))
                    {
                        var quilts = _dbContext.QuiltMappings.Where(q => q.Order.OrderNumber == orderNumber.ToLower() && !q.isDeleted && (showAll ? (q.QuiltStatusId == (int)InventoryStatusEnum.ReadyToShip || q.QuiltStatusId == (int)InventoryStatusEnum.Shipped || q.QuiltStatusId == (int)InventoryStatusEnum.Received) : q.QuiltStatusId == (int)InventoryStatusEnum.ReadyToShip) && q.Active).ToList();

                        foreach (var quilt in quilts)
                        {
                            QuiltPalletViewModel model = new();
                            var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == quilt.Order.CustomerId);
                            model.SerialNumber = quilt.Quilt.SerialNumber;
                            model.TypeId = quilt.Order.OrderType.Id;
                            model.Type = quilt.Order.OrderType.Type;
                            model.StatusId = quilt.QuiltStatusId;
                            model.Status = _dbContext.QuiltStatuses.FirstOrDefault(o => o.Id == quilt.QuiltStatusId).Status;
                            model.OrderNumber = orderNumber;
                            model.OrderStatus = quilt.Order.OrderStatus.Status;
                            model.CustomerId = customer.Id;
                            model.CustomerName = customer.Name;
                            model.OrderId = quilt.Order.Id;
                            model.Quilts = null;
                            model.MasterQuiltTypeId = quilt.Quilt.QuiltType.MasterQuiltTypeId;
                            model.TotalQuilts = 0;
                            palletquiltViewModels.Add(model);
                        }
                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                        return palletquiltViewModels;
                    }
                }
                //if (palletquiltViewModels != null && palletquiltViewModels.Count > 0)
                //{
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return palletquiltViewModels;
                //}
                //else
                //{
                //    _baseViewModel.ChangeState($"No quilt or pallet found with order number {orderNumber}.", HttpStatusCode.BadRequest);
                //    return null;
                //}
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<ReconciledQuiltsViewModel> GetReconciledQuiltsList(int orderId)
        {
            try
            {
                var order = _dbContext.Orders.FirstOrDefault(o => o.Id == orderId && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState($"Invalid Order", HttpStatusCode.BadRequest);
                    return null;
                }
                var customer = _dbContext.Customers.FirstOrDefault(c => c.Id == order.CustomerId && !c.isDeleted);
                if (customer == null)
                {
                    _baseViewModel.ChangeState($"Invalid Customer", HttpStatusCode.BadRequest);
                    return null;
                }
                List<int> custIds = new List<int> { customer.Id };
                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                {
                    return null;
                }
                ReconciledQuiltsViewModel reconciledQuiltInfo = new ReconciledQuiltsViewModel();
                reconciledQuiltInfo.OrderNumber = order.OrderNumber;
                reconciledQuiltInfo.CustomerNumber = customer.CustomerNumber;
                List<ReconciledQuiltsListViewModel> reconciledQuilts = new List<ReconciledQuiltsListViewModel>();
                var quilts = _dbContext.QuiltMappings.Where(q => q.Order.Id == orderId && (q.QuiltStatusId == 1 || q.QuiltStatusId == 2) && !q.isDeleted && q.Active).ToList();
                foreach (var quilt in quilts)
                {
                    ReconciledQuiltsListViewModel reconciledQuiltsListViewModel = new ReconciledQuiltsListViewModel();
                    reconciledQuiltsListViewModel.QuiltId = quilt.Quilt.Id;
                    reconciledQuiltsListViewModel.QuiltSerialNumber = quilt.Quilt.SerialNumber;
                    if (quilt.Quilt.QuiltStatus.Id == 1 || quilt.Quilt.QuiltStatus.Id == 2)
                    {
                        reconciledQuiltsListViewModel.QuiltStatusId = 11;
                        reconciledQuiltsListViewModel.QuiltStatus = "Active";
                    }
                    else if (quilt.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Lost || quilt.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Damaged || quilt.Quilt.QuiltStatusId == (int)InventoryStatusEnum.InActive || quilt.Quilt.QuiltStatusId == (int)InventoryStatusEnum.Retired)
                    {
                        reconciledQuiltsListViewModel.QuiltStatusId = quilt.Quilt.QuiltStatus.Id;
                        reconciledQuiltsListViewModel.QuiltStatus = quilt.Quilt.QuiltStatus.Status;
                    }
                    reconciledQuiltsListViewModel.Notes = quilt.Quilt.Notes;
                    if (reconciledQuiltsListViewModel.QuiltStatusId == (int)InventoryStatusEnum.Active || reconciledQuiltsListViewModel.QuiltStatusId == (int)InventoryStatusEnum.Lost || reconciledQuiltsListViewModel.QuiltStatusId == (int)InventoryStatusEnum.Damaged || reconciledQuiltsListViewModel.QuiltStatusId == (int)InventoryStatusEnum.InActive || reconciledQuiltsListViewModel.QuiltStatusId == (int)InventoryStatusEnum.Retired)
                    {
                        reconciledQuilts.Add(reconciledQuiltsListViewModel);
                    }
                }
                reconciledQuiltInfo.ReconciledQuilts = reconciledQuilts;
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return reconciledQuiltInfo;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> ReconcileQuilts(List<ReconciledQuiltsListViewModel> quiltsList)
        {
            try
            {
                List<string> toEmails = new List<string>();
                string quiltSerialNumbers = "";
                foreach (var quilt in quiltsList)
                {
                    var reconciledQuilt = _dbContext.Quilts.FirstOrDefault(q => q.Id == quilt.QuiltId && !q.isDeleted);
                    if (reconciledQuilt == null)
                    {
                        _baseViewModel.ChangeState($"Invalid Quilt", HttpStatusCode.BadRequest);
                        return false;
                    }
                    // reconciledQuilt.QuiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == reconciledQuilt.QuiltStatusId);
                    // reconciledQuilt.QuiltStatusId = quilt.QuiltStatusId;
                    if ((reconciledQuilt?.QuiltStatus?.Status == QuiltStatus.Shipped || reconciledQuilt?.QuiltStatus?.Status == QuiltStatus.Received) && (quilt.QuiltStatusId != 11))
                    {
                        reconciledQuilt.QuiltStatusId = quilt.QuiltStatusId;
                        reconciledQuilt.QuiltStatus = await _dbContext.QuiltStatuses.FirstOrDefaultAsync(s => s.Id == quilt.QuiltStatusId);
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = reconciledQuilt.Id, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{quilt.QuiltStatusId}" });
                        reconciledQuilt.AssignedToCustomer = false;
                        var quiltMapping = _dbContext.QuiltMappings.FirstOrDefault(q => q.Quilt.Id == quilt.QuiltId && q.isDeleted == false && q.Active == true);
                        if (quiltMapping == null)
                        {
                            _baseViewModel.ChangeState("Cannot change the status", HttpStatusCode.BadRequest);
                            return false;
                        }
                        var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.Id == quilt.QuiltId && q.isDeleted == false && q.Active == true);
                        if (quiltLocation == null)
                        {
                            _baseViewModel.ChangeState("Cannot change the status", HttpStatusCode.BadRequest);
                            return false;
                        }
                        quiltMapping.Active = false;
                        quiltLocation.Active = false;
                        var shipmentDetail = _dbContext.ShipmentDetails.FirstOrDefault(s => s.ShipmentId == quiltLocation.ShipmentId && s.Quilt.Id == quilt.QuiltId && (s.QuiltStatusId == 2 || s.QuiltStatusId == 1));
                        if (shipmentDetail != null)
                        {
                            shipmentDetail.QuiltStatusId = quilt.QuiltStatusId;
                        }
                        if (quiltLocation.QuiltStatusId == 1)
                        {
                            var location = quiltLocation?.CurrentLocation;
                            if (quiltLocation?.Order?.OrderType?.Id == 1)
                            {
                                if (location != null)
                                {
                                    if (location.LeasedInventoryScanned == null || location.LeasedInventoryScanned <= 0)
                                    {
                                        location.LeasedInventoryScanned = 0;
                                    }
                                    else
                                    {
                                        location.LeasedInventoryScanned--;
                                    }
                                }
                            }
                            else if (quiltLocation?.Order?.OrderType?.Id == 2)
                            {
                                if (location != null)
                                {
                                    if (location.PurchasedInventoryScanned == null || location.PurchasedInventoryScanned <= 0)
                                    {
                                        location.PurchasedInventoryScanned = 0;
                                    }
                                    else
                                    {
                                        location.PurchasedInventoryScanned--;
                                    }
                                }
                            }
                        }
                        reconciledQuilt.Notes = quilt.Notes;
                        var pallet = reconciledQuilt.Pallet;
                        if (pallet != null)
                        {
                            pallet.Quilts.Remove(reconciledQuilt);
                            pallet.TotalQuilts--;
                            if (pallet.TotalQuilts == 0)
                            {
                                //_dbContext.Pallets.Remove(pallet);
                                pallet.isDeleted = true;
                                pallet.Active = false;
                            }
                        }
                        quiltSerialNumbers = quiltSerialNumbers + reconciledQuilt.SerialNumber + "; ";
                    }
                    else if (reconciledQuilt?.QuiltStatus?.Status != QuiltStatus.Shipped && reconciledQuilt?.QuiltStatus?.Status != QuiltStatus.Received && (quilt.QuiltStatusId == 11))
                    {
                        var quiltMapping = _dbContext.QuiltMappings.FirstOrDefault(q => q.Quilt.Id == quilt.QuiltId);
                        if (quiltMapping == null)
                        {
                            _baseViewModel.ChangeState("Cannot change the status", HttpStatusCode.BadRequest);
                            return false;
                        }
                        var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.Quilt.Id == quilt.QuiltId);
                        if (quiltLocation == null)
                        {
                            _baseViewModel.ChangeState("Cannot change the status", HttpStatusCode.BadRequest);
                            return false;
                        }
                        quiltMapping.Active = true;
                        quiltLocation.Active = true;
                        var shipmentDetail = _dbContext.ShipmentDetails.FirstOrDefault(s => s.ShipmentId == quiltLocation.ShipmentId && s.Quilt.Id == quilt.QuiltId && s.QuiltStatusId == reconciledQuilt.QuiltStatusId);
                        if (shipmentDetail != null)
                        {
                            shipmentDetail.QuiltStatusId = quiltLocation.QuiltStatusId;
                        }
                        if (quiltLocation.QuiltStatusId == 1)
                        {
                            var location = quiltLocation?.CurrentLocation;
                            if (quiltLocation?.Order?.OrderType?.Id == 1)
                            {
                                if (location != null)
                                {
                                    if (location.LeasedInventoryScanned == null || location.LeasedInventoryScanned <= 0)
                                    {
                                        location.LeasedInventoryScanned = 1;
                                    }
                                    else
                                    {
                                        location.LeasedInventoryScanned++;
                                    }
                                }
                            }
                            else if (quiltLocation?.Order?.OrderType?.Id == 2)
                            {
                                if (location != null)
                                {
                                    if (location.PurchasedInventoryScanned == null || location.PurchasedInventoryScanned <= 0)
                                    {
                                        location.PurchasedInventoryScanned = 1;
                                    }
                                    else
                                    {
                                        location.PurchasedInventoryScanned++;
                                    }
                                }
                            }
                        }
                        reconciledQuilt.QuiltStatusId = quiltMapping.QuiltStatusId;
                        reconciledQuilt.QuiltStatus = await _dbContext.QuiltStatuses.FirstOrDefaultAsync(s => s.Id == quiltMapping.QuiltStatusId);
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = reconciledQuilt.Id, QuiltStatusId = quiltMapping.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{quiltMapping.QuiltStatusId}" });

                        reconciledQuilt.Notes = quilt.Notes;
                    }
                    else if ((reconciledQuilt?.QuiltStatus?.Status == QuiltStatus.Shipped || reconciledQuilt?.QuiltStatus?.Status == QuiltStatus.Received) && (quilt.QuiltStatusId == 11))
                    {
                        reconciledQuilt.Notes = quilt.Notes;
                    }
                    else
                    {
                        reconciledQuilt.QuiltStatusId = quilt.QuiltStatusId;
                        reconciledQuilt.QuiltStatus = await _dbContext.QuiltStatuses.FirstOrDefaultAsync(s => s.Id == quilt.QuiltStatusId);
                        var quiltMapping = _dbContext.QuiltMappings.FirstOrDefault(q => q.QuiltId == quilt.QuiltId && q.isDeleted == false && q.Active == true);
                        if (quiltMapping == null)
                        {
                            _baseViewModel.ChangeState("Cannot change the status", HttpStatusCode.BadRequest);
                            return false;
                        }
                        var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.QuiltId == quilt.QuiltId && q.isDeleted == false && q.Active == true);
                        if (quiltLocation == null)
                        {
                            _baseViewModel.ChangeState("Cannot change the status", HttpStatusCode.BadRequest);
                            return false;
                        }
                        quiltMapping.Active = false;
                        quiltLocation.Active = false;
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = reconciledQuilt.Id, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, Reference = $"{quilt.QuiltStatusId}" });
                        reconciledQuilt.Notes = quilt.Notes;
                    }
                    _dbContext.QuiltHistory.Add(new QuiltHistory() { QuiltId = reconciledQuilt.Id, QuiltStatusId = quilt.QuiltStatusId, QuiltActionId = (int)QuiltActionEnum.ReconciledToStatus, Reference = $"{quilt.QuiltStatusId}" });
                    _dbContext.SaveChanges();
                }
                if (!string.IsNullOrEmpty(quiltSerialNumbers))
                {
                    var distributionList = _dbContext.DistributionList.Where(d => d.EmailScenarioId == 1 && !d.isDeleted).ToList();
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
                    if (toEmails.Count() > 0)
                    {
                        var requestMail = new GroupMailRequest()
                        {
                            ToEmails = toEmails,
                            Subject = "Reconcile Quilts Update"
                        };
                        using var streamReader = new StreamReader("Templates/ReconciledQuiltsEmail.html");
                        var mailContent = await streamReader.ReadToEndAsync();
                        mailContent = mailContent.Replace("@@QuiltSerialNumbers@@", quiltSerialNumbers);
                        await _mailService.SendGroupEmailAsync(requestMail, mailContent);
                    }
                }
                _baseViewModel.ChangeState("Quilts Reconciled Successfully.", HttpStatusCode.OK);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        public async Task<QuiltLookUpViewModel> GetQuiltLookUpAsync(string serialNumber, string? role, int userId)
        {
            try
            {
                var quiltModel = new QuiltLookUpViewModel();
                var quilt = await _dbContext.Quilts.FirstOrDefaultAsync(u => u.SerialNumber == serialNumber);
                if (quilt == null)
                {
                    _baseViewModel.ChangeState("Invalid Serial Number. Please enter a valid quilt serial number.", HttpStatusCode.NotFound);
                    return quiltModel;
                }
                var transferOrder = _dbContext.Orders.FirstOrDefault(o => o.Id == (quilt.TransferOrderId ?? 0));
                if (quilt != null)
                {
                    var quiltLocation = await _dbContext.QuiltLocations.OrderByDescending(m => m.Id).FirstOrDefaultAsync(c => c.Quilt.SerialNumber == serialNumber && c.Active && !c.isDeleted);
                    if (quiltLocation != null)
                    {
                        quiltModel.QuiltSerialNumber = serialNumber;
                        quiltModel.QuiltType = quiltLocation?.Quilt?.QuiltType?.Type;
                        quiltModel.PalletSerialNumber = quiltLocation?.Quilt?.Pallet?.SerialNumber;
                        var quiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == quiltLocation.QuiltStatusId);
                        quiltModel.QuiltStatus = quiltStatus?.Status;
                        quiltModel.RetiredStatus = quiltStatus?.Id == (int)InventoryStatusEnum.Retired ? quiltLocation?.Quilt?.RetiredStatus?.Status ?? "" : "";
                        Location origin = null;
                        Location destination = null;
                        var shipment = await _dbContext.Shipments.FirstOrDefaultAsync(s => s.Id == quiltLocation.ShipmentId);
                        if (shipment != null)
                        {
                            origin = _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.SourceId && !l.isDeleted);
                            destination = _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.DestinationId && !l.isDeleted);
                        }
                        if (quiltLocation?.QuiltStatusId == 2)
                        {
                            quiltModel.CurrentLocation = null;
                            quiltModel.Origin = (origin != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(origin.NickName) ? origin.NickName : origin.Name : "";
                            quiltModel.Destination = (destination != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(destination.NickName) ? destination.NickName : destination.Name : "";
                            quiltModel.LastKnownLocation = quiltModel.Origin;
                        }
                        else if (quiltLocation?.QuiltStatusId == 3)
                        {
                            quiltModel.CurrentLocation = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(quiltLocation?.CurrentLocation?.NickName) ? quiltLocation?.CurrentLocation?.NickName : quiltLocation?.CurrentLocation?.Name ?? "";
                            quiltModel.Origin = quiltModel.CurrentLocation;
                            quiltModel.Destination = null;
                            quiltModel.LastKnownLocation = null;
                        }
                        //if (quiltLocation?.QuiltStatusId == 1 || quiltLocation?.QuiltStatusId == 12 || quiltLocation?.QuiltStatusId == 7)
                        else
                        {
                            quiltModel.CurrentLocation = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(quiltLocation?.CurrentLocation?.NickName) ? quiltLocation?.CurrentLocation?.NickName : quiltLocation?.CurrentLocation?.Name;
                            quiltModel.LastKnownLocation = (origin != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(origin.NickName) ? origin.NickName : origin.Name : "";
                            quiltModel.Origin = null;
                            quiltModel.Destination = null;
                        }
                        if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager || role == UserRole.CustomerUser) && quiltLocation?.Order != null && quiltLocation.Order.OrderTypeId == (int)OrderTypeEnum.Leased)
                        {
                            quiltModel.OrderNickName = quiltLocation.Order.OrderNickName != null ? quiltLocation.Order.OrderNickName.NickName : quiltLocation.Order.OrderNumber;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
                        {
                            var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                            var quiltLocationForMasterAdmin = await _dbContext.QuiltLocations.OrderByDescending(m => m.Id).FirstOrDefaultAsync(c => c.Quilt.SerialNumber == serialNumber && !c.isDeleted);
                            var shipmentForMasterAdmin = (quiltLocationForMasterAdmin != null) ? _dbContext.Shipments.Where(s => s.Id == quiltLocationForMasterAdmin.ShipmentId).FirstOrDefault() : null;

                            var shipmentDetail = _dbContext.ShipmentDetails.Where(s => s.Quilt.Id == quilt.Id && s.QuiltStatusId==(int)InventoryStatusEnum.Shipped).OrderByDescending(s => s.Id).FirstOrDefault();
                            var shipment = _dbContext.Shipments.Where(s => s.Id == (shipmentDetail != null ? shipmentDetail.ShipmentId : 0) && s.ShipmentTypeId == (int)ShipmentTypeEnum.InternalTransfer).FirstOrDefault();

                            if (quilt.Location == null)
                            {
                                if (shipment != null)
                                {
                                    quiltModel.QuiltStatus = ((InventoryStatusEnum)shipmentDetail.QuiltStatusId).ToString();
                                }
                                if ((role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser) && shipment?.SourceId != userMapping?.LocationId && shipment?.DestinationId != userMapping?.LocationId)
                                {
                                    _baseViewModel.ChangeState("Invalid Serial Number. Please enter a valid quilt serial number.", HttpStatusCode.NotFound);
                                    return quiltModel;
                                }
                                var location = (shipmentDetail != null) ? (shipmentDetail.QuiltStatusId != (int)InventoryStatusEnum.Shipped ? _dbContext.Locations.FirstOrDefault(c => shipment  != null && c.Id == shipment.SourceId && !c.isDeleted) : null) : _dbContext.Locations.FirstOrDefault(c => quilt != null && c.Id == quilt.LocationId && !c.isDeleted);
                                quiltModel.CurrentLocation = (location != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(location.NickName) ? location.NickName : location.Name : "";
                            }
                            else
                            {
                                if ((role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser) && quilt.LocationId != userMapping?.LocationId)
                                {
                                    _baseViewModel.ChangeState("This quilt doesn't belong to your location.", HttpStatusCode.NotFound);
                                    return quiltModel;
                                }
                                quiltModel.CurrentLocation = (quilt?.QuiltStatus?.Id != 10) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(quilt.Location.NickName) ? quilt.Location.NickName : quilt.Location.Name ?? "" : null;
                            }

                            quiltModel.QuiltSerialNumber = serialNumber;
                            quiltModel.QuiltType = quilt?.QuiltType?.Type;
                            quiltModel.PalletSerialNumber = quilt?.Pallet?.SerialNumber;
                            quiltModel.QuiltStatus = quiltModel.QuiltStatus == null ? quilt?.QuiltStatus?.Status : quiltModel.QuiltStatus;
                            var origin = (shipment != null) ? _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.SourceId) : null;
                            var destination = (shipment != null) ? _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.DestinationId) : null;
                            quiltModel.Origin = (origin != null) ? origin.Name : "";
                            quiltModel.Destination = (destination != null) ? destination.Name : "";
                            if (quilt?.QuiltStatus?.Id >= 4 && quilt?.QuiltStatus?.Id <= 7)
                            {
                                if (shipmentForMasterAdmin != null)
                                {
                                    var lastKnownLocation = _dbContext.Locations.FirstOrDefault(c => c.Id == shipmentForMasterAdmin.SourceId && !c.isDeleted);
                                    quiltModel.LastKnownLocation = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(lastKnownLocation.NickName) ? lastKnownLocation.NickName : lastKnownLocation.Name;
                                }
                                else
                                {
                                    var lastKnownLocation = (shipment != null) ? _dbContext.Locations.FirstOrDefault(c => c.Id == shipment.SourceId && !c.isDeleted) : null;
                                    quiltModel.LastKnownLocation = shipment != null ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty((lastKnownLocation != null) ? lastKnownLocation.NickName : "") ? lastKnownLocation.NickName : (lastKnownLocation != null) ? lastKnownLocation.Name : "" : quiltModel.CurrentLocation;
                                }
                            }
                            else
                            {
                                if (quiltLocationForMasterAdmin != null && quiltLocationForMasterAdmin.CurrentLocation != null)
                                {
                                    quiltModel.LastKnownLocation = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(quiltLocationForMasterAdmin.CurrentLocation.NickName) ? quiltLocationForMasterAdmin.CurrentLocation.NickName : quiltLocationForMasterAdmin.CurrentLocation.Name;
                                    if (quilt?.QuiltStatusId == (int)InventoryStatusEnum.InActive)
                                    {
                                        quiltModel.CurrentLocation = quiltModel.LastKnownLocation;
                                    }
                                }

                            }
                            quiltModel.RetiredStatus = quilt?.QuiltStatusId == (int)InventoryStatusEnum.Retired ? quilt?.RetiredStatus?.Status ?? "" : "";
                            quiltModel.Counter = quilt?.Counter ?? 0;
                            quiltModel.IsConsigned = quilt?.IsConsigned ?? false;
                            quiltModel.IsUsed = quilt?.IsUsed ?? false;
                            if (transferOrder != null)
                            {
                                quiltModel.TransferOrderNumber = transferOrder.OrderNumber;
                            }
                            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                            return quiltModel;
                        }
                        else if (!string.IsNullOrEmpty(role) && role == UserRole.CustomerAdmin && quilt.IsPrivate && quilt.Customer != null && quilt.Customer.SpecialCustomer)
                        {
                            var quiltLocationForSpecialCustomer = await _dbContext.QuiltLocations.OrderByDescending(m => m.Id).FirstOrDefaultAsync(c => c.Quilt.SerialNumber == serialNumber);
                            if (quiltLocationForSpecialCustomer != null)
                            {
                                quiltModel.QuiltSerialNumber = serialNumber;
                                quiltModel.QuiltType = quiltLocationForSpecialCustomer?.Quilt?.QuiltType?.Type;
                                quiltModel.PalletSerialNumber = quiltLocationForSpecialCustomer?.Quilt?.Pallet?.SerialNumber;
                                var quiltStatus = _dbContext.QuiltStatuses.FirstOrDefault(q => q.Id == quiltLocationForSpecialCustomer.QuiltStatusId);
                                quiltModel.QuiltStatus = quiltStatus?.Status;
                                quiltModel.RetiredStatus = quiltStatus?.Id == (int)InventoryStatusEnum.Retired ? quiltLocationForSpecialCustomer?.Quilt?.RetiredStatus?.Status ?? "" : "";
                                Location origin = null;
                                Location destination = null;
                                var shipment = await _dbContext.Shipments.FirstOrDefaultAsync(s => s.Id == quiltLocationForSpecialCustomer.ShipmentId);
                                if (shipment != null)
                                {
                                    origin = _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.SourceId && !l.isDeleted);
                                    destination = _dbContext.Locations.FirstOrDefault(l => l.Id == shipment.DestinationId && !l.isDeleted);
                                }
                                if (quiltLocationForSpecialCustomer?.QuiltStatusId == 2)
                                {
                                    quiltModel.CurrentLocation = null;
                                    quiltModel.Origin = (origin != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(origin.NickName) ? origin.NickName ?? "" : origin.Name : "";
                                    quiltModel.Destination = (destination != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(destination.NickName) ? destination.NickName : destination.Name : "";
                                    quiltModel.LastKnownLocation = quiltModel.Origin;
                                }
                                else if (quiltLocationForSpecialCustomer?.QuiltStatusId == 3)
                                {
                                    quiltModel.CurrentLocation = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(quiltLocationForSpecialCustomer?.CurrentLocation?.NickName) ? quiltLocationForSpecialCustomer?.CurrentLocation?.NickName : quiltLocationForSpecialCustomer?.CurrentLocation?.Name ?? "";
                                    quiltModel.Origin = quiltModel.CurrentLocation;
                                    quiltModel.Destination = null;
                                    quiltModel.LastKnownLocation = null;
                                }
                                //if (quiltLocation?.QuiltStatusId == 1 || quiltLocation?.QuiltStatusId == 12 || quiltLocation?.QuiltStatusId == 7)
                                else
                                {
                                    quiltModel.CurrentLocation = User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(quiltLocationForSpecialCustomer?.CurrentLocation?.NickName) ? quiltLocationForSpecialCustomer?.CurrentLocation?.NickName : quiltLocationForSpecialCustomer?.CurrentLocation?.Name ?? "";
                                    quiltModel.LastKnownLocation = (origin != null) ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(origin.NickName) ? origin.NickName : origin.Name : "";
                                    quiltModel.Origin = null;
                                    quiltModel.Destination = null;
                                }
                            }
                        }
                        else
                        {
                            _baseViewModel.ChangeState("Either Quilt is not assigned or it is in inspection state.", HttpStatusCode.NotFound);
                            return quiltModel;
                        }
                    }
                }
                else
                {
                    _baseViewModel.ChangeState("Invalid Serial Number. Please enter a valid quilt serial number.", HttpStatusCode.NotFound);
                    return quiltModel;
                }

                quiltModel.Counter = quilt.Counter;
                quiltModel.IsConsigned = quilt.IsConsigned;
                quiltModel.IsUsed = quilt.IsUsed;
                //quiltModel.RetiredStatus = quilt?.QuiltStatusId == (int)InventoryStatusEnum.Retired ? quilt?.RetiredStatus?.Status ?? "" : "";
                if (transferOrder != null)
                {
                    quiltModel.TransferOrderNumber = transferOrder.OrderNumber;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return quiltModel;

            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        //Add new method for palletlookup 
        public async Task<string?> GetQuiltStatusAsync(int quiltId)
        {
            // 1️⃣ PRIMARY SOURCE (EXACT SAME AS QUILT LOOKUP)
            var quiltLocation = await _dbContext.QuiltLocations
                .Include(q => q.Quilt)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(x =>
                    x.QuiltId == quiltId &&
                    x.Active &&
                    !x.isDeleted);

            if (quiltLocation != null)
            {
                var quiltStatus = await _dbContext.QuiltStatuses
                    .FirstOrDefaultAsync(s => s.Id == quiltLocation.QuiltStatusId);

                return quiltStatus?.Status;   // ✅ SAME AS QUILT LOOKUP
            }

            // 2️⃣ MASTER ADMIN FALLBACK (MATCHES QUILT LOOKUP)
            var shipmentDetail = await _dbContext.ShipmentDetails
                .Where(s => s.QuiltId == quiltId)
                .OrderByDescending(s => s.Id)
                .FirstOrDefaultAsync();

            if (shipmentDetail != null)
            {
                return ((InventoryStatusEnum)shipmentDetail.QuiltStatusId).ToString();
            }

            // 3️⃣ FINAL FALLBACK (Quilts table)
            var quilt = await _dbContext.Quilts
                .Include(q => q.QuiltStatus)
                .FirstOrDefaultAsync(q => q.Id == quiltId);

            return quilt?.QuiltStatus?.Status;
        }


        public async Task<IList<QuiltPalletViewModel>> ScanQuiltPalletNumberAsync(string[] serialNumbers, string? orderNumber, string role, int? locationId)
        {
            try
            {
                List<Quilt> quiltModels = new List<Quilt>();
                List<Pallet> palletModels = new List<Pallet>();
                IList<QuiltPalletViewModel> palletquiltViewModels = new List<QuiltPalletViewModel>();
                if (role == "Master Admin" || role == "Warehouse User")
                {
                    if (string.IsNullOrEmpty(orderNumber))
                    {
                        _baseViewModel.ChangeState("Invalid Request", HttpStatusCode.BadRequest);
                        return null;
                    }
                    else
                    {
                        var order = _dbContext.Orders.FirstOrDefault(m => m.OrderNumber == orderNumber);
                        if (order == null)
                        {
                            _baseViewModel.ChangeState("Order Number is Invalid", HttpStatusCode.BadRequest);
                            return null;
                        }
                        List<int> custIds = new List<int> { order.CustomerId };
                        if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                        {
                            return null;
                        }
                        quiltModels = await _dbContext.QuiltMappings.Where(m => m.Order.OrderNumber == orderNumber).Select(m => m.Quilt).Where(q => q.QuiltStatus.Id == 3).ToListAsync();
                        palletModels = await _dbContext.PalletMappings.Where(m => m.Order.OrderNumber == orderNumber).Select(m => m.Pallet).Where(q => q.PalletStatus.Id == 3).ToListAsync();
                    }
                }
                else if (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager || role == UserRole.CustomerUser)
                {
                    if (locationId == null)
                    {
                        _baseViewModel.ChangeState("Invalid Request", HttpStatusCode.BadRequest);
                        return null;
                    }
                    quiltModels = _dbContext.QuiltLocations.Where(m => m.CurrentLocation.Id == locationId && m.QuiltStatusId == 1).Select(m => m.Quilt).ToList();
                    palletModels = await _dbContext.PalletMappings.Where(m => m.LocationId == locationId).Select(m => m.Pallet).Where(q => q.PalletStatus.Id == 1).ToListAsync();
                }
                else
                {
                    _baseViewModel.ChangeState("InValid User Role", HttpStatusCode.BadRequest);
                    return null;
                }
                foreach (string serialNumber in serialNumbers)
                {
                    if (string.IsNullOrEmpty(serialNumber))
                        continue;

                    var quilt = quiltModels.FirstOrDefault(q => !q.isDeleted && q.SerialNumber.ToLower() == serialNumber.ToLower());
                    if (quilt != null)
                    {
                        QuiltPalletViewModel model = new QuiltPalletViewModel();
                        // var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == quilt.Order.CustomerId);
                        model.SerialNumber = quilt.SerialNumber;
                        //model.TypeId = quilt.Order.OrderType.Id;
                        //model.Type = quilt.Order.OrderType.Type;
                        model.StatusId = quilt.QuiltStatus.Id;
                        model.Status = quilt.QuiltStatus.Status;
                        model.PartNumber = quilt.QuiltSeries.InventoryMappings.PartNumber;
                        //model.OrderNumber = orderNumber;
                        // model.OrderStatus = quilt.Order.OrderStatus.Status;
                        //model.CustomerId = customer.Id;
                        //model.CustomerName = customer.Name;
                        //model.OrderId = quilt.Order.Id;
                        //model.Quilts = null;
                        //model.MasterQuiltTypeId = quilt.Quilt.QuiltType.MasterQuiltTypeId;
                        model.TotalQuilts = 0;
                        palletquiltViewModels.Add(model);
                    }
                    else
                    {
                        Pallet? pallet = palletModels.FirstOrDefault(p => !p.isDeleted && p.SerialNumber.ToLower() == serialNumber.ToLower() && p.PalletStatus.Id == 1);
                        if (pallet != null)
                        {
                            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                            QuiltPalletViewModel model = new QuiltPalletViewModel();
                            IEnumerable<QuiltViewModel> quiltDetails = new List<QuiltViewModel>();
                            model.SerialNumber = pallet.SerialNumber;
                            model.OrderNumber = orderNumber;
                            //model.TypeId = pallet.Order.OrderType.Id;
                            //model.Type = pallet.Order.OrderType.Type;
                            model.StatusId = pallet.PalletStatus.Id;
                            model.Status = pallet.PalletStatus.Status;
                            //model.OrderStatus = pallet.Order.OrderStatus.Status;
                            //model.CustomerId = customer.Id;
                            //model.CustomerName = customer.Name;
                            //model.OrderId = pallet.Order.Id;
                            model.MasterQuiltTypeId = null;
                            model.Quilts = _mapper.Map<List<QuiltViewModel>>(pallet.Quilts);
                            model.TotalQuilts = pallet.TotalQuilts;
                            palletquiltViewModels.Add(model);
                        }
                        else
                        {
                            if (role == "Master Admin" || role == "Warehouse User")
                                _baseViewModel.ChangeState($"SerialNumber {serialNumber} either Invalid or does not assigned to customer ", HttpStatusCode.BadRequest);
                            else
                                _baseViewModel.ChangeState($"SerialNumber {serialNumber} either Invalid or does not belongs to your loction.", HttpStatusCode.BadRequest);
                            return null;
                        }
                    }

                }
                return palletquiltViewModels;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<QuiltViewModel> ValidateQuiltbyPartnumber(string partNumber, string quiltSerialNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(partNumber))
                {
                    _baseViewModel.ChangeState($"Invalid Part Number.", HttpStatusCode.Accepted);
                }
                if (string.IsNullOrEmpty(quiltSerialNumber))
                {
                    _baseViewModel.ChangeState($"Invalid Quilt serial number.", HttpStatusCode.Accepted);
                }
                var inventoryMapping = _dbContext.InventoryMappings.FirstOrDefault(m => m.PartNumber == partNumber);
                if (inventoryMapping == null)
                {
                    _baseViewModel.ChangeState($"Invalid Part Number.", HttpStatusCode.Accepted);
                }
                if (!inventoryMapping.MaxQuilts.HasValue)
                {
                    _baseViewModel.ChangeState($"Part Number doesn't have Max quilt quantity.", HttpStatusCode.Accepted);
                    return null;
                }
                var quilt = _dbContext.Quilts.FirstOrDefault(m => m.SerialNumber == quiltSerialNumber);
                if (quilt == null)
                {
                    _baseViewModel.ChangeState($"Invalid Quilt serial number.", HttpStatusCode.Accepted);
                }
                if (quilt.QuiltSeries.InventoryMappings.PartNumber != partNumber)
                {
                    _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} doesn't belong to part number.", HttpStatusCode.Accepted);
                    return null;
                }

                if (quilt.PalletId != null)
                {
                    _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} belongs to another pallet.", HttpStatusCode.Accepted);
                    return null;
                }
                if (quilt.QuiltStatusId != (int)InventoryStatusEnum.OnHand ||
                    (quilt.AssignedToCustomer.HasValue && quilt.AssignedToCustomer.Value))
                {
                    _baseViewModel.ChangeState($"Quilt {quilt.SerialNumber} already assigned to customer.", HttpStatusCode.Accepted);
                    return null;

                }

                //if (quilt.QuiltSeries.InventoryMappings.PartNumber == partNumber && quilt.QuiltStatusId == (int)QuiltPalletStatusEnum.OnHand
                //    && quilt.PalletId == null && quilt.AssignedToCustomer.HasValue && !quilt.AssignedToCustomer.Value)
                //{
                _baseViewModel.ChangeState($"Valid quilt.", HttpStatusCode.OK);
                return _mapper.Map<QuiltViewModel>(quilt);
                //}
                //else
                //{
                //    _baseViewModel.ChangeState($"Invalid Quilt serial number.", HttpStatusCode.BadRequest);
                //}
                //return null;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.Accepted);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<BaseViewModel> GetPartQuiltsAsync(string role, int userId, string? sortBy, string searchBy = "", int pageNumber = 1, int pageSize = 10, bool sortDescendingOrder = false)
        {
            try
            {
                int locationId = 0;
                IQueryable<Quilt> quilts;

                // Determine the location ID based on user role
                if (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser)
                {
                    var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                    var usermapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                    if (usermapping != null) { locationId = (int)(usermapping.LocationId ?? 0); }
                    quilts = _dbContext.Quilts.Where(c => !c.isDeleted &&
                                                          (locationId == 0 || c.LocationId == locationId) &&
                                                          (c.PalletId == null || c.PalletId == 0) &&
                                                          (c.QuiltStatusId > 3 || c.QuiltStatusId == 1) &&
                                                          c.QuiltStatusId != 12 &&
                                                          c.AssignedToCustomer != true &&
                                                          c.LocationId != null);
                }
                else
                {
                    quilts = _dbContext.Quilts.Where(c => !c.isDeleted &&
                                                          (c.PalletId == null || c.PalletId == 0) &&
                                                          c.QuiltStatusId > 3 &&
                                                          c.QuiltStatusId != (int)InventoryStatusEnum.InActive &&
                                                          c.QuiltStatusId != (int)InventoryStatusEnum.Lost &&
                                                          c.QuiltStatusId != (int)InventoryStatusEnum.Retired &&
                                                          c.AssignedToCustomer != true &&
                                                          c.LocationId != null);
                }

                // Apply search filter if provided
                if (!string.IsNullOrEmpty(searchBy))
                {
                    quilts = quilts.Where(q => q.QuiltSeries.InventoryMappings.PartNumber.Contains(searchBy) ||
                                               q.QuiltSeries.InventoryMappings.Description.Contains(searchBy) ||
                                               q.Location.Name.Contains(searchBy));
                }

                // Fetch data from database and switch to client-side evaluation for further processing
                var quiltData = await quilts
                    .Select(q => new
                    {
                        q.QuiltSeries.InventoryMappings.PartNumber,
                        q.QuiltSeries.InventoryMappings.Description,
                        q.LocationId,
                        q.Location.Name
                    })
                    .ToListAsync();

                // Group by PartNumber and Description and calculate total count on client-side
                var groupedQuilts = quiltData
                    .GroupBy(q => new { q.PartNumber, q.Description })
                    .Select(g => new QuiltDetailsByPartNumberViewModel
                    {
                        PartNumber = g.Key.PartNumber,
                        Description = g.Key.Description,
                        TotalQuilts = g.Count(),
                        LocationDetails = g.GroupBy(l => new { l.LocationId, l.Name })
                                           .Select(lg => new QuiltLocationDetail
                                           {
                                               LocationId = lg.Key.LocationId,
                                               LocationName = lg.Key.Name,
                                               QuiltsCount = lg.Count()
                                           }).ToList()
                    })
                    .AsQueryable(); // Convert back to IQueryable for further processing

                // Apply sorting
                switch (sortBy)
                {
                    case "part_number":
                        groupedQuilts = !sortDescendingOrder ? groupedQuilts.OrderBy(g => g.PartNumber) : groupedQuilts.OrderByDescending(g => g.PartNumber);
                        break;
                    default:
                        groupedQuilts = !sortDescendingOrder ? groupedQuilts.OrderBy(g => g.Description) : groupedQuilts.OrderByDescending(g => g.Description);
                        break;
                }

                var totalCount = groupedQuilts.Count();
                var pagedList = PagedList<QuiltDetailsByPartNumberViewModel>.ToPagedQueryable(groupedQuilts, pageNumber, pageSize);

                var data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Quilts = pagedList.ToList()
                };

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, data);
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
            }

            return _baseViewModel;
        }
        public async Task<BaseViewModel> GetQuiltDetailsByLocationAsync(int locationId, string role, int userId, string searchBy = "", int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                // Determine the initial query based on role and userId
                if (locationId > 0)
                {
                    List<int> locationIds = new List<int> { locationId };
                    if (!_parameterValidator.ValidateParameters(locatIds: locationIds))
                    {
                        return null;
                    }
                }
                IQueryable<Quilt> quilts;

                if (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser)
                {
                    var userMapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                    var usermapping = _dbContext.UserMappings.FirstOrDefault(u => u.User.Id == userId);
                    if (usermapping != null) { locationId = (int)(usermapping.LocationId ?? 0); }
                    quilts = _dbContext.Quilts.Where(c => !c.isDeleted &&
                                                          c.LocationId == locationId &&
                                                          (c.PalletId == null || c.PalletId == 0) &&
                                                          (c.QuiltStatusId > 3 || c.QuiltStatusId == 1) &&
                                                          c.QuiltStatusId != 12 &&
                                                          c.AssignedToCustomer != true);
                }
                else
                {
                    quilts = _dbContext.Quilts.Where(c => !c.isDeleted &&
                                                          c.LocationId == locationId &&
                                                          (c.PalletId == null || c.PalletId == 0) &&
                                                          c.QuiltStatusId > 3 &&
                                                          c.QuiltStatusId != (int)InventoryStatusEnum.InActive &&
                                                          c.QuiltStatusId != (int)InventoryStatusEnum.Lost &&
                                                          c.QuiltStatusId != (int)InventoryStatusEnum.Retired &&
                                                          c.AssignedToCustomer != true);
                }

                // Apply search filter if provided
                if (!string.IsNullOrEmpty(searchBy))
                {
                    quilts = quilts.Where(q => q.QuiltSeries.InventoryMappings.PartNumber.Contains(searchBy) ||
                                               q.QuiltSeries.InventoryMappings.Description.Contains(searchBy));
                }

                // Fetch data from the database
                var quiltData = await quilts
                    .Select(q => new
                    {
                        q.SerialNumber,
                        q.QuiltSeries.InventoryMappings.PartNumber,
                        q.QuiltSeries.InventoryMappings.Description,
                        Size = q.QuiltSeries.InventoryMappings.QuiltSize.Size,
                        Status = q.QuiltStatus.Status, // Assuming QuiltStatus has a Status property
                        PrivateToCustomer = (q.IsPrivate && q.Customer != null && q.Customer.SpecialCustomer) ? q.Customer.Name : ""
                    })
                    .ToListAsync();

                // Group by PartNumber and Description and calculate total count
                var groupedQuilts = quiltData
                    .GroupBy(q => new { q.PartNumber, q.Description })
                    .Select(g => new QuiltCountAtLocation
                    {
                        PartNumber = g.Key.PartNumber,
                        Description = g.Key.Description,
                        TotalQuiltInPartnumber = g.Count().ToString()
                    })
                    .ToList();

                // Construct the result
                var result = new QuiltDataViewModel
                {
                    TotalQuiltsAtLocation = quiltData.Count,
                    QuiltsData = quiltData.Select(q => new QuiltsDetailsAtLocation
                    {
                        SerialNumber = q.SerialNumber,
                        PartNumber = q.PartNumber,
                        Status = q.Status,
                        PrivateToCustomer = q.PrivateToCustomer
                    }).ToList(),
                    QuiltCountAtLocation = groupedQuilts
                };

                // Apply pagination
                var pagedQuiltsData = result.QuiltsData.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
                result.QuiltsData = pagedQuiltsData;

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, result);
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
            }

            return _baseViewModel;
        }

    }
}

using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.IServices;
using QuitTracker.Service.Services;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [AuthorizeForExistingUser(UserRole.MasterAdmin)]
    public class EpicoreController : ControllerBase
    {
        private readonly IEpicoreSyncService _epicoreSyncService;
        private readonly BaseViewModel _baseViewModel;

        public EpicoreController(IEpicoreSyncService epicoreSyncService, BaseViewModel baseViewModel)
        {
            _epicoreSyncService = epicoreSyncService;
            _baseViewModel = baseViewModel;
        }
        //[HttpGet("SyncEpicorData")]
        //public async Task<IActionResult> SyncEpicorData(bool syncCustomers,bool syncShipTos, bool syncOrders)
        //{
        //    try
        //    {
        //        bool isDataSynced = false;
        //        if (syncCustomers)
        //        {
        //             isDataSynced = await _epicoreSyncService.SyncCustomerGroupData(); 
        //            if (isDataSynced)
        //                isDataSynced = await _epicoreSyncService.SyncCustomerData();
        //        }
        //        if (syncShipTos)
        //        {
        //             isDataSynced = await _epicoreSyncService.SyncShipToData();
        //        }
        //        if (syncOrders)
        //        {
        //            isDataSynced = await _epicoreSyncService.SyncShipToData();
        //        }
        //        if (isDataSynced)
        //        {
        //            return Ok(_baseViewModel);
        //        }
        //        else
        //        {
        //            return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //    }
        //}
        [HttpGet("SyncCustomerData")]
        public async Task<IActionResult> SyncCustomerData()
        {
            try
            {
                //await _epicoreSyncService.SyncCustomerGroupData();
                var isDataSynced = await _epicoreSyncService.SyncCustomerData();
                if (isDataSynced)
                {
                    return Ok(_baseViewModel);
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        //[HttpGet("SyncCustomerGroupData")]
        //public async Task<IActionResult> SyncCustomerGroupData()
        //{
        //    try
        //    {
        //        bool isDataSynced = false;
        //        string response = await _epicoreSyncService.GetTransOrderReceipt("","QSALES",1);
        //        if (isDataSynced)
        //        {
        //            return Ok(_baseViewModel);
        //        }
        //        else
        //        {
        //            return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //    }
        //}

        [HttpGet("SyncShipToData")]
        public async Task<IActionResult> SyncShipToData()
        {
            try
            {
                var isDataSynced = await _epicoreSyncService.SyncShipToData();
                if (isDataSynced)
                {
                    return Ok(_baseViewModel);
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        [HttpGet("SyncOrderData")]
        public async Task<IActionResult> SyncOrderData()
        {
            try
            {
                var isDataSynced = await _epicoreSyncService.SyncOrderData();
                if (isDataSynced)
                {
                    return Ok(_baseViewModel);
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }
    }
}

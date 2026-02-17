using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRCoder;
using QuiltTracker.Api;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.QRCodes;
using QuitTracker.Service.IServices;
using QuitTracker.Service.Services;
using SpreadsheetLight;
using System.Drawing;
using System.Net;

namespace QRCodeGeneratorAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CodesController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IQRCodeService _qrCodeService;
        private readonly BaseViewModel _baseViewModel;
        public CodesController(IConfiguration configuration, IQRCodeService qrCodeService, BaseViewModel baseViewModel)
        {
            this._qrCodeService = qrCodeService;
            this._configuration = configuration;
            this._baseViewModel = baseViewModel;
        }
        //[HttpPost]
        //public async Task<IActionResult> GetQRCode(string[] serialNumbers, string partNumber)
        //{
        //    string docPath = "";
        //    docPath = await _qrCodeService.GenrateQRCodes(serialNumbers, partNumber);
        //    //docPath = $"{ _configuration["HostName"]}/{docPath}";
        //    return Ok(docPath);
        //}

        //[HttpPost("many")]
        //public async Task<IActionResult> GetQRCodes(QRCodeCreateViewModel qrCodeCreateModel)
        //{
        //    List<string> base64Images = new List<string>();
        //    var qrGenerator = new QRCodeGenerator();

        //    foreach (var serialNumber in qrCodeCreateModel.SerialNumbers)
        //    {
        //        var qrCode = qrGenerator.CreateQrCode(serialNumber, QRCodeGenerator.ECCLevel.L);

        //        using (BitmapByteQRCode bitmap = new BitmapByteQRCode(qrCode))
        //        {
        //            var graphic = bitmap.GetGraphic(20); // change pixels per module to change image quality.
        //            var base64Image = Convert.ToBase64String(graphic);
        //            base64Images.Add(base64Image);
        //        }
        //    }

        //    // To do
        //    // Utilize the array of base64 images to generate images and send as response
        //    return Ok();
        //}

        [AuthorizeForExistingUser]
        [HttpPost("GenratePalletQRCodesPdf")]
        public async Task<IActionResult> GenratePalletQRCodesPdfFile(string[] serialNumbers)
        {
            var stream = _qrCodeService.GenratePalletQRCodesPdfFile(serialNumbers);
            if (_baseViewModel.Data == null)
                return StatusCode(StatusCodes.Status400BadRequest, _baseViewModel);
          //  _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            //_baseViewModel.Data = stream;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GenrateQuiltQRCode")]
        public async Task<BaseViewModel> GenrateQuiltQRCodePdfFile(string serialNumber)
        {
            var retVal = await _qrCodeService.GenrateQuiltQRCodePdfFile(serialNumber);
            return retVal;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GenrateSeriesQRCodes")]
        public async Task<BaseViewModel> GenrateSeriesQRCodes(int seriesId)
        {
            var retVal =await _qrCodeService.GenrateSeriesQRCodes(seriesId);            
            return retVal;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("DeleteSeriesQRCodesFile")]
        public async Task<BaseViewModel> DeleteSeriesQRCodesFile(int seriesId)
        {
            var retVal = await _qrCodeService.DeleteSeriesQRCodesFile(seriesId);
            return retVal;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("ExportQuiltsToExcel")]
        public async Task<IActionResult> ExportQuiltsToExcel(int quiltSeriesId)
        {
            string reportname = $"Quilts_{quiltSeriesId}.xlsx";
            var quilts = _qrCodeService.GetQuiltsBySeriesId(quiltSeriesId).ToList();
            if (quilts == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            if (quilts.Count() <= 0)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            var exportbytes = ExporttoExcel<string>(quilts, reportname);
            _baseViewModel.Data = exportbytes;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GenerateBillOfLading")]
        public async Task<IActionResult> GenerateBillOfLading(int shipmentId)
        {
            var stream = await _qrCodeService.GenrateBillOfLadingPdfFile(shipmentId);
            if (_baseViewModel.Data == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            _baseViewModel.Data = stream;
            return Ok(_baseViewModel);
        }
        private byte[] ExporttoExcel<T>(List<string> collection, string filename)
        {
            byte[] excelBytes;
            using (MemoryStream ms = new MemoryStream())
            {
                SLDocument sl = new SLDocument();
                int i = 1;
                foreach (var item in collection)
                {
                    sl.SetCellValue(i, 1, item);
                    i++;
                }
                sl.SaveAs(ms);
                excelBytes = ms.ToArray();
            }
            return excelBytes;
        }
    }
}

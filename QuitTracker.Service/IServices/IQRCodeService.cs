using QuiltTracker.Shared.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuitTracker.Service.IServices
{
    public interface IQRCodeService
    {
        Task<string> GenrateQRCodes(string[] serialNumbers, string partNumber);
        Task<byte[]> GenratePalletQRCodesPdfFile(string[] serialNumbers);
        IEnumerable<string> GetQuiltsBySeriesId(int quiltSeriesId);
        Task<BaseViewModel> GenrateSeriesQRCodes(int seriesId);
        Task<BaseViewModel> DeleteSeriesQRCodesFile(int seriesId);
        Task<BaseViewModel> GenrateQuiltQRCodePdfFile(string serialNumber);
        Task<byte[]> GenrateBillOfLadingPdfFile(int shipmentId);
    }
}

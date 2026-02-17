using AutoMapper;
using Microsoft.Extensions.Options;
using QRCoder;
using QuiltTracker.Data;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Shipment;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using itextSharp = iTextSharp.text;
using itextSharpPdf = iTextSharp.text.pdf;

namespace QuitTracker.Service.Services
{
    public class QRCodeService : IQRCodeService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        private readonly IAzureBlobStorageService _azureBlobStorageService;
        private readonly AzureBlobSettings _azureBlobSettings;
        private readonly string _qrCodeContainer;

        public QRCodeService(QTDBContext dbContext, IMapper mapper, BaseViewModel baseViewModel, IAzureBlobStorageService azureBlobStorageService, IOptions<AzureBlobSettings> azureBlobSettings)
        {
            this._dbContext = dbContext;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
            this._azureBlobStorageService = azureBlobStorageService;
            this._azureBlobSettings = azureBlobSettings.Value;
            this._qrCodeContainer = _azureBlobSettings.ContainerName;
        }

        public async Task<string> GenrateQRCodes(string[] serialNumbers, string partNumber)
        {
            string retVal = "";

            if (serialNumbers.Length == 0) { return retVal; }
            else
            {
                //var guid = Guid.NewGuid();
                //var path = $"QRImages/{guid}.pdf";
                //retVal = path;
                //itextSharp.Document doc = new itextSharp.Document(new itextSharp.Rectangle(396, 598));
                //itextSharpPdf.PdfWriter.GetInstance(doc, new FileStream(Path.Combine(Directory.GetCurrentDirectory(), path), FileMode.Create));
                //doc.Open();
                //foreach (var codeText in serialNumbers)
                //{
                //    var finalImage = GetQRCodeImage(codeText);
                //    itextSharp.Image pdfImage = itextSharp.Image.GetInstance(finalImage, System.Drawing.Imaging.ImageFormat.Bmp);
                //    doc.Add(pdfImage);
                //}

                //doc.Close();

                var guid = Guid.NewGuid();
                var fileName = $"{guid}.pdf";
                byte[] pdfBytes;
                using (MemoryStream stream = new MemoryStream())
                {
                    //itextSharp.Document doc = new itextSharp.Document(iTextSharp.text.PageSize.A4, 10, 10, 10, 10);
                    //itextSharpPdf.PdfWriter.GetInstance(doc, stream);
                    //doc.Open();
                    //foreach (var codeText in serialNumbers)
                    //{
                    //    var finalImage = GetPalletQRCodeImage(codeText, codeText, 24);
                    //    itextSharp.Image pdfImage = itextSharp.Image.GetInstance(finalImage, System.Drawing.Imaging.ImageFormat.Bmp);
                    //    doc.Add(pdfImage);
                    //}
                    itextSharp.Document doc = new itextSharp.Document(new itextSharp.Rectangle(396, 598));
                    itextSharpPdf.PdfWriter.GetInstance(doc, stream);
                    doc.Open();
                    foreach (var codeText in serialNumbers)
                    {
                        var finalImage = GetQRCodeImage(codeText, partNumber, "unknown", "made in USA");
                        itextSharp.Image pdfImage = itextSharp.Image.GetInstance(finalImage, System.Drawing.Imaging.ImageFormat.Bmp);
                        doc.Add(pdfImage);
                    }
                    doc.Close();
                    pdfBytes = stream.ToArray();
                }
                var path = $"QRImages/{guid}.pdf";
                File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), path), pdfBytes);
                var blobDto = new Helpers.BlobDTO() { Content = pdfBytes, Name = fileName };
                //  blobDto = await _azureBlobStorageService.UploadByteToContainer(blobDto, _qrCodeContainer);
                retVal = blobDto.Url;
            }
            return retVal;
        }

        public async Task<BaseViewModel> GenrateSeriesQRCodes(int seriesId)
        {
            var series = _dbContext.QuiltSeries.FirstOrDefault(m => m.Id == seriesId);
            if (series == null) { _baseViewModel.ChangeState("Bad Request", HttpStatusCode.BadRequest); }
            else
            {
                var qrDoc = _dbContext.QuiltSeriesDocumentMappings.FirstOrDefault(m => m.QuiltSeries.Id == seriesId);
                if (qrDoc != null && qrDoc.Document != null)
                {
                    var blobDto = await _azureBlobStorageService.GetFileFromBlob(qrDoc.Document, _qrCodeContainer);
                    if (blobDto != null && blobDto.Content != null)
                    {
                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, blobDto.Content);
                    }
                    else
                    {
                        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                    }
                }
                else
                {
                    var quilts = _dbContext.Quilts.Where(q => q.QuiltSeries.Id == seriesId && !q.isDeleted && q.QuiltStatusId != 7).ToList();
                    if (quilts == null || quilts.Count == 0) { _baseViewModel.ChangeState("Bad Request", HttpStatusCode.BadRequest); }
                    else
                    {
                        try
                        {
                            var guid = Guid.NewGuid();
                            var fileName = $"{guid}.pdf";
                            byte[] pdfBytes;
                            using (MemoryStream stream = new MemoryStream())
                            {
                                itextSharp.Document doc = new itextSharp.Document(new itextSharp.Rectangle(396, 598));
                                itextSharpPdf.PdfWriter.GetInstance(doc, stream);
                                doc.Open();
                                foreach (var quilt in quilts)
                                {
                                    var finalImage = GetQRCodeImage(quilt.SerialNumber, series.InventoryMappings.PartNumber, series.InventoryMappings.Description, quilt.MfgLocation?.Company.MfgCountry);
                                    itextSharp.Image pdfImage = itextSharp.Image.GetInstance(finalImage, System.Drawing.Imaging.ImageFormat.Bmp);
                                    doc.Add(pdfImage);
                                }
                                doc.Close();
                                pdfBytes = stream.ToArray();
                            }
                            var blobDto = new Helpers.BlobDTO() { Content = pdfBytes, Name = fileName };
                            blobDto = await _azureBlobStorageService.UploadByteToContainer(blobDto, _qrCodeContainer);
                            if (!string.IsNullOrEmpty(blobDto.Url))
                            {
                                var document = new Document()
                                {
                                    DocumentExtension = "pdf",
                                    DocumentName = fileName,
                                    DocumentPath = blobDto.Url,
                                    FileType = FileType.SeriesQRCodePdf,
                                    DocumentSize = pdfBytes.Length.ToString(),
                                    DocumentType = "",
                                    OriginalFileName = fileName
                                };
                                _dbContext.Document.Add(document);
                                _dbContext.SaveChanges();
                                if (document.Id > 0)
                                {
                                    var mapping = new QuiltSeriesDocumentMapping()
                                    {
                                        Document = document,
                                        QuiltSeries = series
                                    };
                                    _dbContext.QuiltSeriesDocumentMappings.Add(mapping);
                                    _dbContext.SaveChanges();
                                    if (mapping.Id > 0)
                                    {
                                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, 0, pdfBytes);
                                    }
                                    else
                                    {
                                        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                                    }
                                }
                                else
                                {
                                    _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                                }
                            }
                            else
                            {
                                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                            }

                        }
                        catch (Exception)
                        {
                            _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                        }
                    }
                }
            }
            return _baseViewModel;
        }
        private Bitmap GetPalletQRCodeImage(string codeText, string partNumber, int quilts, string description, string madeIn)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCode = qrGenerator.CreateQrCode(codeText, QRCodeGenerator.ECCLevel.Q);

            using (BitmapByteQRCode bitmap = new BitmapByteQRCode(qrCode))
            {
                var graphic = bitmap.GetGraphic(20); // change pixels per module to change image quality.
                                                     // base64Image = Convert.ToBase64String(graphic);

                List<Bitmap> images = new List<Bitmap>();
                Bitmap finalImage = null;

                //try
                //{

                Bitmap qrFile;
                using (var ms = new MemoryStream(graphic))
                {
                    qrFile = new Bitmap(ms);
                }
                //create a Bitmap from the file 
                Bitmap logoFile = new Bitmap(Image.FromFile(Path.Combine(Directory.GetCurrentDirectory(), $"QRImages/PalletLabel3.png")));
                finalImage = new Bitmap(663, 870);

                images.Add(logoFile);
                //get a graphics object from the image so we can draw on it
                using (Graphics g = Graphics.FromImage(finalImage))
                {
                    //set background color
                    g.Clear(Color.White);
                    g.DrawImage(logoFile,
                          new Rectangle(0, 0, 663, 870));
                    StringFormat sf = new StringFormat();
                    sf.LineAlignment = StringAlignment.Center;
                    sf.Alignment = StringAlignment.Center;
                    g.DrawString($"Made in {madeIn}", new Font("helvetica", 16, FontStyle.Regular), Brushes.Black,
    new RectangleF(0, 310, 663, 20), sf);
                    g.DrawImage(qrFile,
                          new Rectangle(100, 330, 440, 420));
                    //offset += image.Width;
                    //}
                    
                    g.DrawString(codeText, new Font("helvetica", 22, FontStyle.Regular), Brushes.Black,
    new RectangleF(0, 700, 663, 40), sf);
                    g.DrawString($"Part Number {partNumber}", new Font("helvetica", 16, FontStyle.Regular), Brushes.Black,
 new RectangleF(0, 740, 663, 30), sf);
                    g.DrawString($"Quantity inside:  {quilts}", new Font("helvetica", 12, FontStyle.Regular), Brushes.Black,
    new RectangleF(0, 770, 663, 20), sf);
                    //sf.LineAlignment = StringAlignment.Center;
                    //sf.Alignment = StringAlignment.Near;
                    g.DrawString($"{description}", new Font("helvetica", 12, FontStyle.Regular), Brushes.Black,
    new RectangleF(0, 790, 663, 20), sf);
                }
                // finalImage.RotateFlip(RotateFlipType.Rotate270FlipNone);

                //}
                //catch (Exception ex)
                //{

                //}
                return finalImage;
            }

        }
        private Bitmap GetQRCodeImage(string codeText, string partNumber, string description, string madeIn)
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCode = qrGenerator.CreateQrCode(codeText, QRCodeGenerator.ECCLevel.Q);

            using (BitmapByteQRCode bitmap = new BitmapByteQRCode(qrCode))
            {
                var graphic = bitmap.GetGraphic(20); // change pixels per module to change image quality.
                                                     // base64Image = Convert.ToBase64String(graphic);

                List<Bitmap> images = new List<Bitmap>();
                Bitmap finalImage = null;

                //try
                //{

                Bitmap qrFile;
                using (var ms = new MemoryStream(graphic))
                {
                    qrFile = new Bitmap(ms);
                }
                //create a Bitmap from the file 
                Bitmap logoFile = new Bitmap(Image.FromFile(Path.Combine(Directory.GetCurrentDirectory(), $"QRImages/QuiltLabel.png")));
                finalImage = new Bitmap(528, 350);

                images.Add(logoFile);
                //get a graphics object from the image so we can draw on it
                using (Graphics g = Graphics.FromImage(finalImage))
                {
                    //set background color
                    g.Clear(Color.White);
                    g.DrawImage(logoFile,
                          new Rectangle(0, 0, 528, 350));

                    g.DrawImage(qrFile,
                      new Rectangle(43, 53, 230, 230));
                    //offset += image.Width;
                    //}
                    StringFormat sf = new StringFormat();
                    sf.LineAlignment = StringAlignment.Center;
                    sf.Alignment = StringAlignment.Center;
                    g.DrawString(codeText, new Font("helvetica", 14, FontStyle.Regular), Brushes.Black,
    new RectangleF(20, 260, 270, 30), sf);
                    g.DrawString($"Part Number {partNumber}", new Font("helvetica", 14, FontStyle.Regular), Brushes.Black,
    new RectangleF(25, 290, 270, 30), sf);
                    g.DrawString($"{description}", new Font("helvetica", 10, FontStyle.Regular), Brushes.Black,
    new RectangleF(25, 320, 300, 30), sf);
                    finalImage.RotateFlip(RotateFlipType.Rotate270FlipNone);
                    g.DrawString($"Made in {madeIn}", new Font("helvetica", 10, FontStyle.Regular), Brushes.Black,
    new RectangleF(0, 250, 350, 30), sf);
                }
                
                    //}
                    //catch (Exception ex)
                    //{

                    //}
                    return finalImage;
            }

        }

        public async Task<byte[]> GenratePalletQRCodesPdfFile(string[] serialNumbers)
        {
            byte[] pdfByte = null;
            using (MemoryStream stream = new MemoryStream())
            {
                itextSharp.Document doc = new itextSharp.Document(new itextSharp.Rectangle(663, 860));
                itextSharpPdf.PdfWriter.GetInstance(doc, stream);
                doc.Open();
                foreach (string serialNumber in serialNumbers)
                {
                    //var quilt = _dbContext.Quilts.FirstOrDefault(q => q.SerialNumber == serialNumber && !q.isDeleted);
                    //if (quilt == null)
                    //{
                    var pallet = _dbContext.Pallets.FirstOrDefault(p => p.SerialNumber == serialNumber && !p.isDeleted);
                    if (pallet == null)
                    {
                        doc.Close();
                        _baseViewModel.ChangeState($"{serialNumber} is not valid", HttpStatusCode.BadRequest);
                        return pdfByte;
                    }
                    else
                    {
                        if (pallet.Quilts == null || pallet.Quilts.Count == 0)
                        {
                            var partNumber = "Unknown";
                            var finalImage = GetPalletQRCodeImage(serialNumber, partNumber, pallet.TotalQuilts, "Unknown", "");
                            itextSharp.Image pdfImage = itextSharp.Image.GetInstance(finalImage, System.Drawing.Imaging.ImageFormat.Bmp);
                            doc.Add(pdfImage);
                        }
                        else
                        {
                            var partNumbers = pallet.Quilts.Where(m => m.QuiltSeries != null).GroupBy(m => m.QuiltSeries.InventoryMappings.PartNumber);
                            var partNumber = partNumbers.Count() > 0 ? partNumbers.Count() > 1 ? "Multiple" : partNumbers.First().Key : "";
                            var firstQuilt = pallet.Quilts.First();
                            string regionName = "";
                            string madeIn = "";
                            if (firstQuilt.MfgLocation != null)
                            {
                                var region = _dbContext.Company.FirstOrDefault(m => m.Id == firstQuilt.MfgLocation.RegionId);
                                if (region != null)
                                {
                                    // regionName = region.Region;
                                    regionName = region.MfgCountry;
                                    madeIn = pallet.Quilts.All(m => m.MfgLocation != null && m.MfgLocation.RegionId == firstQuilt.MfgLocation.RegionId) ? regionName : "Multiple Location";
                                }
                                else
                                {
                                    madeIn = "Multiple Location";
                                }
                            }


                            var desc = partNumbers.Count() > 0 ? partNumbers.Count() > 1 ? "Multiple" : _dbContext.InventoryMappings.First(m => m.PartNumber == partNumbers.First().Key).Description : "";
                            var finalImage = GetPalletQRCodeImage(serialNumber, partNumber, pallet.Quilts.Count, desc, madeIn);
                            itextSharp.Image pdfImage = itextSharp.Image.GetInstance(finalImage, System.Drawing.Imaging.ImageFormat.Bmp);
                            doc.Add(pdfImage);
                        }
                    }

                }
                doc.Close();
                pdfByte = stream.ToArray();
                //var path = $"QRImages/{Guid.NewGuid()}.pdf";
                //File.WriteAllBytes(Path.Combine(Directory.GetCurrentDirectory(), path), pdfByte);
                _baseViewModel.ChangeState($"success", HttpStatusCode.OK, 0, pdfByte);
            }

            return pdfByte;
        }
        public async Task<BaseViewModel> GenrateQuiltQRCodePdfFile(string serialNumber)
        {
            byte[] pdfByte = null;
            if (!string.IsNullOrEmpty(serialNumber))
            {
                var quilt = _dbContext.Quilts.FirstOrDefault(m => m.SerialNumber == serialNumber);
                if (quilt != null)
                {
                    using (MemoryStream stream = new MemoryStream())
                    {
                        var guid = Guid.NewGuid();
                        var path = $"QRImages/{guid}.pdf";
                        itextSharp.Document doc = new itextSharp.Document(new itextSharp.Rectangle(396, 598));
                        itextSharpPdf.PdfWriter.GetInstance(doc, stream);
                        doc.Open();
                        string madeIn = "";
                        if (quilt.MfgLocation != null && quilt.MfgLocation.RegionId.HasValue)
                        {
                            var region = _dbContext.Company.FirstOrDefault(m => m.Id == quilt.MfgLocation.RegionId);
                            if (region != null)
                            {
                                //madeIn = region.Region;
                                madeIn = region.MfgCountry;
                            }
                        }
                        var finalImage = GetQRCodeImage(serialNumber, quilt.QuiltSeries.InventoryMappings.PartNumber, quilt.QuiltSeries.InventoryMappings.Description, madeIn);
                        itextSharp.Image pdfImage = itextSharp.Image.GetInstance(finalImage, System.Drawing.Imaging.ImageFormat.Bmp);
                        doc.Add(pdfImage);
                        doc.Close();
                        pdfByte = stream.ToArray();
                        _baseViewModel.ChangeState($"success", HttpStatusCode.OK, 0, pdfByte);
                    }
                }
                else
                {
                    _baseViewModel.ChangeState($"Invalid SerialNumber", HttpStatusCode.BadRequest);
                }
            }
            else
            {
                _baseViewModel.ChangeState($"Invalid SerialNumber", HttpStatusCode.BadRequest);
            }
            return _baseViewModel;
        }
        public IEnumerable<string> GetQuiltsBySeriesId(int quiltSeriesId)
        {
            return _dbContext.Quilts.Where(q => q.QuiltSeries.Id == quiltSeriesId).Select(q => q.SerialNumber).ToList();
        }

        public async Task<BaseViewModel> DeleteSeriesQRCodesFile(int seriesId)
        {
            try
            {
                var series = _dbContext.QuiltSeries.FirstOrDefault(m => m.Id == seriesId);
                if (series == null) { _baseViewModel.ChangeState("Bad Request", HttpStatusCode.BadRequest); }
                else
                {
                    var qrDoc = _dbContext.QuiltSeriesDocumentMappings.FirstOrDefault(m => m.QuiltSeries.Id == seriesId);
                    if (qrDoc != null && qrDoc.Document != null)
                    {
                        await _azureBlobStorageService.RemoveFileFromBlob(qrDoc.Document.DocumentName, _qrCodeContainer);
                        _dbContext.QuiltSeriesDocumentMappings.Remove(qrDoc);
                        _dbContext.SaveChanges();
                        _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                    }
                    else
                    {
                        _baseViewModel.ChangeState("QRCode doc not available.", HttpStatusCode.BadRequest);
                    }
                }
            }
            catch (Exception)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
            }
            return _baseViewModel;
        }
        private itextSharpPdf.PdfPCell GetCheckboxCell(itextSharpPdf.PdfWriter writer, string checkboxText)
        {
            var cell = new itextSharpPdf.PdfPCell();
            itextSharp.pdf.PdfTemplate template = itextSharp.pdf.PdfTemplate.CreateTemplate(writer, 30, 30);
            template.SetLineWidth(0.5f);
            template.Rectangle(0, 0, 17f, 17f);
            template.Stroke();
            itextSharp.Image img = itextSharp.Image.GetInstance(template);
            itextSharp.Chunk chunk = new itextSharp.Chunk(img, 1f, 1f);
            itextSharp.Chunk chunk2 = new itextSharp.Chunk(checkboxText);
            itextSharp.Phrase p = new itextSharp.Phrase();
            p.Add(chunk); p.Add(chunk2);
            cell.AddElement(p);
            return cell;
        }

        private itextSharpPdf.PdfPCell GetTitleCell(string title, bool applyBackGroundColor = true)
        {
            var headingFont = itextSharp.FontFactory.GetFont("Verdana", 14, itextSharp.Font.BOLD, itextSharp.BaseColor.BLACK);
            itextSharpPdf.PdfPCell titleCell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(title, headingFont));
            if (applyBackGroundColor)
                titleCell.BackgroundColor = new itextSharp.BaseColor(192, 192, 192);
            titleCell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
            return titleCell;
        }
        public async Task<byte[]> GenrateBillOfLadingPdfFile(int shipmentId)
        {
            byte[] pdfByte = null;
            try
            {
                var shipment = _dbContext.Shipments.FirstOrDefault(m => m.Id == shipmentId);
                if (shipment != null)
                {
                    using (MemoryStream stream = new MemoryStream())
                    {
                        itextSharp.Document doc = new itextSharp.Document(new itextSharp.Rectangle(1366, 768));
                        var writer = itextSharpPdf.PdfWriter.GetInstance(doc, stream);
                        doc.Open();
                        itextSharpPdf.PdfPTable table = new itextSharpPdf.PdfPTable(4);
                        table.WidthPercentage = 100f;
                        itextSharpPdf.PdfPCell dateCell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase($"Date {DateTime.Now.ToString("MM/dd/yyyy")}"));
                        dateCell.HorizontalAlignment = itextSharp.Element.ALIGN_LEFT;
                        table.AddCell(dateCell);
                        itextSharpPdf.PdfPCell titleCell = GetTitleCell("Bill of Lading - Short Form - Not Negotiable");
                        titleCell.Colspan = 2;
                        table.AddCell(titleCell);
                        itextSharpPdf.PdfPCell shipmentNumberCell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase($"{shipment.ShipmentNumber}"));
                        shipmentNumberCell.HorizontalAlignment = itextSharp.Element.ALIGN_RIGHT;
                        table.AddCell(shipmentNumberCell);

                        itextSharpPdf.PdfPTable shipFromTable = new itextSharpPdf.PdfPTable(1);

                        var cell = GetTitleCell("Ship From");
                        shipFromTable.AddCell(cell);
                        var fromLocation = _dbContext.Locations.FirstOrDefault(m => m.Id == shipment.SourceId);
                        cell = new itextSharpPdf.PdfPCell();
                        cell.AddElement(new itextSharp.Paragraph($"{fromLocation?.Name}"));
                        cell.AddElement(new itextSharp.Paragraph($"{fromLocation?.Address} {fromLocation?.City}"));
                        cell.AddElement(new itextSharp.Paragraph($"{fromLocation?.State?.Name} {fromLocation?.State?.Country?.Name} {fromLocation?.Zip}"));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        shipFromTable.AddCell(cell);

                        cell = GetTitleCell("Ship To");
                        shipFromTable.AddCell(cell);
                        var toLocation = _dbContext.Locations.FirstOrDefault(m => m.Id == shipment.DestinationId);
                        cell = new itextSharpPdf.PdfPCell();
                        cell.AddElement(new itextSharp.Paragraph($"{toLocation?.Name}"));
                        cell.AddElement(new itextSharp.Paragraph($"{toLocation?.Address} {toLocation?.City}"));
                        cell.AddElement(new itextSharp.Paragraph($"{toLocation?.State?.Name} {toLocation?.State?.Country?.Name} {toLocation?.Zip}"));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        shipFromTable.AddCell(cell);

                        cell = GetTitleCell("Third Party Freight Charges Bill to");
                        shipFromTable.AddCell(cell);
                        var thirdPartyBilling = _dbContext.ThirdPartyBillings.FirstOrDefault(m => m.OrderId == (shipment.Order != null ? shipment.Order.Id : 0));
                        cell = new itextSharpPdf.PdfPCell();
                        cell.AddElement(new itextSharp.Paragraph($"{thirdPartyBilling?.Name}"));
                        cell.AddElement(new itextSharp.Paragraph($"{thirdPartyBilling?.Address} {thirdPartyBilling?.City?.Name}"));
                        cell.AddElement(new itextSharp.Paragraph($"{thirdPartyBilling?.City?.State?.Name} {thirdPartyBilling?.City?.State?.Country?.Name} {thirdPartyBilling?.Zip}"));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        shipFromTable.AddCell(cell);

                        var shipFromToCell = new itextSharpPdf.PdfPCell(shipFromTable);
                        shipFromToCell.Colspan = 2;
                        table.AddCell(shipFromToCell);

                        itextSharpPdf.PdfPTable carrierTable = new itextSharpPdf.PdfPTable(3);

                        cell = GetTitleCell("Reference #'s");
                        cell.Colspan = 3;
                        carrierTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Carrier Name"));
                        carrierTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase($"{shipment.Carrier.Name}"));
                        cell.Colspan = 2;
                        carrierTable.AddCell(cell);

                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("PRO Number: Carrier place sticker here"));
                        carrierTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase($"{shipment.PRONumber}"));
                        cell.Colspan = 2;
                        carrierTable.AddCell(cell);

                        cell = new itextSharpPdf.PdfPCell();
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.AddElement(new itextSharp.Paragraph(" "));
                        cell.Colspan = 3;
                        carrierTable.AddCell(cell);

                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase($"Freight Charge Terms (Freight Charge are prepaid unless marked otherwise):"));
                        cell.Colspan = 3;
                        carrierTable.AddCell(cell);
                        cell = GetCheckboxCell(writer, "Prepaid");
                        carrierTable.AddCell(cell);
                        cell = GetCheckboxCell(writer, "Collect");
                        carrierTable.AddCell(cell);
                        cell = GetCheckboxCell(writer, "3rd Party");
                        carrierTable.AddCell(cell);
                        var carrierCell = new itextSharpPdf.PdfPCell(carrierTable);
                        carrierCell.Colspan = 2;
                        table.AddCell(carrierCell);

                        itextSharpPdf.PdfPTable orderInfoTable = new itextSharpPdf.PdfPTable(6);
                        cell = GetTitleCell("Customer Order Infomartion");
                        cell.Colspan = 6;
                        orderInfoTable.AddCell(cell);
                        cell = GetTitleCell("Customer Order No.", false);
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_LEFT;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("# of Packages"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Weight"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Packet/Slip"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Additional Shipper Information"));
                        cell.Colspan = 2;
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);



                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(shipment.Order?.OrderNumber));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Yes"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(shipment.AdditionalNotes));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        orderInfoTable.AddCell(cell);

                        cell = GetTitleCell("Grand Total", false);
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_LEFT;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        cell.Colspan = 2;
                        orderInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(orderInfoTable);
                        cell.Colspan = 4;
                        table.AddCell(cell);

                        itextSharpPdf.PdfPTable carrierInfoTable = new itextSharpPdf.PdfPTable(10);
                        cell = GetTitleCell("Carrier Infomartion");
                        cell.Colspan = 10;
                        carrierInfoTable.AddCell(cell);
                        //cell = GetTitleCell("Customer Order No.");
                        //cell.HorizontalAlignment = itextSharp.Element.ALIGN_LEFT;
                        //carrierInfoTable.AddCell(cell);
                        cell = GetTitleCell("Handling Units", false);
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        cell.Colspan = 4;
                        carrierInfoTable.AddCell(cell);
                        cell = GetTitleCell("Package", false);
                        cell.Colspan = 4;
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = GetTitleCell("LTE Only", false);
                        cell.Colspan = 2;
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);

                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("QTY"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Type"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("QTY"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Type"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Weight"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("HM(X)"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Commodity Description"));
                        cell.Colspan = 2;
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("NMFC No."));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Class"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);


                        var palletQty = _dbContext.PalletMappings.Count(m => m.ShipmentId == shipmentId);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(palletQty.ToString()));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Pallets"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);

                        var quilts = _dbContext.ShipmentDetails.Where(m => m.ShipmentId == shipmentId).ToList();
                        float weight = default(float);
                        if (quilts.Any())
                        {
                            var quiltSeries = quilts.GroupBy(m => m.Quilt.QuiltSeries).ToList();

                            foreach (var item in quiltSeries)
                            {
                                weight += item.Key.InventoryMappings.Weight * item.Count();
                            }
                        }

                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(quilts.Count.ToString()));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("Quilts"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(weight.ToString()));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("lbs"));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.Colspan = 2;
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.HorizontalAlignment = itextSharp.Element.ALIGN_CENTER;
                        carrierInfoTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(carrierInfoTable);
                        cell.Colspan = 4;
                        table.AddCell(cell);

                        cell = GetTitleCell("Note: Liablity limitation for loss or damage in this shipmemt may be applicable. See 49 USC 14706(c)(1)(A) and (B).", false);
                        cell.Colspan = 4;
                        table.AddCell(cell);
                        var smallFont = itextSharp.FontFactory.GetFont("Verdana", 8);
                        string smallText = "Received, subject to individually determined rates or contracts that have been aggred upon "
                            + "in writing between the carrier and shipper, if applicable otherwise to the rates, classifications and rules "
                            + "that have been established by carrier and available to shipper, on request, and to all applicable states and federal regulations.";
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Paragraph(smallText, smallFont));
                        cell.Colspan = 2;
                        table.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Paragraph("Carrier shall not make delivery of this shipment without payment of charges and all other lawfull fees."));
                        cell.Colspan = 2;
                        table.AddCell(cell);

                        cell = GetTitleCell("Shipper Signature/Date", false);
                        table.AddCell(cell);
                        cell = GetTitleCell("Trailer Loaded", false);
                        table.AddCell(cell);
                        cell = GetTitleCell("Freight Counted", false);
                        table.AddCell(cell);
                        cell = GetTitleCell("Carrier Signature/PickupDate", false);
                        table.AddCell(cell);
                        smallText = "This is certify that the above named materials are properly classified, packaged, marked and labeled, "
                            + "and are in proper condition for transportation according to the applicable regulations of the DOT.";
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Paragraph(smallText, smallFont));

                        table.AddCell(cell);

                        itextSharpPdf.PdfPTable trailerTable = new itextSharpPdf.PdfPTable(1);
                        trailerTable.DefaultCell.Border = itextSharp.Rectangle.NO_BORDER;
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        trailerTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        trailerTable.AddCell(cell);
                        cell = GetCheckboxCell(writer, "Shipper");
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        trailerTable.AddCell(cell);
                        cell = GetCheckboxCell(writer, "Driver");
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        trailerTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        trailerTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(trailerTable);
                        table.AddCell(cell);

                        itextSharpPdf.PdfPTable frieghtTable = new itextSharpPdf.PdfPTable(1);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        frieghtTable.AddCell(cell);
                        cell = GetCheckboxCell(writer, "Shipper");
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        frieghtTable.AddCell(cell);
                        cell = GetCheckboxCell(writer, "Driver/Pallets Said To Contain");
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        frieghtTable.AddCell(cell);
                        cell = GetCheckboxCell(writer, "Driver/Pieces");
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        frieghtTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                        cell.Border = itextSharp.Rectangle.NO_BORDER;
                        frieghtTable.AddCell(cell);
                        cell = new itextSharpPdf.PdfPCell(frieghtTable);
                        table.AddCell(cell);
                        smallText = "Carrier acknowledges receipt of packages and required placards. Carrier certifies "
                            + "emergency response information was made available and/or carrier has the DOT emergency "
                            + "response guidebook or equivalent documentation in the vehicle. Property described above "
                            + "is received in good order, except as noted.";
                        cell = new itextSharpPdf.PdfPCell(new itextSharp.Paragraph(smallText, smallFont));

                        table.AddCell(cell);
                        doc.Add(table);
                        doc.Add(itextSharp.Chunk.NEXTPAGE);
                        var quiltTable = new itextSharpPdf.PdfPTable(5);
                        cell = GetTitleCell("Shipment Quilts Information");
                        cell.Colspan = 5;
                        quiltTable.AddCell(cell);
                        if (quilts.Count > 0)
                        {
                            int mod = quilts.Count % 5;
                            foreach (var quilt in quilts)
                            {
                                cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(quilt.Quilt.SerialNumber));
                                quiltTable.AddCell(cell);
                            }
                            //if (quilts.Count < 5) { mod = 5 - mod; }
                            //for (int i = 0; i < 5-mod; i++)
                            //{
                            cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase(" "));
                            cell.Colspan = 5 - mod;
                            quiltTable.AddCell(cell);
                            //}
                        }
                        else
                        {
                            cell = new itextSharpPdf.PdfPCell(new itextSharp.Phrase("No Information available."));
                            cell.Colspan = 5;
                            quiltTable.AddCell(cell);
                        }
                        doc.Add(quiltTable);

                        doc.Close();
                        pdfByte = stream.ToArray();
                        _baseViewModel.ChangeState($"success", HttpStatusCode.OK, 0, pdfByte);
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return pdfByte;
        }
    }
}


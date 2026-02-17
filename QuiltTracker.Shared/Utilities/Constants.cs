using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.Utilities
{
    public class Constants
    {
        public const int JWT_EXPIRETIME = 6 * 60;

        //Local Storage Names
        public const string AUTH_TOKEN = "authToken";
        public const string TOKEN_EXPIRE = "tokenExpire";
        public const string REFRESH_TOKEN = "refreshToken";
        public const string REFRESH_TOKEN_EXPIRE = "refreshTokenExpire";
        public const string EMAIL_ID = "EmailId";
        public const string USER_FULL_NAME = "UserFullName";
        //public const string EpicoreBaseUrl = "https://kineticpocv02.mjmc.local/KineticStoreFront/api/v2/odata/";
        //public const string EpicoreCustomerUrl = "/Erp.BO.CustomerSvc/Customers";
        public const string EpicoreCustomerUrl = "/api/v2/odata/QSales/BaqSvc/Customers/Data";
        public const string EpicoreCustomerGroupUrl = "/api/v2/odata/QSales/BaqSvc/CustGrups/Data";
        public const string EpicoreShipToUrl = "/api/v2/odata/QSales/BaqSvc/ShipTos/Data";
        public const string EpicoreOrderUrl = "/api/v2/odata/QSales/BaqSvc/Orders/Data";
        public const string EpicoreautomateTranferReceiptUrl = "/api/v2/efx/QSALES/TransferOrderReceiptAutomation/AutomateTransferOrderReceipt";
        public const string EpicoreTransferOrderUrl = "/api/v2/odata/QSales/BaqSvc/TFOrders/Data";
        public const string EpicoreCreateSaleOrderInitialUrl = "/api/v2/odata/";
        public const string EpicoreCreateSaleOrderFinalUrl = "/Erp.BO.SalesOrderSvc/SalesOrders";
        public const string EpicoreTransOrderReceipt = "/Erp.BO.TransOrderReceiptSvc/GetByID";
        public const string EpicoreApiKey = "mGWRm6YkHJXuab03xcKZ7d0vf2DUiSf5DwzCyfeY1jeLE";
        public const string EpicoreCreds = "Quilttracker:Fall2023!";
        public const string ContentType = "ContentType";
        public const string Authorization = "Authorization";
        public const string Basic = "Basic ";
        public const string JsonContentType = "application/json";
        public const string ApiKey = "x-api-key";
        public const string CurrentCompanyHeader = "currentCompany";
        public const string PlantHeader = "plant";
        public const string PlantValue = "CONSIGN";
    }

    public class UserRole
    {
        /*
        MasterAdmin = 1,
        WareHouseUser = 2,
        CompanyAdmin = 3,
        LocationUser = 4
        */
        public const string MasterAdmin = "Master Admin";
        public const string WarehouseUser = "Warehouse User";
        public const string CustomerAdmin = "Customer Admin";
        public const string CustomerManager = "Customer Manager";
        public const string CustomerUser = "Customer User";
        public const string ConsignmentAdmin = "Consignment Admin";
        public const string ConsignmentManager = "Consignment Manager";
        public const string ConsignmentUser = "Consignment User";
        public const string ServiceCenterManager = "Service Center Manager";
        public const string ServiceCenterUser = "Service Center User";
        public const string GlobalCompanyAdmin = "Global Company Admin";
    }
}

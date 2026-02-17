using AutoMapper;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Data.Model.Shipment;
using QuiltTracker.Data.Model.User;
using QuiltTracker.Data.Model.Repair;// Add
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuiltTracker.Shared.ViewModel.DistributionList;
using QuiltTracker.Shared.ViewModel.Help;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuiltTracker.Shared.ViewModel.Order;
using QuiltTracker.Shared.ViewModel.Shipment;
using QuitTracker.Service.Helpers;

namespace QuiltTracker.Api.AutoMapperProfiles
{
    public class QuiltTrackerProfiles : Profile
    {
        public QuiltTrackerProfiles()
        {
            CreateMap<ApplicationIdentityUser, UserBaseViewModel>();
            CreateMap<ApplicationIdentityUser, UserProfileViewModel>();
            CreateMap<ApplicationIdentityUser, UserViewModel>()
                .ForMember(dest => dest.RoleId, options => options.MapFrom(src => (src.UserProperties != null) ? src.UserProperties.RoleId : 0))
                .ForMember(dest => dest.Role, options => options.MapFrom(src => (src.UserProperties != null && src.UserProperties.Role != null) ? src.UserProperties.Role.Name : ""))
                .ForMember(dest => dest.CustGroupId, options => options.MapFrom(src => (src.UserMappings != null && src.UserMappings.CustGroup != null) ? src.UserMappings.CustGroup.Id : 0))
                .ForMember(dest => dest.LocationId, options => options.MapFrom(src => (src.UserMappings != null && src.UserMappings.Location != null) ? src.UserMappings.Location.Id : 0))
                .ForMember(dest => dest.CustomerGroup, options => options.MapFrom(src => (src.UserMappings != null && src.UserMappings.CustGroup != null) ? new GenericViewModel() { Id = src.UserMappings.CustGroup.Id, Name = src.UserMappings.CustGroup.Name } : new()))
                .ForMember(dest => dest.Location, options => options.MapFrom(src => (src.UserMappings != null && src.UserMappings.Location != null) ? new GenericViewModel() { Id = src.UserMappings.Location.Id, Name = (User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager  && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(src.UserMappings.Location.NickName)) ? src.UserMappings.Location.NickName : src.UserMappings.Location.Name } : new()))
                //.ForMember(dest => dest.Company.Name, options => options.MapFrom(src => (src.UserMappings != null && src.UserMappings.CustGroup != null) ? src.UserMappings.CustGroup.Name : ""))
                //.ForMember(dest => dest.Location.Name, options => options.MapFrom(src => (src.UserMappings != null && src.UserMappings.Location != null) ? src.UserMappings.Location.Name : ""))
                ;

            CreateMap<AddUserViewModel, ApplicationIdentityUser>()
                .ForMember(dest => dest.UserName, options => options.MapFrom(src => src.Email))
                .AfterMap((src, dest) =>
                {
                    dest.UserProperties = new UserProperties() { FullName = $"{src.FirstName} {src.LastName}", RoleId = src.RoleId };
                });

            CreateMap<QuiltDefinition, QuiltDefinitionViewModel>();
            CreateMap<AddQuiltDefinitionViewModel, QuiltDefinition>();
            CreateMap<QuiltSize, QuiltSizeViewModel>();
            CreateMap<AddQuiltSizeViewModel, QuiltSize>();
            CreateMap<QuiltConstruction, QuiltConstructionViewModel>();
            CreateMap<AddQuiltConstructionViewModel, QuiltConstruction>();

            CreateMap<Customer, CustomerViewModel>()
                .ForMember(dest => dest.Region, options => options.MapFrom(src => src.Company.Name ?? ""))
                .ForMember(dest => dest.CustomerType, options => options.MapFrom(src => src.CustomerType != null ? src.CustomerType.Name : "")).ReverseMap();
            CreateMap<Customer, CustomerDetailsViewModel>();
            CreateMap<AddCustomerViewModel, Customer>()
                .ReverseMap()
                .ForMember(dest => dest.CityName, options => options.MapFrom(src => (src.City != null) ? src.City.Name : ""))
                .ForMember(dest => dest.StateId, options => options.MapFrom(src => (src.City != null) ? src.City.StateId : 0))
                .ForMember(dest => dest.StateName, options => options.MapFrom(src => (src.City != null) ? (src.City.State != null) ? src.City.State.Name : null : null))
                .ForMember(dest => dest.CountryId, options => options.MapFrom(src => src.CountryId))
                .ForMember(dest => dest.CountryName, options => options.MapFrom(src => (src.Country != null) ? src.Country.Name : ""))
                /*.ForMember(dest => dest.OrderDetails, options => options.MapFrom(src => src.Orders.FirstOrDefault()))*/;

            CreateMap<AddCustomerViewModel, CustGroup>()
                .ReverseMap()
                .ForMember(dest => dest.CityName, options => options.MapFrom(src => (src.City != null) ? src.City.Name : ""))
                .ForMember(dest => dest.StateId, options => options.MapFrom(src => (src.City != null) ? src.City.StateId : 0))
                .ForMember(dest => dest.StateName, options => options.MapFrom(src => (src.City != null) ? (src.City.State != null) ? src.City.State.Name : null : null))
                .ForMember(dest => dest.CountryId, options => options.MapFrom(src => src.CountryId))
                .ForMember(dest => dest.CountryName, options => options.MapFrom(src => (src.Country != null) ? src.Country.Name : ""));

            CreateMap<Order, OrderViewModel>()
                .ForMember(dest => dest.QuiltTypes, options => options.MapFrom(src => (src.OrderInfo != null) ? string.Join(", ", src.OrderInfo.Select(x => x.QuiltType.Type).Distinct()) : ""))
                .ForMember(dest => dest.NickNameId, options => options.MapFrom(src => (src.OrderNickName != null) ? src.OrderNickNameId : 0))
                .ForMember(dest => dest.NickName, options => options.MapFrom(src => (src.OrderNickName != null) ? src.OrderNickName.NickName : ""))
                .ReverseMap();
            CreateMap<AddOrderViewModel, Order>()
                .ReverseMap()
                .ForMember(dest => dest.QuiltTypes, options => options.MapFrom(src => (src.OrderInfo != null) ? string.Join(", ", src.OrderInfo.Select(x => x.QuiltType.Type).Distinct()) : ""));
            CreateMap<OrderType, OrderTypeViewModel>().ReverseMap();
            CreateMap<OrderStatus, OrderStatusViewModel>().ReverseMap();
            CreateMap<OrderInfo, OrderInfoViewModel>()
                .ReverseMap();

            CreateMap<ThirdPartyBilling, ThirdPartyBillingViewModel>()
                .ForMember(dest => dest.CityName, options => options.MapFrom(src => (src.City != null) ? src.City.Name : ""))
                .ForMember(dest => dest.StateId, options => options.MapFrom(src => (src.City != null) ? src.City.StateId : 0))
                .ForMember(dest => dest.StateName, options => options.MapFrom(src => (src.City != null) ? (src.City.State != null) ? src.City.State.Name : null : null))
                .ForMember(dest => dest.CountryId, options => options.MapFrom(src => (src.City != null) ? (src.City.State != null) ? src.City.State.CountryId : 0 : 0))
                .ForMember(dest => dest.CountryName, options => options.MapFrom(src => (src.City != null) ? (src.City.State != null) ? (src.City.State.Country != null) ? src.City.State.Country.Name : null : null : null))
                .ReverseMap()
                .ForMember(dest => dest.City, options => options.Ignore());

            CreateMap<FAQ, FAQViewModel>().ReverseMap();


            CreateMap<DistributionList, DistributionListViewModel>()
                .ForMember(dest => dest.DistributionListMembers, options => options.MapFrom(src => src.DistributionListMembers.Where(m => !m.isDeleted)))
                .ReverseMap();
            CreateMap<AddDistributionListViewModel, DistributionList>().ReverseMap();
            CreateMap<DistributionListMember, DistributionListMemberViewModel>().ReverseMap();
            CreateMap<AddDistributionListMemberViewModel, DistributionListMember>().ReverseMap();
            CreateMap<EmailScenario, GenericViewModel>().ReverseMap();

            CreateMap<Carrier, CarrierViewModel>().ReverseMap();
            CreateMap<AddCarrierViewModel, Carrier>().ReverseMap();

            CreateMap<Country, GenericViewModel>().ReverseMap();
            CreateMap<State, GenericViewModel>().ReverseMap();
            CreateMap<State, StateViewModel>().ReverseMap();
            CreateMap<LocationType, GenericViewModel>().ReverseMap();
            CreateMap<City, CityViewModel>().ReverseMap();
            CreateMap<Location, LocationViewModel>()
              .ForMember(dest => dest.LocationTypeId, options => options.MapFrom(src => (src.LocationType != null) ? src.LocationType.Id : 0))
              .ForMember(dest => dest.LocationType, options => options.MapFrom(src => (src.LocationType != null) ? src.LocationType.Name : ""))
              .ForMember(dest => dest.IsConsigned, options => options.MapFrom(src => src.IsConsigned))
              .ForMember(dest => dest.Region, options => options.MapFrom(src => (src.Company != null) ? src.Company.Name : ""))
              .ForMember(dest => dest.RegionId, options => options.MapFrom(src => (src.Company != null) ? src.Company.Id : 0))
              .ForMember(dest => dest.StateId, options => options.MapFrom(src => (src.State != null) ? src.State.Id : 0))
              .ForMember(dest => dest.State, options => options.MapFrom(src => (src.State != null) ? src.State.Name : ""))
              .ForMember(dest => dest.CountryId, options => options.MapFrom(src => src.CountryId))
              .ForMember(dest => dest.Country, options => options.MapFrom(src => src.Country != null ? src.Country.Name : ""))
              .ForPath(dest => dest.LocationPartyModel.Name, options => options.MapFrom(src => src.LocationPartyName))
              .ForPath(dest => dest.CustomerGroupId, options => options.MapFrom(src => src.Customer != null ? src.Customer.CustGroupId : 0))
              .ForPath(dest => dest.LocationPartyModel.PhoneNumber, options => options.MapFrom(src => src.LocationPartyPhoneNumber));
            CreateMap<Location, LocationForDashboardViewModel>()
              .ForMember(dest => dest.LocationTypeId, options => options.MapFrom(src => (src.LocationType != null) ? src.LocationType.Id : 0))
              .ForMember(dest => dest.LocationType, options => options.MapFrom(src => (src.LocationType != null) ? src.LocationType.Name : ""))
              .ForMember(dest => dest.StateId, options => options.MapFrom(src => (src.State != null) ? src.State.Id : 0))
              .ForMember(dest => dest.State, options => options.MapFrom(src => (src.State != null) ? src.State.Name : ""))
              .ForMember(dest => dest.CountryId, options => options.MapFrom(src => src.CountryId))
              .ForMember(dest => dest.Country, options => options.MapFrom(src => src.Country != null ? src.Country.Name : ""))
              .ForPath(dest => dest.LocationPartyModel.Name, options => options.MapFrom(src => src.LocationPartyName))
              .ForPath(dest => dest.LocationPartyModel.PhoneNumber, options => options.MapFrom(src => src.LocationPartyPhoneNumber));
            CreateMap<AddLocationViewModel, Location>()
              .ForMember(dest => dest.LocationPartyName, options => options.MapFrom(src => (src.LocationPartyModel != null) ? src.LocationPartyModel.Name : ""))
              .ForMember(dest => dest.LocationPartyPhoneNumber, options => options.MapFrom(src => (src.LocationPartyModel != null) ? src.LocationPartyModel.PhoneNumber : ""));
            CreateMap<QuiltType, QuiltTypeViewModel>();
            CreateMap<QuiltStatus, QuiltStatusViewModel>();
            CreateMap<RepairType, RepairTypeVM>();// ADD
            CreateMap<Quilt, QuiltViewModel>()
                 .ForMember(dest => dest.QuiltStatus, options => options.MapFrom(src => (src.QuiltStatus != null) ? src.QuiltStatus.Status : ""))
                 .ForMember(dest => dest.RetiredStatus, options => options.MapFrom(src => (src.QuiltStatus.Status == "Retired" && src.RetiredStatus != null) ? src.RetiredStatus.Status : ""))
                 .ForMember(dest => dest.QuiltType, options => options.MapFrom(src => (src.QuiltType != null) ? src.QuiltType.Type : ""))
                 .ForMember(dest => dest.MasterQuiltTypeId, options => options.MapFrom(src => (src.QuiltType != null) ? src.QuiltType.MasterQuiltTypeId : 0))
                 .ForMember(dest => dest.MasterQuiltType, options => options.MapFrom(src => (src.QuiltType != null) ? (src.QuiltType.MasterQuiltType != null) ? src.QuiltType.MasterQuiltType.Type : "" : ""))
                  .ForMember(dest => dest.LocationName, options => options.MapFrom(src => (src.LocationId != null) ? src.Location.Name : ""))
                 .ForMember(dest => dest.PrivateToCustomer, options => options.MapFrom(src => (src.IsPrivate && src.Customer != null && src.Customer.SpecialCustomer) ? src.Customer.Name : ""));
            CreateMap<Pallet, PalletViewModel>()
                 .ForMember(dest => dest.PalletStatusId, options => options.MapFrom(src => (src.PalletStatus != null) ? src.PalletStatus.Id : 0))
                 .ForMember(dest => dest.TotalQuilts, options => options.MapFrom(src => (src.IsMockPallet.HasValue && src.IsMockPallet.Value) ? src.TotalQuilts : src.Quilts != null ? src.Quilts.Count : 0))
                 //.ForMember(dest => dest.PalletStatus, options => options.MapFrom(src => (src.PalletStatus != null && src.PalletStatusId == 1) ? "Onhand" : ""))
                 .ForMember(dest => dest.PalletStatus, options => options.MapFrom(src => (src.PalletStatus != null) ? src.PalletStatus.Status : ""))
                 .ForMember(dest => dest.IsMockPallet, options => options.MapFrom(src => (src.IsMockPallet != null) ? "True" : "False"));
            CreateMap<AddPalletViewModel, Pallet>();
            CreateMap<AddShipmentViewModel, Shipment>();
            CreateMap<ReportType, GenericViewModel>().ReverseMap();
            CreateMap<Customer, ArchivedCustomerReports>()
                .ForMember(dest => dest.ArchivedDate, options => options.MapFrom(src => src.UpdatedDate))
                .ForMember(dest => dest.NumberOfOrders, options => options.MapFrom(src => src.Orders.Count()))
                .ForMember(dest => dest.CustomerId, options => options.MapFrom(src => src.Id))
                .ForMember(dest => dest.CustomerNumber, options => options.MapFrom(src => src.CustomerNumber))
                .ForMember(dest => dest.CustomerName, options => options.MapFrom(src => src.Name))
                .ForMember(dest => dest.PhoneNo, options => options.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.State, options => options.MapFrom(src => src.City.State.Name))
                .ForMember(dest => dest.Country, options => options.MapFrom(src => src.City.State.Country.Name))
                .ForMember(dest => dest.PhoneNo, options => options.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Id, options => options.MapFrom(src => src.Id))
                .ForMember(dest => dest.City, options => options.MapFrom(src => src.City.Name));
            CreateMap<QuiltMappings, ShipmentByCustomerViewModel>().ReverseMap();
            CreateMap<QuiltSeries, QuiltSeriesViewModel>()
                .ForMember(dest => dest.PartNumber, options => options.MapFrom(src => src.InventoryMappings.PartNumber));
            CreateMap<InventoryMappings, GenerateQuiltSeriesViewModel>()
                .ForMember(dest => dest.PartNumberId, options => options.MapFrom(src => src.Id))
                .ForMember(dest => dest.PartNumber, options => options.MapFrom(src => src.PartNumber))
                .ForMember(dest => dest.QuiltTypeId, options => options.MapFrom(src => src.QuiltDefinition.Id))
                .ForMember(dest => dest.QuiltConstructionId, options => options.MapFrom(src => src.QuiltConstruction.Id))
                .ForMember(dest => dest.QuiltSizeId, options => options.MapFrom(src => src.QuiltSize.Id))
                .ForMember(dest => dest.CustomerFacingDescription, options => options.MapFrom(src => src.CustomerFacingDescription));
            CreateMap<Customer, CustomerHistoryViewModel>();
            CreateMap<QuiltMappings, QuiltTotalDataViewModel>().ReverseMap();
            CreateMap<Quilt, QuiltPalletDetailsViewModel>()
                .ForMember(dest => dest.TypeId, options => options.MapFrom(src => src.QuiltTypeId))
                .ForMember(dest => dest.Type, options => options.MapFrom(src => src.QuiltType.Type))
                .ForMember(dest => dest.StatusId, options => options.MapFrom(src => src.QuiltStatusId))
                .ForMember(dest => dest.Status, options => options.MapFrom(src => src.QuiltStatus.Status))
                .ForMember(dest => dest.Status, options => options.MapFrom(src => src.QuiltStatus.Status))
                .ForMember(dest => dest.Status, options => options.MapFrom(src => src.QuiltStatus.Status))
                .ForMember(dest => dest.MasterQuiltTypeId, options => options.MapFrom(src => (src.QuiltType != null) ? src.QuiltType.MasterQuiltTypeId : 0));
            CreateMap<Customer, CustomerHistoryViewModel>().ReverseMap();
            CreateMap<ReportType, GenericViewModel>().ReverseMap();
            CreateMap<QuiltLocation, InventoryViewModel>()
                .ForMember(dest => dest.QuiltSerialNumber, opt => opt.MapFrom(item => (item.Quilt != null) ? item.Quilt.SerialNumber : ""))
                .ForMember(dest => dest.QuiltStatusId, opt => opt.MapFrom(item => item.Quilt.QuiltStatusId))
                .ForMember(dest => dest.QuiltStatus, opt => opt.MapFrom(item => item.Quilt.QuiltStatus.Status))
                .ForMember(dest => dest.LocationId, opt => opt.MapFrom(item => (item.CurrentLocation != null) ? item.CurrentLocation.Id : 0))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(item => (item.CurrentLocation != null) ? item.CurrentLocation.Name : ""))
                .ForMember(dest => dest.PalletNumber, opt => opt.MapFrom(item => (item.Quilt != null) ? item.Quilt.Pallet != null ? item.Quilt.Pallet.SerialNumber : "" : ""))
                //.ForMember(dest => dest.ShipDate, opt => opt.MapFrom(item => (item.Shipment != null && item.Shipment.ShipmentDetails != null) ? item.Shipment.ShipmentDetails.First().ShipDate : ""))
                //.ForMember(dest => dest.ReceiveDate, opt => opt.MapFrom(item => (item.Shipment != null && item.Shipment.ShipmentDetails != null) ? item.Shipment.ShipmentDetails.First().ReceiveDate : ""))
                ;
            CreateMap<LocationThreshold, LocationThresholdModel>()
                .ForMember(dest => dest.Id, options => options.MapFrom(src => src.Id))
               .ForMember(dest => dest.InventoryId, options => options.MapFrom(src => src.InventoryId))
               .ForMember(dest => dest.Quantity, options => options.MapFrom(src => src.Quantity))
               .ForMember(dest => dest.ThresholdValue, options => options.MapFrom(src => src.ThresholdValue))
               .ForMember(dest => dest.LocationId, options => options.MapFrom(src => src.LocationId))
               .ReverseMap();
            CreateMap<ReplenishedOrder, ReplenishedOrderModel>()
               .ForMember(dest => dest.ThresholdId, options => options.MapFrom(src => src.ThresholdId))
               .ForMember(dest => dest.UserId, options => options.MapFrom(src => src.UserId))
               .ForMember(dest => dest.CreatedDate, options => options.MapFrom(src => src.CreatedDate))
               .ForMember(dest => dest.IsAccepted, options => options.MapFrom(src => src.IsAccepted))
               .ReverseMap();
            CreateMap<CustGroup, CustGroupViewModel>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => (src.City != null && src.City.State != null && src.Country != null) ?
                    $"{src.City.Name}, {src.City.State.Name}, {src.Country.Name}" : null))
                .ReverseMap();


        }
    }
}


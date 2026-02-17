using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model.History;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.IServices;

namespace QuitTracker.Service.Services
{
    public class QuiltMovementHistoryService : IQuiltMovementHistoryService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        public QuiltMovementHistoryService(QTDBContext dbContext, IMapper mapper, BaseViewModel baseViewModel)
        {
            this._dbContext = dbContext;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }

        public async Task AddQuiltMovementHistory()
        {
            var customers = await _dbContext.Customers.Where(c => !c.isDeleted && c.Active).ToListAsync();
            var quiltLocationAndShipment = await (from qt in _dbContext.QuiltLocations
                                                  join s in _dbContext.Shipments.Include(m => m.ShipmentDetails) on qt.ShipmentId equals s.Id into sd_jointable
                                                  from sh in sd_jointable.DefaultIfEmpty()
                                                  join o in _dbContext.Orders on qt.Order.Id equals o.Id
                                                  join q in _dbContext.Quilts on qt.Quilt.Id equals q.Id
                                                  join qtp in _dbContext.QuiltTypes on q.QuiltTypeId equals qtp.Id
                                                  where qt.Active && !qt.isDeleted
                                                  select new
                                                  {
                                                      quiltLocation = qt,
                                                      shipment = sh,
                                                      order = o,
                                                      quilt = q,
                                                      quiltType = qtp
                                                  }).ToListAsync();
            var todayDateTime = DateTime.UtcNow.AddDays(-1).Date;
            List<QuiltMovementHistory> quiltMovementHistory = new();
            List<CustomerInventoryHistory> customerQuiltHistory = new();
            foreach (var customer in customers)
            {
                var locations = await _dbContext.Locations.Where(l => l.CustomerId == customer.Id && !l.isDeleted && l.Active).ToListAsync();
                foreach (var location in locations)
                {
                    var quiltLocationAndShipmentByLocation = quiltLocationAndShipment.Where(q => (q.quiltLocation.CurrentLocation != null &&
                    q.quiltLocation.CurrentLocation.Id == location.Id && q.quiltLocation.QuiltStatusId == (int)InventoryStatusEnum.Received
                    && q.quiltLocation.Active) || (q.shipment != null && (q.shipment.SourceId == location.Id || q.shipment.DestinationId == location.Id)));
                    if (quiltLocationAndShipmentByLocation != null)
                    {
                        //var outboundShipment = await (from sd in _dbContext.ShipmentDetails
                        //                              join s in _dbContext.Shipments on sd.ShipmentId equals s.Id
                        //                              where s.SourceId == location.Id && sd.QuiltStatusId == (int)QuiltPalletStatusEnum.Shipped
                        //                              select sd
                        //                         ).ToListAsync();
                        //var inboundShipment = await (from sd in _dbContext.ShipmentDetails
                        //                             join s in _dbContext.Shipments on sd.ShipmentId equals s.Id
                        //                             where s.DestinationId == location.Id && sd.QuiltStatusId == (int)QuiltPalletStatusEnum.Shipped
                        //                             select sd
                        //                          ).ToListAsync();
                        //var outboundShipmentIds = outboundShipment.GroupBy(m => m.ShipmentId).Select(g => g.Key).ToList();
                        //var inboundShipmentIds = inboundShipment.GroupBy(m => m.ShipmentId).Select(g => g.Key).ToList();

                        var outboundShipmentIds = quiltLocationAndShipmentByLocation.Where(m => m.shipment != null && m.shipment.SourceId == location.Id
                         && m.quiltLocation.QuiltStatusId == (int)InventoryStatusEnum.Shipped).GroupBy(m => m.shipment.Id).Select(g => g.Key).ToList();

                        var inboundShipmentIds = quiltLocationAndShipmentByLocation.Where(m => m.shipment != null && m.shipment.DestinationId == location.Id
                         && m.quiltLocation.QuiltStatusId == (int)InventoryStatusEnum.Shipped).GroupBy(m => m.shipment.Id).Select(g => g.Key).ToList();
                        //var outboundShipmentIds = await (from sd in _dbContext.ShipmentDetails
                        //                                 join s in _dbContext.Shipments on sd.ShipmentId equals s.Id
                        //                                 where s.SourceId == location.Id && sd.QuiltStatusId == 2
                        //                                 group sd by sd.ShipmentId into g
                        //                                 select g.Key
                        //                         ).ToListAsync();
                        //var inboundShipmentIds = await (from sd in _dbContext.ShipmentDetails
                        //                                join s in _dbContext.Shipments on sd.ShipmentId equals s.Id
                        //                                where s.DestinationId == location.Id && sd.QuiltStatusId == 2
                        //                                group sd by sd.ShipmentId into g
                        //                                select g.Key
                        //                          ).ToListAsync();

                        var onhandQuilts = quiltLocationAndShipmentByLocation.Where(m => m.quiltLocation.CurrentLocation != null && m.quiltLocation.LocationId == location.Id);
                        if (onhandQuilts.Any())
                        {
                            foreach (var item in onhandQuilts)
                            {
                                CustomerInventoryHistory model = new CustomerInventoryHistory();
                                model.CustomerId = customer.Id;
                                model.LocationId = location.Id;
                                model.QuiltId = item.quilt.Id;
                                model.MovementTypeId = 3;
                                model.Date = todayDateTime;
                                model.OrderType = (int)item.quiltLocation.Order.OrderTypeId;
                                if (!IsCustomerInventoryExist(model))
                                {
                                    customerQuiltHistory.Add(model);
                                }
                            }
                        }
                        var outboundQuilts = quiltLocationAndShipmentByLocation.Where(q => q.shipment != null && q.shipment.SourceId == location.Id && q.quiltLocation.QuiltStatusId == (int)InventoryStatusEnum.Shipped).ToList();
                        foreach (var item in outboundQuilts)
                        {
                            CustomerInventoryHistory model = new CustomerInventoryHistory();
                            model.CustomerId = customer.Id;
                            model.LocationId = item.shipment.SourceId;
                            model.LocationId2 = item.shipment.DestinationId;
                            model.QuiltId = item.quilt.Id;
                            model.MovementTypeId = 2;
                            model.Date = todayDateTime;
                            model.OrderType = (int)item.quiltLocation.Order.OrderTypeId;
                            if (!IsCustomerInventoryExist(model))
                            {
                                customerQuiltHistory.Add(model);
                            }
                        }
                        var inboundQuilts = quiltLocationAndShipmentByLocation.Where(q => q.shipment != null && q.shipment.DestinationId == location.Id && q.quiltLocation.QuiltStatusId == (int)InventoryStatusEnum.Shipped).ToList(); ;
                        foreach (var item in inboundQuilts)
                        {
                            CustomerInventoryHistory model = new CustomerInventoryHistory();
                            model.CustomerId = customer.Id;
                            model.LocationId = item.shipment.SourceId;
                            model.LocationId2 = item.shipment.DestinationId;
                            model.QuiltId = item.quilt.Id;
                            model.MovementTypeId = 1;
                            model.Date = todayDateTime;
                            model.OrderType = (int)item.quiltLocation.Order.OrderTypeId;
                            if (!IsCustomerInventoryExist(model))
                            {
                                customerQuiltHistory.Add(model);
                            }
                        }
                        var gdata = quiltLocationAndShipmentByLocation.GroupBy(g => new { g.order.OrderTypeId, g.quiltType }).Select(q => new
                        {
                            q.Key.OrderTypeId,
                            QuiltType = q.Key.quiltType,
                            Onhand = q.Count(m => m.quiltLocation.CurrentLocation != null && m.quiltLocation.LocationId == location.Id),
                            Inbound = q.Count(m => m.quiltLocation.CurrentLocation == null && m.shipment != null && inboundShipmentIds.Contains(m.shipment.Id)),
                            Outbound = q.Count(m => m.quiltLocation.CurrentLocation == null && m.shipment != null && outboundShipmentIds.Contains(m.shipment.Id)),
                        }).ToList();
                        foreach (var data in gdata)
                        {
                            if (data.Onhand > 0 || data.Inbound > 0 || data.Outbound > 0)
                            {
                                QuiltMovementHistory model = new QuiltMovementHistory();
                                model.Customer = customer;
                                model.Location = location;
                                model.QuiltType = data.QuiltType;
                                model.OrderTypeId = data.OrderTypeId.Value;
                                model.Onhand = data.Onhand;
                                model.Inbound = data.Inbound;
                                model.Outbound = data.Outbound;
                                model.Date = todayDateTime;
                                quiltMovementHistory.Add(model);
                            }
                        }
                    }
                }
            }
            _dbContext.CustomerInventoryHistory.AddRange(customerQuiltHistory);
            _dbContext.QuiltMovementHistories.AddRange(quiltMovementHistory);
            _dbContext.SaveChanges();
        }

        private bool IsCustomerInventoryExist(CustomerInventoryHistory model)
        {
            return _dbContext.CustomerInventoryHistory.Any(l => l.CustomerId == model.CustomerId && l.LocationId == model.LocationId && l.Date.Date == model.Date.Date && l.MovementTypeId == model.MovementTypeId && l.QuiltId == model.QuiltId && l.OrderType == model.OrderType);

        }
    }

}

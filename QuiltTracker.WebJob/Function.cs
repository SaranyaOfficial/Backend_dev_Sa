using Microsoft.Extensions.Hosting;
using QuitTracker.Service.IServices;

namespace QuiltTracker.WebJob
{
    public class Function : IHostedService
    {
        private readonly IQuiltMovementHistoryService _webJobService;
        private readonly IShipmentService _shipmentService;
        private readonly IReportsService _reportsService;

        public Function(IQuiltMovementHistoryService webJobService, IShipmentService shipmentService, IReportsService reportsService)
        {
            _webJobService = webJobService;
            _shipmentService = shipmentService;
            _reportsService = reportsService;
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            Console.WriteLine($"AddQuiltMovementHistory start at {DateTime.UtcNow.ToString()}");
            try
            {
                await _webJobService.AddQuiltMovementHistory();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AddQuiltMovementHistory exception at {DateTime.UtcNow.ToString()} with Message :: {ex.StackTrace}");
            }

            Console.WriteLine($"SendShipmentETABreachMail start at {DateTime.UtcNow.ToString()}");
            try
            {
                //await _shipmentService.SendShipmentETABreachMail();
            }

            catch (Exception ex)
            {
                Console.WriteLine($"SendShipmentETABreachMail exception at {DateTime.UtcNow.ToString()} with Message :: {ex.StackTrace}");
            }

            //Console.WriteLine($"AddQuiltReportHistory start at {DateTime.UtcNow.ToString()}");
            //try
            //{
            //    await _reportsService.AddQuiltReportHistory();
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"AddQuiltReportHistory exception at {DateTime.UtcNow.ToString()} with Message :: {ex.StackTrace}");
            //}
            throw new HostingStopException();
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
            throw new NotImplementedException();
        }
    }
    public class HostingStopException : Exception
    {
    }

}


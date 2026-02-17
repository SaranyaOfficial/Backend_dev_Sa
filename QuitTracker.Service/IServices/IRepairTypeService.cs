using QuiltTracker.Data.Model.Repair;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuitTracker.Service.IServices
{
    public interface IRepairTypeService
    {
        Task<List<RepairType>> GetAllRepairTypesAsync();
    }
}

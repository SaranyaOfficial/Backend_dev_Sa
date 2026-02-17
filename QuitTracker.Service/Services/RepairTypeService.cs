using QuiltTracker.Data;
using QuiltTracker.Data.Model.Repair;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using QuitTracker.Service.IServices;

namespace QuiltTracker.Service.Services
{
    public class RepairTypeService : IRepairTypeService
    {
        private readonly QTDBContext _dbContext;

        public RepairTypeService(QTDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<RepairType>> GetAllRepairTypesAsync()
        {
            return await _dbContext.RepairTypes
                .Where(rt => rt.IsActive)
                .ToListAsync();
        }
    }
}
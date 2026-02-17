namespace QuitTracker.Service.IServices
{
    public interface IParameterValidatorService
    {
        bool ValidateRolePermissions(int roleId);
        bool ValidateParameters(List<int>? cusIds = null, List<int>? locatIds = null, List<int>? regIds = null, List<int>? custGroupIds = null);
        bool ValidateUsers(int userId);
        bool ValidateLocationTypeUsers(int locationTypeId);
        bool ValidateLocationIds(int locationId);
        bool ValidateLocationForRole(List<int?> locationIds);
    }
}
using KYCWebApi.Models.Models;


namespace KYCWebApi.DataAccess.Data.ToleData
{
    public interface IToleData
    {
        Task<IEnumerable<Tole>> GetAllToleByWardId(int wardId);
    }
}

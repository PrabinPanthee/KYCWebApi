using KYCWebApi.Models.Models;

namespace KYCWebApi.DataAccess.Data.ProvinceData
{
    public interface IProvinceData
    {
        Task<IEnumerable<Province>> GetAll();
    }
}

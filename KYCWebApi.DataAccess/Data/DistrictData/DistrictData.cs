

using KYCWebApi.DataAccess.DataBaseAcsess;
using KYCWebApi.Models.Models;

namespace KYCWebApi.DataAccess.Data.DistrictData
{
    public class DistrictData : IDistrictData
    {
        private readonly IDataBaseAccess _db;
        public DistrictData(IDataBaseAccess db)
        {
            _db = db;
        }
        public async Task<IEnumerable<District>> GetDistrictsByProvinceId(int provinceId)
        {
            return await _db.LoadData<District, dynamic>("spDistrict_GetAllBYProvinceId", new {provinceId });
        }

    }
    
}

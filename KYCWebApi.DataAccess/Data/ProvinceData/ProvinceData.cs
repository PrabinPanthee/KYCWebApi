using KYCWebApi.DataAccess.DataBaseAcsess;
using KYCWebApi.Models.Models;


namespace KYCWebApi.DataAccess.Data.ProvinceData
{
    public class ProvinceData : IProvinceData
    {
        private readonly IDataBaseAccess _db;
        public ProvinceData(IDataBaseAccess db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Province>> GetAll()
        {
            return await _db.LoadData<Province, dynamic>("spProvince_GetAll", new { });
        }
    }
}

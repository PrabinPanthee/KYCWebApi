using KYCWebApi.DataAccess.DataBaseAcsess;
using KYCWebApi.Models.Models;

namespace KYCWebApi.DataAccess.Data.WardData
{
    public class WardData : IWardData
    {
        private readonly IDataBaseAccess _db;
        public WardData(IDataBaseAccess db)
        {
            _db = db;
        }
        public async Task<IEnumerable<Ward>> GetAllWardsByMunicipalityId(int municipalityId)
        {
            return await _db.LoadData<Ward, dynamic>(storedProcedure: "spWard_GetAllByMunicipalityId",
                new { MunicipalityId = municipalityId });
        }
    }
}

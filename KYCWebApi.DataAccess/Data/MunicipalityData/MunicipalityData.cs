using KYCWebApi.DataAccess.DataBaseAcsess;
using KYCWebApi.Models.Models;


namespace KYCWebApi.DataAccess.Data.MunicipalityData
{
   
    
    public class MunicipalityData : IMunicipalityData
    {
        private readonly IDataBaseAccess _db;

        public MunicipalityData(IDataBaseAccess db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Municipality>> GetAllMunicipalityByDistrictId(int districtId)
        {
            return await _db.LoadData<Municipality, dynamic>(
                "spMunicipality_GetByDIstrictId",
                new { DistrictId = districtId });
        }
    }
}

using KYCWebApi.Models.Models;


namespace KYCWebApi.DataAccess.Data.MunicipalityData
{
    public interface IMunicipalityData
    {
        Task<IEnumerable<Municipality>> GetAllMunicipalityByDistrictId(int districtId);
    }
}

using KYCWebApi.DataAccess.DataBaseAcsess;
using KYCWebApi.Models.DTOs;
using KYCWebApi.Models.Models;
using KYCWebApi.Models.ViewModels;


namespace KYCWebApi.DataAccess.Data.KYCData
{
    public class KYCData : IKYCData
    {
        private readonly IDataBaseAccess _db;

        public KYCData(IDataBaseAccess db)
        {
            _db = db;
        }

        public async Task Create(KYCCreateDTO createDTO)
        {
            await _db.SaveData<dynamic>(storedProcedure: "spKYC_Create", new
            {
                createDTO.CustomerName,
                createDTO.DateOfBirth,
                createDTO.PhoneNumber,
                createDTO.Gender,
                createDTO.ProvinceId,
                createDTO.DistrictId,
                createDTO.MunicipalityId,
                createDTO.WardId,
                createDTO.ToleId
            });
        }

        public async Task Delete(int KycId)
        {
            await _db.SaveData<dynamic>(storedProcedure: "spKYC_Delete", new { KycId });
        }

        public async Task<IEnumerable<KycVM>> GetAll()
        {
            return await _db.LoadData<KycVM,dynamic>(storedProcedure: "spKYC_GetAll", new { });
        }

        public async Task<KYC?> GetById(int KycId)
        {
            var result = await _db.LoadData<KYC, dynamic>(storedProcedure: "spKYC_GetById", new {KycId});
            return result.FirstOrDefault();

        }

        public async Task Update(KYC kyc)
        {
            await _db.SaveData<dynamic>(storedProcedure: "spKYC_Update", new
            {
                kyc.KycId,
                kyc.CustomerName,
                kyc.DateOfBirth,
                kyc.PhoneNumber,
                kyc.Gender,
                kyc.ProvinceId,
                kyc.DistrictId,
                kyc.MunicipalityId,
                kyc.WardId,
                kyc.ToleId
            });
        }
    }
}

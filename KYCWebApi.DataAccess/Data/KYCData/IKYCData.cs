
using KYCWebApi.Models.DTOs;
using KYCWebApi.Models.Models;
using KYCWebApi.Models.ViewModels;

namespace KYCWebApi.DataAccess.Data.KYCData
{
    public interface IKYCData
    {
        Task<IEnumerable<KycVM>> GetAll();
        Task<KYC> GetById(int KycId);

        Task Create(KYCCreateDTO createDTO);
        Task Update(KYC kyc);

        Task Delete(int KycId);
    }
}

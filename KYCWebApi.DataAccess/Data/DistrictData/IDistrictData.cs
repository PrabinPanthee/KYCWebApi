using KYCWebApi.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KYCWebApi.DataAccess.Data.DistrictData
{
    public interface IDistrictData
    {
        Task<IEnumerable<District>> GetDistrictsByProvinceId(int provinceId);
    }
}

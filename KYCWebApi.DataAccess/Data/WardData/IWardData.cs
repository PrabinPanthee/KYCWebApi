using KYCWebApi.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KYCWebApi.DataAccess.Data.WardData
{
    public interface IWardData
    {
        Task<IEnumerable<Ward>> GetAllWardsByMunicipalityId(int municipalityId);
    }
}

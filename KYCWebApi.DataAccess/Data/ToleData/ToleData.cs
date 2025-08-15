using KYCWebApi.DataAccess.DataBaseAcsess;
using KYCWebApi.Models.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KYCWebApi.DataAccess.Data.ToleData
{
    public class ToleData : IToleData
    {
        private readonly IDataBaseAccess _db;

        public ToleData(IDataBaseAccess db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Tole>> GetAllToleByWardId(int wardId)
        {
            return await _db.LoadData<Tole, dynamic>(storedProcedure: "spTole_GetAllByWardId", new {wardId});
        }
    }
}

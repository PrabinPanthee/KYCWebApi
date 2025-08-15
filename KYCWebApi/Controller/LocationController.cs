using KYCWebApi.DataAccess.Data.DistrictData;
using KYCWebApi.DataAccess.Data.MunicipalityData;
using KYCWebApi.DataAccess.Data.ProvinceData;
using KYCWebApi.DataAccess.Data.ToleData;
using KYCWebApi.DataAccess.Data.WardData;
using Microsoft.AspNetCore.Mvc;

namespace KYCWebApi.Controller
{
    [ApiController]
    [Route("api/location")]
    public class LocationController : ControllerBase
    {
        private readonly IProvinceData _provinceData;
        private readonly IDistrictData _districtData;
        private readonly IMunicipalityData _municipalityData;
        private readonly IWardData _wardData;
        private readonly IToleData _toleData;

        public LocationController(IProvinceData provinceData, IDistrictData districtData, IMunicipalityData municipalityData, IWardData wardData, IToleData toleData)
        {
            _provinceData = provinceData;
            _districtData = districtData;
            _municipalityData = municipalityData;
            _wardData = wardData;
            _toleData = toleData;
        }
        [HttpGet("provinces")]

        public async Task<IActionResult> GetProvinces()
        {
            try
            {
                var provinces = await _provinceData.GetAll();
                Console.WriteLine(provinces);
                return Ok(provinces);
            }catch(Exception e)
            {
                Console.WriteLine(e.Message);
                return StatusCode(500,"Internal server error");
            }
           
        }

        [HttpGet("districts/{provinceId}")]
        public async Task<IActionResult> GetDistricts(int provinceId)
        {
            var districts = await _districtData.GetDistrictsByProvinceId(provinceId);
            return Ok(districts);
        }

        [HttpGet("municipalities/{districtId}")]

        public async Task<IActionResult> GetMunicipalities(int districtId)
        {
            var municipalities = await _municipalityData.GetAllMunicipalityByDistrictId(districtId);
            return Ok(municipalities);
        }

        [HttpGet("wards/{municipalityId}")]

        public async Task<IActionResult> GetWards(int municipalityId)
        {
            var wards = await _wardData.GetAllWardsByMunicipalityId(municipalityId);
            return Ok(wards);
        }

        [HttpGet("tole/{wardId}")]
        public async Task<IActionResult> GetToles(int wardId)
        {
            var toles = await _toleData.GetAllToleByWardId(wardId);
            return Ok(toles);

        }
    }
}

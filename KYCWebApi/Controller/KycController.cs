using KYCWebApi.DataAccess.Data.KYCData;
using KYCWebApi.Models.DTOs;
using KYCWebApi.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace KYCWebApi.Controller
{
    [ApiController]
    [Route("api/kyc")]
    public class KycController : ControllerBase
    {
        private readonly IKYCData _kycData;

        public KycController(IKYCData kycData)
        {
            _kycData = kycData;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllKyc()
        {
            var kycList = await _kycData.GetAll();
            return Ok(kycList);
        }

        [HttpGet("{id}")]

        public async Task<IActionResult> GetKycById(int id)
        {
            var kyc = await _kycData.GetById(id);
            if (kyc == null)
            {
                return NotFound();
            }
            return Ok(kyc);
        }

        [HttpPost("create")]

        public async Task<IActionResult> CreateKyc([FromBody] KYCCreateDTO createDTO)
        {
            if (createDTO == null)
            {
                return BadRequest("Invalid KYC data.");
            }
            await _kycData.Create(createDTO);
            return Ok("KYC created successfully.");
        }

        [HttpPut("update/{id}")]

        public async Task<IActionResult> UpdateKyc(int id, [FromBody] KYCCreateDTO kycDto)
        {
            try
            {
                if (kycDto == null)
                {
                    return BadRequest("Invalid KYC data.");
                }
                var existingKyc = await _kycData.GetById(id);
                if (existingKyc == null)
                {
                    return NotFound();
                }
                var kyc = new KYC
                {
                    KycId = id,
                    CustomerName = kycDto.CustomerName,
                    DateOfBirth = kycDto.DateOfBirth,
                    PhoneNumber = kycDto.PhoneNumber,
                    Gender = kycDto.Gender,
                    ProvinceId = kycDto.ProvinceId,
                    DistrictId = kycDto.DistrictId,
                    MunicipalityId = kycDto.MunicipalityId,
                    WardId = kycDto.WardId,
                    ToleId = kycDto.ToleId

                };

                await _kycData.Update(kyc);
                return Ok("KYC updated successfully.");
            }
            catch (Exception ex) 
            { 
             return StatusCode(500, ex.Message);
            }

        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existOrNot = await _kycData.GetById(id);
                if(existOrNot == null)
                {
                    return NotFound($"The user data user unavailable for delete");
                }
                await _kycData.Delete(id);
                return Ok("Successfully deletes");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}

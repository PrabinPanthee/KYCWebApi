using KYCWebApi.Models.DTOs;
using KYCWebApi.Models.Models;
using KYCWebApi.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace KycMvc.Controllers
{
    public class KycController : Controller
    {
        private HttpClient _httpClient;
        public KycController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("KycApi");
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var res = await _httpClient.GetFromJsonAsync<IEnumerable<KycVM>>("api/kyc");
            return View(res);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(KYCCreateDTO kyc)
        {
            if (!ModelState.IsValid)
            {
                return View(kyc);
            }
            var today = DateOnly.FromDateTime(DateTime.Today);
            if(kyc.DateOfBirth > today)
            {
                ModelState.AddModelError(nameof(kyc.DateOfBirth), "Date of birth cannot be greater than todays date");
                return View(kyc);
            }
            var age = today.Year - kyc.DateOfBirth.Year;
            if(age < 18)
            {
                ModelState.AddModelError(nameof(kyc.DateOfBirth), "Customer must be atleast 18 years");
                return View(kyc);
            }
            var response = await _httpClient.PostAsJsonAsync("api/kyc/create", kyc);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError("", "Failed to create KYC record.");
                return View(kyc);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var res = await _httpClient.GetFromJsonAsync<KYC>($"api/kyc/{id}");
           
            return View(res);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(KYC kyc)
        {
            if (!ModelState.IsValid)
            {
                return View(kyc);
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            if (kyc.DateOfBirth > today)
            {
                ModelState.AddModelError(nameof(kyc.DateOfBirth), "Date of birth cannot be greater than todays date");
                return View(kyc);
            }
            var age = today.Year - kyc.DateOfBirth.Year;
            if (age < 18)
            {
                ModelState.AddModelError(nameof(kyc.DateOfBirth), "Customer must be atleast 18 years");
                return View(kyc);
            }



            var dto = new KYCUpdateDTO
            {
                CustomerName = kyc.CustomerName,
                DateOfBirth = kyc.DateOfBirth,
                PhoneNumber = kyc.PhoneNumber,
                Gender = kyc.Gender,
                ProvinceId = kyc.ProvinceId,
                DistrictId = kyc.DistrictId,
                MunicipalityId = kyc.MunicipalityId,
                WardId = kyc.WardId,
                ToleId = kyc.ToleId
            };
            var response = await _httpClient.PutAsJsonAsync($"api/kyc/update/{kyc.KycId}", dto);
            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "KYC is updated Succesfully";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Message"] = "Error updating KYC.";
                return View(kyc);
            }
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllProvince()
        {
            var res = await _httpClient.GetFromJsonAsync<IEnumerable<Province>>("api/location/provinces");

            return Ok(res);

        }
        [HttpPost]

        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if(id == 0)
                {
                    return Json(new { success = false, mesaage = "Invalid id" });
                }
                var res = await _httpClient.DeleteAsync($"api/kyc/delete/{id}");
                if (!res.IsSuccessStatusCode)
                {
                    return Json(new { success = false, mesaage = res.RequestMessage });

                }
                return Json(new { success = true, mesaage = "Deleted Succesfully" });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Internal server error while deleting " });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetDistricts(int provinceId)
        {
            var res = await _httpClient.GetFromJsonAsync<IEnumerable<District>>($"api/location/districts/{provinceId}");
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetMunicipalities(int districtId)
        {
            var res = await _httpClient.GetFromJsonAsync<IEnumerable<Municipality>>($"api/location/municipalities/{districtId}");
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetWards(int municipalityId)
        {
            var res = await _httpClient.GetFromJsonAsync<IEnumerable<Ward>>($"api/location/wards/{municipalityId}");
            return Ok(res);
        }

        [HttpGet]
        public async Task<IActionResult> GetTole(int wardId)
        {
            var res = await _httpClient.GetFromJsonAsync<IEnumerable<Tole>>($"api/location/tole/{wardId}");
            return Ok(res);
        }

    }
}

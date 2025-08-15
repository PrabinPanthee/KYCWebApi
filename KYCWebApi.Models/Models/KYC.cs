

using System.ComponentModel.DataAnnotations;

namespace KYCWebApi.Models.Models
{
    public class KYC
    {
        public int KycId { get; set; }
        [Required(ErrorMessage = "Customer Name is Required")]
        public string? CustomerName { get; set; }
        [Required(ErrorMessage = "Date of birth is required")]
        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10,}$", ErrorMessage = "Phone number must be at least 10 digits")]
        public string? PhoneNumber { get; set; }
        [Required(ErrorMessage = "Gender is required")]
        public string? Gender { get; set; }
        [Required(ErrorMessage = "Province is required")]
        public int ProvinceId { get; set; }

        [Required(ErrorMessage = "District is required")]
        public int DistrictId { get; set; }
        [Required(ErrorMessage = "Municipality is required")]
        public int MunicipalityId { get; set; }

        [Required(ErrorMessage = "Ward is required")]
        public int WardId { get; set; }
        [Required(ErrorMessage = " Tole is required")]
        public int ToleId { get; set; }
    }
}

using KYCWebApi.Models.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KYCWebApi.Models.ViewModels
{
    public class KycVM
    {
        public int KycId { get; set; }
        public string? CustomerName { get; set; }

        public DateOnly DateOfBirth { get; set; }
        public string? PhoneNumber { get; set; }

        public string? Gender { get; set; } 

        public string? ProvinceName { get; set; }

        public string? DistrictName { get; set; }
        public string? MunicipalityName { get; set; }
        public int WardNumber { get; set; }

        public string? ToleName { get; set; }

    }
}

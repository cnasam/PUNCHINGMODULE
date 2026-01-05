using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class TblBranchRegistration
    {
        public decimal? FirmId { get; set; }
        public decimal? BranchId { get; set; }
        public string? DeviceId { get; set; }
        public string MacAddress { get; set; } = null!;
        public string ComputerName { get; set; } = null!;
        public string? PrivateIp { get; set; }
        public string? PublicIp { get; set; }
        public string? RequestedUser { get; set; }
        public DateTime RequestedDate { get; set; }
        public string? RecommendedUser { get; set; }
        public DateTime? Recommended { get; set; }
        public string? ApprovedUser { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? RequesterComment { get; set; }
        public string? RecommenderComment { get; set; }
        public string? ApprovarComment { get; set; }
        public decimal? Status { get; set; }
        public string? RejectReason { get; set; }
        public string? Wifiname { get; set; }
    }
}

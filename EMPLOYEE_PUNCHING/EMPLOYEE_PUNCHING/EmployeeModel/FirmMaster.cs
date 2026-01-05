using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class FirmMaster
    {
        public byte FirmId { get; set; }
        public string? FirmName { get; set; }
        public string? FirmAbbr { get; set; }
        public string? FirmAddress { get; set; }
        public int? StatusId { get; set; }
    }
}

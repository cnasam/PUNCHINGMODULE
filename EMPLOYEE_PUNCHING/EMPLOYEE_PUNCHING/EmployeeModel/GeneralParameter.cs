using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class GeneralParameter
    {
        public byte FirmId { get; set; }
        public byte ParmtrId { get; set; }
        public string? ParmtrName { get; set; }
        public string? ParmtrValue { get; set; }
        public byte ModuleId { get; set; }
        public string? AccountType { get; set; }
        public string? SubLedger { get; set; }
        public string? FifteenMinutes { get; set; }
    }
}

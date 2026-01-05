using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class EmployeeBlockDtl
    {
        public decimal? EmpCode { get; set; }
        public DateTime? BlockDate { get; set; }
        public int BlockId { get; set; }
        public int? BlockStatus { get; set; }
        public DateTime? RemoveDate { get; set; }
        public string? RemovedBy { get; set; }
    }
}

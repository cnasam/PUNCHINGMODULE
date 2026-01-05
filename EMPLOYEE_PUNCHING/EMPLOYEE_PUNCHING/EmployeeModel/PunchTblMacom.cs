using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class PunchTblMacom
    {
        public int? EmpCode { get; set; }
        public DateTime? PunchDay { get; set; }
        public string? MTime { get; set; }
        public string? ETime { get; set; }
        public string? Message { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class EmployeeLateDtl
    {
        public int EmpCode { get; set; }
        public string? CooloffTime { get; set; }
        public string? LateTime { get; set; }
    }
}

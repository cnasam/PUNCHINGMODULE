using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class EmployeeMaster
    {
        public int BranchId { get; set; }
        public int? FirmId { get; set; }
        public int EmpCode { get; set; }
        public string? EmpName { get; set; }
        public int? StatusId { get; set; }
        public DateTime? JoinDt { get; set; }
        public int? AccessId { get; set; }
        public int? DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public int PostId { get; set; }
        public int? GradeId { get; set; }
        public int? EmpType { get; set; }

        public int? ShiftId { get; set; }
        public string? Password { get; set; }
    }
}

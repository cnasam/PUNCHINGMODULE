using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel

{
    public partial class HrmShiftChange
    {
        public int EmpCode { get; set; }
        public DateTime EffDt { get; set; }
        public int? ShiftId { get; set; }
        public DateTime? EnterDt { get; set; }
        public short? DepId { get; set; }
        public string? UserId { get; set; }
        public int? Status { get; set; }
        public DateTime? UpdTime { get; set; }
    }
}

using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel

{
    public partial class TimeTab
    {
        public byte? ShiftId { get; set; }
        public string? Shift { get; set; }
        public string? StartTime { get; set; }
        public string? InTime { get; set; }
        public string? NcryTime { get; set; }
        public string? McryTime { get; set; }
        public string? EarlyTime { get; set; }
        public string? OutTime { get; set; }
        public string? OvrTime { get; set; }
        public string? LmtTime { get; set; }
    }
}

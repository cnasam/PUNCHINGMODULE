using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class BlockMaster1
    {
        public int? BlockId { get; set; }
        public string? BlockReason { get; set; }
        public string? BlockCategory { get; set; }
        public bool? BlockStatus { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? RemoveDate { get; set; }
        public string? Descp { get; set; }
        public string? Post { get; set; }
        public byte? DepId { get; set; }
        public string? Contactno { get; set; }
        public string? Team { get; set; }
    }
}

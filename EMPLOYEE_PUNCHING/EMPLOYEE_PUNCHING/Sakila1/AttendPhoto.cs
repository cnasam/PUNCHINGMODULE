using System;
using System.Collections.Generic;

namespace EMPLOYEE_PUNCHING.Sakila1
{
    public partial class AttendPhoto
    {
        public int? EmpCode { get; set; }
        public DateTime? CurrDate { get; set; }
        public byte[]? MPhoto { get; set; }
        public byte[]? EPhoto { get; set; }
    }
}

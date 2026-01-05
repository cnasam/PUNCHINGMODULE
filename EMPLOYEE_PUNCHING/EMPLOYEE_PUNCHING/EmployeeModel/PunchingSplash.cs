namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class PunchingSplash
    {
        public int? FirmId { get; set; }
        public string DeviceId { get; set; } = null!;
        //public int ApplicationNumber { get; set; }
        public DateTime EntryTime { get; set; }
        public string? DeviceDetail { get; set; }
        public string? MacAddress { get; set; }
        public string? ComputerName { get; set; }
        public short? BranchId { get; set; }
    }
}

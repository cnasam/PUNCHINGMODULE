namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public class BranchRegistrationSplash
    {
        public int? FirmId { get; set; }
        public string DeviceId { get; set; } = null!;
        public int? ApplicationNumber { get; set; }
        public DateTime EntryTime { get; set; }
        public string MacAddress { get; set; } = null!;
        public string ComputerName { get; set; } = null!;
        public int? BranchId { get; set; }
        public string? PublicIp { get; set; }
        public string? PrivateIp { get; set; }
        public string? WifiName { get; set; }

    }
}

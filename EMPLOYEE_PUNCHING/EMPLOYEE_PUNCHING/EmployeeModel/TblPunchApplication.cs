namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public class TblPunchApplication
    {
        public int AppNo { get; set; }
        public byte? FirmId { get; set; }
        public string VersionNo { get; set; } = null!;
        public DateTime? BuildDate { get; set; }
        public string? DevelopedBy { get; set; }

    }
}

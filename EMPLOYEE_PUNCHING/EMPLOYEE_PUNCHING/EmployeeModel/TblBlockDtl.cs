namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public class TblBlockDtl
    {
        public byte FirmId { get; set; }
        public short BlockId { get; set; }
        public string BlkDesc { get; set; } = null!;
        public bool ActiveStatus { get; set; }
    }
}

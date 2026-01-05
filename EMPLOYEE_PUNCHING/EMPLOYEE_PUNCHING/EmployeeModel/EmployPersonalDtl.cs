namespace EMPLOYEE_PUNCHING.EmployeeModel
{
    public partial class EmployPersonalDtl
    {
        public int EmpCode { get; set; }
        public string EmpName { get; set; } = null!;
        public string PermAdd1 { get; set; } = null!;
        public string PresAdd1 { get; set; } = null!;
        public string FatherName { get; set; } = null!;
        public int PermPin { get; set; }
        public int PresPin { get; set; }
        public string? ResPhone { get; set; }
        public string? ContPhone { get; set; }
        public DateTime BirthDate { get; set; }
        public int Sex { get; set; }
        public string? EmpEmail { get; set; }
        public int MaritalStatus { get; set; }
        public string? SpouseName { get; set; }
        public int? ChildNumber { get; set; }
        public int BloodId { get; set; }
        public int IdProof { get; set; }
        public string IdproofNumber { get; set; } = null!;
        public int ReligionId { get; set; }
        public string Caste { get; set; } = null!;
        public string? Landmark { get; set; }
        public string? Pp { get; set; }
        public short? NearestBranch { get; set; }
        public string? SslcNo { get; set; }
        public string? SslcYr { get; set; }
        public string? SslcState { get; set; }
        public string? Status { get; set; }
        public short? VerifiedBy { get; set; }
        public DateTime? VerifiedDt { get; set; }
        public string? Remarks { get; set; }
    }
}

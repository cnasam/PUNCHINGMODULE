namespace EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationApprove
{
    public class BranchRegistrationApproveData:BaseData
    {
        public string Approveuser { get; set; }
        public string Macaddress { get; set; }
        public string Deviceid { get; set; }
        public string Approvecomment { get; set; }
        public string Computername { get; set; }
        public short? BranchId { get; set; }
       // public string? Wifiname { get; set; }
        public int? Firmid { get; set; }

    }
}

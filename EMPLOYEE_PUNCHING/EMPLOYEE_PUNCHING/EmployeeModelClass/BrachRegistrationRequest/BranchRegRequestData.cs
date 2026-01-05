namespace EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest
{
    public class BranchRegRequestData:BaseData
    {
        public int Firmid { get; set; }
        public int Branchid { get; set; }
        public string Reqcomment { get; set; }
        public string Requesteduser { get; set; }


    }
}

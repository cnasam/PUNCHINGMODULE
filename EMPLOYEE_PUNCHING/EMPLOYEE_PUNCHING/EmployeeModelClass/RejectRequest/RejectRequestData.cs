namespace EMPLOYEE_PUNCHING.EmployeeModelClass.RejectRequest
{
    public class RejectRequestData:BaseData
    {
        public int Flag { get; set; }
        public string Rejectreason { get; set; }=String.Empty;
       
    }
}

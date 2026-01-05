namespace EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails
{
    public class PostPunchingDetailsData:BaseData
    {
        public int Employeecode { get; set; }
        public int Shiftid { get; set; }
     
        public short branchid { get; set; }
        public int Firmid { get; set; }
      //  public string punchingtime { get; set; }

        public string Photo { get; set; }
        public string Latetime { get; set; }


    }
}

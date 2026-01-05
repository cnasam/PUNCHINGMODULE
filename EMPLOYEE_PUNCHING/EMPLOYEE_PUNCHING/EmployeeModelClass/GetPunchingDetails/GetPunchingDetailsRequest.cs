namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetPunchingDetails
{
    public class GetPunchingDetailsRequest:Request
    {
        public GetPunchingDetailsRequest()
        {
            GetPunchingDetailsRequest.Requesttype = "PunchingRequest";
        }

        public GetPunchingDetailsApi Data { get => (GetPunchingDetailsApi)base.Data; set => base.Data = (GetPunchingDetailsApi)value; }
    }
}

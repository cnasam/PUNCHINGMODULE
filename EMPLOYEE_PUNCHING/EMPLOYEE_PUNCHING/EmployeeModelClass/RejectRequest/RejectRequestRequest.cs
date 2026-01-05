using EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRequestDetails;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.RejectRequest
{
    public class RejectRequestRequest:Request
    {
        public RejectRequestRequest()
        {
            RejectRequestRequest.Requesttype = "RejectRequest";
        }

        public RejectRequestApi Data { get => (RejectRequestApi)base.Data; set => base.Data = (RejectRequestApi)value; }
    }
}

using EMPLOYEE_PUNCHING.EmployeeModelClass.GetPunchingDetails;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchName
{
    public class GetBranchNameRequest:Request
    {
        public GetBranchNameRequest()
        {
            GetBranchNameRequest.Requesttype = "BranchNameRequest";
        }

        public GetBranchNameApi Data { get => (GetBranchNameApi)base.Data; set => base.Data = (GetBranchNameApi)value; }
    }
}

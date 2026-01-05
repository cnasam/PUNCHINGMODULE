using EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRegRecomentation;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRequestDetails
{
    public class GetBranchRequestDetailsRequest:Request
    {
        public GetBranchRequestDetailsRequest()
        {
            GetBranchRequestDetailsRequest.Requesttype = "GetBranchRequestDetailsRequest";
        }

        public GetBranchRequestDetailsApi Data { get => (GetBranchRequestDetailsApi)base.Data; set => base.Data = (GetBranchRequestDetailsApi)value; }
    }
}

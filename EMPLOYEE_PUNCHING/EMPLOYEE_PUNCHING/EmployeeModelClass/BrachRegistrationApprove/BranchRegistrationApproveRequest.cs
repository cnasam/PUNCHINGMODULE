using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest;
using EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationApprove
{
    public class BranchRegistrationApproveRequest:Request
    {
        public BranchRegistrationApproveRequest()
        {
            BranchRegistrationApproveRequest.Requesttype = "Branchregapproval";
        }

        public BranchRegistrationApproveApi Data { get => (BranchRegistrationApproveApi)base.Data; set => base.Data = (BranchRegistrationApproveApi)value; }
    }
}

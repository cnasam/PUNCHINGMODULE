using EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest
{
    public class BranchRegRequestRequest:Request
    {
        public BranchRegRequestRequest()
        {
            BranchRegRequestRequest.Requesttype = "PostPunchingDetailsRequest";
        }

        public BranchRegRequestApi Data { get => (BranchRegRequestApi)base.Data; set => base.Data = (BranchRegRequestApi)value; }
    }
}

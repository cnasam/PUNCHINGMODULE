using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest;
using EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRegRecomentation
{
    public class GetBranchRegRecomentationRequest:Request
    {
        public GetBranchRegRecomentationRequest()
        {
            GetBranchRegRecomentationRequest.Requesttype = "GetBranchRegistrationRecoment";
        }

        public GetBranchRegRecomentationApi Data { get => (GetBranchRegRecomentationApi)base.Data; set => base.Data = (GetBranchRegRecomentationApi)value; }
    }
}

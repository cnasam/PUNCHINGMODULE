    using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest;
using EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegRecomentation
{
    public class BranchRegRecomentationRequest:Request
    {
        public BranchRegRecomentationRequest()
        {
            BranchRegRecomentationRequest.Requesttype = "BranchRegRecomentationRequest";
        }

        public BranchRegRecomentationApi Data { get => (BranchRegRecomentationApi)base.Data; set => base.Data = (BranchRegRecomentationApi)value; }
    }
}

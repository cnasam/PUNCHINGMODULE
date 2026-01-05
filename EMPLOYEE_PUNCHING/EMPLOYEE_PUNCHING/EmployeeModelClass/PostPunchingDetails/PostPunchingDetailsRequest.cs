using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails
{
    public class PostPunchingDetailsRequest:Request
    {
        public PostPunchingDetailsRequest()
        {
            PostPunchingDetailsRequest.Requesttype = "PostPunchingDetailsRequest";
        }

        public PostPunchingDetailsApi Data { get => (PostPunchingDetailsApi)base.Data; set => base.Data = (PostPunchingDetailsApi)value; }
    }
}



namespace EMPLOYEE_PUNCHING.EmployeeModelClass.RegistrationSplash
{
    public class RegistrationRequest : Request
    {
        public RegistrationRequest()
        {
            Requesttype = "RegistrationRequest";
        }
        public RegistrationApi Data { get => (RegistrationApi)base.Data; set => base.Data = (RegistrationApi)value; }
    }
}

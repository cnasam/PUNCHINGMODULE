using EMPLOYEE_PUNCHING;
using EMPLOYEE_PUNCHING.EmployeeModelClass;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.PunchSplash
{
    public class PunchingSplashRequest : Request
    {
        public PunchingSplashRequest()
        {
            Requesttype = "PunchingSplashRequest";
        }
        public PunchingSplashApi Data { get => (PunchingSplashApi)base.Data; set => base.Data = (PunchingSplashApi)value; }
    }
}

using EMPLOYEE_PUNCHING.EmployeeModelClass;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.PunchSplash
{
    public class PunchingSplashData : BaseData
    {
        

        public int Application_No { get; set; }
        public int FirmId { get; set; }

        public string ComputerName { get; set; }
        public string Devicetoken { get; set; }

        public string PrivateIp { get; set; }
        public string PublicIp { get; set; }
        public string Macaddress { get; set; }

        public string WifiName { get; set; }

      


    }
}

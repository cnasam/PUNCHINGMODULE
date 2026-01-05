using EMPLOYEE_PUNCHING.EmployeeModelClass.EmployeeLogin;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetFirmName
{
    public class GetFirmNameRequest : Request
    {
        public GetFirmNameRequest()
        {
            GetFirmNameRequest.Requesttype = "GetFirmName";
        }

        public GetFirmNameApi Data { get => (GetFirmNameApi)base.Data; set => base.Data = (GetFirmNameApi)value; }
    }
}

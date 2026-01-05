namespace EMPLOYEE_PUNCHING.EmployeeModelClass.EmployeeLogin
{
    public class EmployeeLoginRequest:Request
    {
        public EmployeeLoginRequest()
        {
            EmployeeLoginRequest.Requesttype = "EmployeeLoginRequest";
        }

        public EmployeeLoginApi Data { get => (EmployeeLoginApi)base.Data; set => base.Data = (EmployeeLoginApi)value; }
    }
}

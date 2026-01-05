namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetPunchingDetails
{
    public class GetPunchingDetailsData:BaseData
    {
        private string _userId;
        private string _password;
        public string UserId { get => _userId; set => _userId = value; }
        public string Password { get => _password; set => _password = value; }
    }
}

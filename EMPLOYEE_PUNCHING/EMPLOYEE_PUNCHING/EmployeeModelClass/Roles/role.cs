namespace EMPLOYEE_PUNCHING.EmployeeModelClass.Role
{
    public class role  
    {
        public  static RoleData checkRoles(string userType)
        {
            if (userType == "Requester")
            {
                var details = new RoleData
                {

                    Request=true,
                    Recomment=false,
                    Approval=false

                };
                return details;
            }
            else if (userType == "Recommender")
            {
                var details = new RoleData
                {

                    Request = false,
                    Recomment = true,
                    Approval = false

                };
                return details;
            }
            else 
            {
                var details = new RoleData
                {

                    Request = false,
                    Recomment = false,
                    Approval = true

                };
                return details;
            }
        }
    }

    public class RoleData
    {
        public bool Request { get; set; }
        public bool Recomment { get; set; }
        public bool Approval { get; set; }
       
    }
}

using EMPLOYEE_PUNCHING.EmployeeModelClass.GetPunchingDetails;
using EMPLOYEE_PUNCHING.EmployeeModelClass.Role;
using EMPLOYEE_PUNCHING.Redis;
using Microsoft.Win32;
using Newtonsoft.Json.Linq;
using Serilog;
using StackExchange.Redis;
using System.Text.Json;
using TokenManager;
using static RedisCacheDemo.RedisCacheStore;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.EmployeeLogin
{
    public class EmployeeLoginApi : BaseApiForPunching
    {
        Random rnd = new Random();
        securitylogin hash = new securitylogin();

        private GetPunchingDetailsData _log;
        public EmployeeLoginData Data { get; set; }
        public ResponseData Get(CustomerModelContext db)
        {
            return GetLoginDetails(db);
        }

        private ResponseData GetLoginDetails(CustomerModelContext db)

        {
            try
            {
                //var uniqueKey = TokenManager.TokenManagement.Extract(JwtToken);
                //var result = JsonSerializer.Deserialize<CacheData>(RedisRun.Get(uniqueKey, null));
                var userrole = (from master in db.EmployeeMasters
                                join roldata in db.TblRoledata on master.EmpCode equals roldata.EmpCode
                                where roldata.EmpCode == Convert.ToInt32(Data.Employeecode) && master.StatusId == 1
                                select new
                                {

                                    rolename = roldata.UserType



                                }).SingleOrDefault();

                if (userrole == null)
                
                {

                    var msg = new
                    {
                        status = "You Are Not Authorized !!"
                    };
                    ResponseData _response = new ResponseData();
                    _response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(msg);
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);


                    Log.Information("userid and password are incorrect");
                    return _response;

                }
                var login = db.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt32(Data.Employeecode) && x.StatusId == 1).SingleOrDefault();
                if (login == null)
                {

                    var log = new
                    {
                        status = "userid and password are incorrect"
                    };
                    ResponseData _response = new ResponseData();
                    _response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(log);
                    _response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);


                    Log.Information("userid and password are incorrect");
                    return _response;
                }

              
                else
                {
                    //var password = hash.CreateHash(_log.UserId + "raju" + _log.Password);


                    //var PasswordOracletoDotnet = login.Password.ToString().Replace("-", string.Empty);


                    //byte[] bytes = ParseHex(PasswordOracletoDotnet.ToString());
                    //Guid guid = new Guid(bytes);
                    //var ConvertedPassword = guid.ToString("N").ToUpperInvariant();
                    //static byte[] ParseHex(string text)
                    //{
                    //    // Not the most efficient code in the world, but
                    //    // it works...
                    //    byte[] ret = new byte[text.Length / 2];
                    //    for (int i = 0; i < ret.Length; i++)
                    //    {
                    //        ret[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
                    //    }
                    //    return ret;
                    var password = hash.CreateHash(Data.Employeecode + "raju" + Data.Password);


                    var PasswordOracletoDotnet = login.Password.ToString().Replace("-", string.Empty);

                    Console.WriteLine(PasswordOracletoDotnet);
                    //byte[] bytes = ParseHex(PasswordOracletoDotnet.ToString());
                   // Guid guid = new Guid(bytes);
                   // var ConvertedPassword = guid.ToString("N").ToUpperInvariant();
                    static byte[] ParseHex(string text)
                    {
                        //    // Not the most efficient code in the world, but
                        //    // it works...
                        byte[] ret = new byte[text.Length / 2];
                        for (int i = 0; i < ret.Length; i++)
                        {
                            ret[i] = Convert.ToByte(text.Substring(i * 2, 2), 16);
                        }
                        return ret;
                    }
                    if (login != null && password == password)
                    {
                        role r = new role();


                        var Employee = (from x in db.EmployeeMasters
                                        join branchmaster in db.BranchMasters on x.BranchId equals branchmaster.BranchId
                                        where x.EmpCode == Convert.ToInt32(login.EmpCode)
                                        select new
                                        {
                                            empCode = x.EmpCode,
                                            empName = x.EmpName,
                                            empType = x.EmpType,
                                            firmId = x.FirmId,
                                            branchId = x.BranchId,
                                            statusId = x.StatusId,
                                            accessId = x.AccessId,
                                            designationId = x.DesignationId,
                                            departmentId = x.DepartmentId,
                                            postId = x.PostId,
                                           
                                           // sessionId = rnd.Next().ToString(),
                                            userType =role.checkRoles(userrole.rolename)

                                        }).SingleOrDefault();

                       //_cache.UserType = Employee.userType;
                        _cache.UserId = Employee.empCode.ToString();
                        _cache.BranchId = Employee.branchId;
                        _cache.UserName = Employee.empName;
                        _cache.CustomerId = Employee.empCode.ToString();
                       // blockDeviceDetails.Attempt = 0;
                        db.SaveChanges();
                        //RedisRun.Set(uniqueKey, (JsonSerializer.Serialize<CacheData>(result)));
                        Log.Information("Success");
                        Console.WriteLine("success");
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 200;
                        var Jsonstring = JsonSerializer.Serialize(Employee);
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                        return _Response;

                    

                    }
                    else
                    {
                        //blockDeviceDetails.Attempt = (byte)(blockDeviceDetails.Attempt + 1);


                        var results = new
                        {
                            status = "userid and password are incorrect",
                        };
                        Log.Error("userid and password are incorrect");
                        // return Results.NotFound(results);
                        db.SaveChanges();
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(results);
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        // _Response.data = JsonSerializer.Serialize(results);

                        Log.Information("userid and password are incorrect");
                        return _Response;
                    }
                }
                

            }
            catch (Exception ex)
            {
                var message = new { Status = "something went wrong" };
                Console.WriteLine(ex.Message);             
                ResponseData _Response = new ResponseData();
                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { status = message });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                Log.Information(ex.Message);
                return _Response;
            }
        }
        protected override bool ValidToken()
        {
            var id = TokenManagement.ValidateToken(JwtToken);
            bool TokenValid = _cache.DeviceId == TokenManager.TokenManagement.ValidateToken(JwtToken);
            return TokenValid;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            
            Data.DeviceID = _cache.DeviceId;
            Data.Jwt = JwtToken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<EmployeeLoginData>(Data);


            Data.DeviceID = String.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }


        protected override ResponseData OnValidationSuccess(CustomerModelContext db)
        {

            ResponseData _Response = GetLoginDetails(db);
            return _Response;

        }
        protected override List<Exception> CustomisedValidate(CustomerModelContext db)
        {

            List<Exception> FailedValidations = new List<Exception>();


            return FailedValidations;
        }
    }
}

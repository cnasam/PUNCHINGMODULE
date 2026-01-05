using EMPLOYEE_PUNCHING.EmployeeModel;
using EMPLOYEE_PUNCHING.EmployeeModelClass.DateFormat;
using Newtonsoft.Json.Linq;
using Serilog;
using System.Text.Json;
using TokenManager;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetPunchingDetails
{
    public class GetPunchingDetailsApi : BaseApi
    {
        Random rnd = new Random();
        securitylogin hash = new securitylogin();

        private GetPunchingDetailsData _log;
        //  private string _jwtToken;

        public GetPunchingDetailsData Data { get; set; }


        // public string JwtToken { get => _jwtToken; set => _jwtToken = value; }



        public ResponseData Get(CustomerModelContext db)
        {
            return GetLoginDetails(db);
        }

        private ResponseData GetLoginDetails(CustomerModelContext db)
        {
            try
            {

                

                var Register = db.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt32(Data.UserId) && x.StatusId == 1).Select(x=> new {empCode=x.EmpCode, password=x.Password,Firmid=x.FirmId }).SingleOrDefault();

                if (Register != null && Register.Firmid != 8)
                {
                    Log.Information("failure");
                    ResponseData _Response = new ResponseData();
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "You are not a Macom Employee" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                    return _Response;
                }


                if (Register == null)
                {

                    //var response = new
                    //{
                    //    status = "Incorrect Employeecode"
                    //};

                    //..........................
                    Log.Information("failure");
                    ResponseData _Response = new ResponseData();
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Incorrect Employee code" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                    return _Response;
                    //...........................
                    //ResponseData _response = new ResponseData();
                    //_response.responseCode = 404;
                    //var Jsonstring = JsonSerializer.Serialize(res);
                    //_response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    //Log.Information("Incorrect Employeecode");
                    //return _response;
                }
                else
                {

                    // var Token = TokenManagement.GenerateToken("12345", uniqueKey);
                    var password = hash.CreateHash(Data.UserId + "raju" + Data.Password);
                    Console.WriteLine("Password is " + password);

                    var PasswordOracletoDotnet = Register.password.ToString().Replace("-", string.Empty);


                    byte[] bytes = ParseHex(PasswordOracletoDotnet.ToString());
                    Guid guid = new Guid(bytes);
                    var ConvertedPassword = guid.ToString("N").ToUpperInvariant();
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
                    // int attempt = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["attempt"]);
                    //if (deviceDetails.Attempt <= attempt)
                    //{ 
                    if (Register != null && PasswordOracletoDotnet == password)
                    {



                        var Employee = (from x in db.EmployeeMasters
                                        join shift in db.TimeTabs on x.ShiftId equals shift.ShiftId
                                        where x.EmpCode == Convert.ToInt32(Register.empCode)
                                        select new
                                        {
                                            empCode = x.EmpCode,
                                            empName = x.EmpName,
                                            // empType = x.EmpType,
                                            firmId = x.FirmId,
                                            branchId = x.BranchId,
                                            statusId = x.StatusId,
                                            // designationId = x.DesignationId,
                                            // departmentId = x.DepartmentId,
                                            // postId = x.PostId,
                                            shiftId = x.ShiftId,
                                            shift = shift.Shift,
                                            intime = shift.InTime,
                                            outtime = shift.OutTime,
                                            //  sessionId = rnd.Next().ToString(),                                           
                                            //  loginToken = Token,

                                        }).SingleOrDefault();



                        //RedisRun.Set(uniqueKey, (JsonSerializer.Serialize<CacheData>(result)));
                        Log.Information("Success");
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 200;
                        var Jsonstring = JsonSerializer.Serialize(Employee);
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                        return _Response;

                        // return Results.Ok(Employee);

                    }

                    else
                    {


                        var results = new
                        {
                            status = "Incorrect Password",
                        };
                        Log.Error("Incorrect Password");
                        // return Results.NotFound(results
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
                var message = new { Status = "Username and Password Incorrect" };
                Console.WriteLine(ex.Message);
                //  Log.Error(ex.Message);
                // return Results.NotFound(message);
                ResponseData _Response = new ResponseData();
                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { message });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                //_Response.data = JsonSerializer.Serialize(new { status = message });              
                return _Response;

            }

        }
        protected override bool ValidToken()
        {
            var id = TokenManagement.ValidateToken(JwtToken);
            bool TokenValid = _cache.DeviceId == TokenManager.TokenManagement.ValidateToken(JwtToken);
            return TokenValid;
        }

        protected override List<Exception> CustomisedValidate(CustomerModelContext db)
        {
            List<Exception> FailedValidations = new List<Exception>();

            return FailedValidations;
        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = JwtToken;
            Data.DeviceID = _cache.DeviceId;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize(Data);
            Data.DeviceID = string.Empty;
            return _SerialisedDataBlockWithDeviceToken;
        }
        protected override ResponseData OnValidationSuccess(CustomerModelContext db)
        {

            ResponseData _Response = Get(db);
            return _Response;

        }
    }
}

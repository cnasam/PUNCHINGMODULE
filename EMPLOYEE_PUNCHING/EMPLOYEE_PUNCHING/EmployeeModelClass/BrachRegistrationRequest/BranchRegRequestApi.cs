using EMPLOYEE_PUNCHING.EmployeeModel;
using EMPLOYEE_PUNCHING.EmployeeModelClass.DateFormat;
using EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails;
using Serilog;
using System.Text.Json;
using TokenManager;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest
{
    public class BranchRegRequestApi : BaseApiForPunching
    {
        public BranchRegRequestData Data { get; set; }
        ResponseData _Response = new ResponseData();
        public ResponseData Get(CustomerModelContext db)
        {
            return branchreg(db);
        }
        private ResponseData branchreg(CustomerModelContext db)
        {
            try
            {
                var Checkrequest = db.TblBranchRegistrations.Where(x => x.MacAddress == _cache.Macaddress && x.ComputerName == _cache.Computername &&( x.Status==1||x.Status==2)).ToList();
                if (Checkrequest.Count()>0)
                {
                    ResponseData Response = new ResponseData();
                    Response.responseCode = 404;
                    var Jsonstring2 = JsonSerializer.Serialize(new { status = "Already Requested" });
                    Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                    return Response;

                }
                //var customerTax = new TaxationMst
                var branchregistration = new TblBranchRegistration
                {
                    FirmId = Data.Firmid,
                    BranchId = Data.Branchid,
                    DeviceId=_cache.DeviceId,
                    Wifiname=_cache.Wifiname,
                    MacAddress=_cache.Macaddress,
                    ComputerName=_cache.Computername,
                    RequestedUser = Data.Requesteduser,
                    RequestedDate=Convert.ToDateTime(DateFunctions.Timeformat()),//cst
                    //RequestedDate = DateFunctions.sysdate(db),
                    RequesterComment=Data.Reqcomment,
                    PrivateIp=_cache.Privateip,
                    PublicIp=_cache.Publicip,
                    Status=1, // requested
                };
             
             
                    db.TblBranchRegistrations.Add(branchregistration);

                    db.SaveChanges();

                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Successfully Requested" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;

               
               

            }

            catch (Exception ex)
            {
                Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, postpunching Api catch Exception /post punching");
                Console.WriteLine(ex.Message);
                var message = new { Status = "something went wrong" };
             
                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(new { message });
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;
            }

        }
        //protected override bool ValidToken()
        //{
        //    var id = TokenManagement.ValidateToken(JwtToken);
        //    bool TokenValid = _cache.DeviceId == TokenManager.TokenManagement.ValidateToken(JwtToken);
        //    return TokenValid;
        //}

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
    }  }
using EMPLOYEE_PUNCHING.EmployeeModel;
using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest;
using EMPLOYEE_PUNCHING.EmployeeModelClass.DateFormat;
using Serilog;
using System.Text.Json;
using TokenManager;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegRecomentation
{
    public class BranchRegRecomentationApi: BaseApiForPunching
    {
        public BranchRegRecomentationData Data { get; set; }
        public ResponseData Get(CustomerModelContext db)
        {
            return PostPunchdata(db);
        }
        private ResponseData PostPunchdata(CustomerModelContext db)
        {
            try
            {
                var recomentation = db.TblBranchRegistrations.Where(x => x.MacAddress == Data.Macaddress&&x.DeviceId==Data.Deviceid&&x.Status==1).SingleOrDefault();
                if (recomentation != null)
                {
                  recomentation.RecommendedUser=Data.Recomentuser;
                    recomentation.Recommended = Convert.ToDateTime(DateFunctions.Timeformat());
                    //recomentation.Recommended = DateFunctions.sysdate(db);
                    recomentation.RecommenderComment=Data.Recomentedcomment;
                    recomentation.Status = 2;
                    db.SaveChanges();
                    Log.Information("Success");
                    ResponseData Response = new ResponseData();
                    Response.responseCode = 200;
                    var Jsonstring2 = JsonSerializer.Serialize(new { status = "sucess" });
                    Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                    return Response;
                }
                else
                {
                    ResponseData _Response = new ResponseData();
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Not Found" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }
                
            }

            catch (Exception ex)
            {
                Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, postpunching Api catch Exception /post punching");
                Console.WriteLine(ex.Message);
                var message = new { Status = "something went wrong" };
                ResponseData _Response = new ResponseData();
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
    }
}

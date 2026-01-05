using EMPLOYEE_PUNCHING.EmployeeModel;
using EMPLOYEE_PUNCHING.EmployeeModelClass.EmployeeLogin;
using EMPLOYEE_PUNCHING.EmployeeModelClass.GetPunchingDetails;
using Serilog;
using System.Text.Json;
using TokenManager;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetFirmName
{
    public class GetFirmNameApi : BaseApiForPunching
    {
        Random rnd = new Random();
        securitylogin hash = new securitylogin();

        private GetFirmNameData _log;
        //  private string _jwtToken;

        public GetFirmNameData Data { get; set; }


        // public string JwtToken { get => _jwtToken; set => _jwtToken = value; }



        public ResponseData Get(CustomerModelContext db)
        {
            return GetLoginDetails(db);
        }

        private ResponseData GetLoginDetails(CustomerModelContext db)
        {
            try
            {
               // var firm = db.FirmMasters.Select(fm => fm.FirmName).ToList();
               var firm = db.FirmMasters.Select(x => new {x.FirmId,x.FirmName}).ToList();
               
                    ResponseData _Response = new ResponseData();
                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(firm);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                   
                    return _Response;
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
using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationApprove;
using Serilog;
using System.Text.Json;
using TokenManager;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRegRecomentation
{
    public class GetBranchRegRecomentationApi: BaseApiForPunching
    {
        public GetBranchRegRecomentationData Data { get; set; }
        public ResponseData Get(CustomerModelContext db)
        {
            return PostPunchdata(db);
        }
        private ResponseData PostPunchdata(CustomerModelContext db)
        {
            try
            {
                var GetRecomentetails = (from recoment in db.TblBranchRegistrations join branchmst in db.BranchMasters on recoment.BranchId equals branchmst.BranchId
                                        where recoment.Status == 2
                                        select new
                                        {

                                            Branchid = recoment.BranchId,
                                            BranchName = branchmst.BranchName,
                                            Deviceid = recoment.DeviceId,
                                            Macaddress = recoment.MacAddress,
                                            Computername = recoment.ComputerName,
                                            PrivateIp = _cache.Privateip,
                                            PublicIp= _cache.Publicip,
                                            wifiname=_cache.Wifiname,
                                            Firmid=recoment.FirmId,
                                            Requesteduser = recoment.RequestedUser,
                                            Requesteddate = recoment.Recommended,
                                            Requestedcomment = recoment.RecommenderComment,
                                            Recommenduser = recoment.RecommendedUser
                                        }).ToList();


                Log.Information("Success");
                ResponseData _Response = new ResponseData();
                _Response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(GetRecomentetails);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                return _Response;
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

using EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRegRecomentation;
using Newtonsoft.Json.Linq;
using Serilog;
using System.Text.Json;
using TokenManager;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRequestDetails
{
    public class GetBranchRequestDetailsApi: BaseApiForPunching
    {
        public GetBranchRequestDetailsData Data { get; set; }
        public ResponseData Get(CustomerModelContext db)
        {
            return PostPunchdata(db);
        }
        private ResponseData PostPunchdata(CustomerModelContext db)
        {
            try
            {
                //var GetRequestetails = db.TblBranchRegistrations.Where(x => x.Status == 1).SingleOrDefault();

                //.......................................
                var GetRequestetails = (from branch in db.TblBranchRegistrations join branchmst in db.BranchMasters on branch.BranchId equals branchmst.BranchId
                                 where branch.Status == 1
                                 select new
                                 {

                                     Branchid = branch.BranchId,
                                     BranchName = branchmst.BranchName,
                                     Deviceid=branch.DeviceId,
                                     Macaddress= branch.MacAddress,
                                     Computername=branch.ComputerName,
                                     Privateip=branch.PrivateIp,
                                     Publicip=branch.PublicIp,
                                     Requesteduser=branch.RequestedUser,
                                     Requesteddate=branch.RequestedDate,
                                     Requestedcomment=branch.RequesterComment
                                 }).ToList();


                Log.Information("Success");
                ResponseData _Response = new ResponseData();
                _Response.responseCode = 200;
                var Jsonstring = JsonSerializer.Serialize(GetRequestetails);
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

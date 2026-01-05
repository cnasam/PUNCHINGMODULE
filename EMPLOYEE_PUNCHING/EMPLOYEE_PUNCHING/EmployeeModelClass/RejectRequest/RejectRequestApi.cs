using EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRequestDetails;
using Serilog;
using System.Text.Json;
using TokenManager;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.RejectRequest
{
    public class RejectRequestApi : BaseApiForPunching
    {
        public RejectRequestData Data { get; set; }
        public ResponseData Get(CustomerModelContext db)
        {
            return PostPunchdata(db);
        }
        private ResponseData PostPunchdata(CustomerModelContext db)
        {
            try
            {
                if (Data.Flag == 1)
                {
                    var rejectrequest = db.TblBranchRegistrations.Where(x => x.Status == 1).FirstOrDefault();
                    if (rejectrequest != null)
                    {
                        rejectrequest.Status = 4;
                        rejectrequest.RejectReason=Data.Rejectreason;
                        db.SaveChanges();
                        Log.Information("Success");
                        ResponseData Response = new ResponseData();
                        Response.responseCode = 200;
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = "Rejected" });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;
                    }
                    else
                    {
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(new { status = "No Recomentation Request" });
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;

                    }

                }
                else if (Data.Flag == 2)
                {
                    var rejectrequests = db.TblBranchRegistrations.Where(x => x.Status == 2).FirstOrDefault();
                    if (rejectrequests != null)
                    {
                        rejectrequests.Status = 4;
                        rejectrequests.RejectReason=Data.Rejectreason;
                        db.SaveChanges();
                        Log.Information("Success");
                        ResponseData Response = new ResponseData();
                        Response.responseCode = 200;
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = "Rejected" });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;


                       
                    }
                    else
                    {
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(new { status = "No Approval Request" });
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;


                    }
                  

                }
                return null;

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
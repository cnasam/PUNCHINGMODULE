using EMPLOYEE_PUNCHING.EmployeeModelClass.GetPunchingDetails;
using Serilog;
using System.Security.Policy;
using System.Text.Json;
using TokenManager;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchName
{
    public class GetBranchNameApi: BaseApiForPunching
    {
        private GetBranchNameData getBranchNameData;
      

        public GetBranchNameData Data { get; set; }


        public ResponseData Get(CustomerModelContext db)
        {
            return getbranchname(db);
        }

        private ResponseData getbranchname(CustomerModelContext db)
        {
            try
            {

                
                var branchmst = (from branch in db.BranchMasters
                             where branch.FirmId == Data.firmid
                             select new
                             {
                                 
                                 BranchId = branch.BranchId,
                                 BranchName = branch.BranchName,
                                


                             }).ToList();
          

                    Log.Information("Success");
                    ResponseData _Response = new ResponseData();
                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(branchmst);
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                    return _Response;
             
              


                
            }




            catch (Exception ex)
            {
                var message = new { Status = "something went wrong" };
                Console.WriteLine(ex.Message);
               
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

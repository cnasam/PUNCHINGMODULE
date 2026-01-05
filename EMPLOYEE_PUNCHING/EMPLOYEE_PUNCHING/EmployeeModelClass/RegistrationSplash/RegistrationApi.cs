
using EMPLOYEE_PUNCHING.Redis;
using static RedisCacheDemo.RedisCacheStore;
using TokenManager;
using EMPLOYEE_PUNCHING.EmployeeModelClass.DateFormat;
using EMPLOYEE_PUNCHING.EmployeeModel;
using System.Text.Json;
using System.Data;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.RegistrationSplash
{
    public class RegistrationApi : BaseApiForPunching
    {
        public RegistrationData Data { get; set; }

        ResponseData _Response = new ResponseData();

        public ResponseData Get(CustomerModelContext db)
        {
            return Splash(db);
        }
        private ResponseData Splash(CustomerModelContext db)
        {
            try
            {
                Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, Splash Function entry");
                var uniqueKey = Guid.NewGuid().ToString();
                DateTime dateandtime =Convert.ToDateTime(DateFunctions.Timeformat());
                DateTime date=Convert.ToDateTime(DateFunctions.GetCurrentTime());

                var Token = TokenManagement.GenerateToken(Data.Devicetoken, uniqueKey);

                

                var branchRegSplash = (from ap in db.TblPunchApplications
                                       where ap.AppNo==Data.Application_No
                                       select new
                                       {
                                        application_num = ap.AppNo,
                                        firmid = ap.FirmId,

                                    }).SingleOrDefault();
                if (branchRegSplash.application_num == Data.Application_No && branchRegSplash.firmid == Data.FirmId)
                {

                  
                    
                    var data = new BranchRegistrationSplash
                    {

                        DeviceId = Data.Devicetoken,
                       // EntryTime = DateFunctions.sysdate(db),
                       EntryTime= dateandtime,
                        FirmId = 8,
                        //BranchId = Data.BranchId,
                        ApplicationNumber = Data.Application_No,
                        MacAddress = Data.Macaddress,
                        ComputerName = Data.ComputerName,
                        PublicIp = Data.PublicIp,
                        PrivateIp = Data.PrivateIp,
                        WifiName = Data.WifiName,
                    };
                    db.BranchRegistrationSplashes.Add(data);
                    db.SaveChanges();
                    var storeData = new CacheData
                    {

                        DeviceId = Data.Devicetoken,

                        FirmId = 8,
                        ApplicationNo = Data.Application_No,
                        Macaddress = Data.Macaddress,
                        Computername = Data.ComputerName,
                        Publicip = Data.PublicIp,
                        Privateip = Data.PrivateIp,
                        Wifiname = Data.WifiName,


                    };
                    RedisRun.Set(uniqueKey, JsonSerializer.Serialize<CacheData>(storeData));
                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(new {
                        SplashToken = Token,
                        //DBTime = dbtime.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }
                else
                {
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Please Update Latest version!" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{DateTime.Now.ToString("YYYY/MM/dd HH:mm:ss:fff")},/ Doorstep Splash /DOORSTEP/GOLDLOAN");
                var message = new { status = "something went wrong" };
                Console.WriteLine(ex.Message);
                //Log.Error(ex.Message);

                _Response.responseCode = 400;
                var Jsonstring = JsonSerializer.Serialize(message);
                _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                return _Response;
            }
        }
        protected override bool ValidToken()
        {
            _cache = _cache = new CacheData { };

            return true;
        }



        protected override ResponseData OnValidationSuccess(CustomerModelContext db)
        {
            ResponseData _Response = Get(db);//doubt,get(db)ennayirunnu ath onvalidation sucess(db)ennu change cheithu
            return _Response;

        }

        protected override string GetSerialisedDataBlockWithDeviceToken()
        {
            Data.Jwt = string.Empty;

            Data.DeviceID = base._cache.DeviceId = Data.Devicetoken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<RegistrationData>(Data);

            return _SerialisedDataBlockWithDeviceToken;
        }

        protected override List<Exception> CustomisedValidate(CustomerModelContext db)
        {

            List<Exception> FailedValidations = new List<Exception>();

            return FailedValidations;
        }
    }
}

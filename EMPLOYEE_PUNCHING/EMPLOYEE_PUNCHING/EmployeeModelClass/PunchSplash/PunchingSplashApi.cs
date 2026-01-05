using EMPLOYEE_PUNCHING;
using EMPLOYEE_PUNCHING.EmployeeModel;
using EMPLOYEE_PUNCHING.EmployeeModelClass;
using EMPLOYEE_PUNCHING.EmployeeModelClass.DateFormat;
using EMPLOYEE_PUNCHING.EmployeeModelClass.PunchSplash;
using EMPLOYEE_PUNCHING.Redis;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TokenManager;
using static RedisCacheDemo.RedisCacheStore;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.PunchSplash
{
    public class PunchingSplashApi : BaseApiForPunching
    {
        public PunchingSplashData Data { get; set; }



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
                var Token = TokenManagement.GenerateToken(Data.Devicetoken, uniqueKey);
                //DateTime dbtime = Convert.ToDateTime(DateFunctions.sysdatewithtime(db).ToString("HH:mm:ss"));
                //TimeSpan v=dbtime.TimeOfDay;

                var branchRegSplash = (from ap in db.TblPunchApplications
                                       where ap.AppNo==Data.Application_No
                                       select new
                                       {
                                           application_num = ap.AppNo,
                                           //firmid = ap.FirmId,

                                       }).SingleOrDefault();

                if(branchRegSplash.application_num!=Data.Application_No)
                {
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Unsupported version! Please Install Latest Version" });
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }

                var splash = db.PunchingSplashes.Where(x=>x.MacAddress == Data.Macaddress && x.ComputerName == Data.ComputerName).FirstOrDefault();
                //DateTime dbtime = Convert.ToDateTime(DateFunctions.sysdatewithtime(db).ToString("HH:mm:ss"));//or

                DateTime dbtime = Convert.ToDateTime(DateFunctions.Timeformat());
                if (splash == null )
                {
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "System is  not registered with branch registration module" ,flag =1});
                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                    return _Response;
                }
                else
                {

                    var storeData = new CacheData
                    {

                        DeviceId = Data.Devicetoken,

                        FirmId = 8,
                        ApplicationNo = Data.Application_No,
                        Macaddress = Data.Macaddress,
                        Computername = Data.ComputerName,
                        Publicip = Data.PublicIp,
                        Privateip = Data.PrivateIp,
                       // Platform = Data.platform,
                        Wifiname = Data.WifiName,
                       // BranchId = Data.BranchId,
                    };
                    RedisRun.Set(uniqueKey, JsonSerializer.Serialize<CacheData>(storeData));
                    _Response.responseCode = 200;
                    var Jsonstring = JsonSerializer.Serialize(new { SplashToken = Token, dbtime });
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
           // Data.Jwt = JwtToken;
            Data.Jwt = string.Empty;

            Data.DeviceID = base._cache.DeviceId = Data.Devicetoken;
            string _SerialisedDataBlockWithDeviceToken = JsonSerializer.Serialize<PunchingSplashData>(Data);

            return _SerialisedDataBlockWithDeviceToken;
        }

        protected override List<Exception> CustomisedValidate(CustomerModelContext db)
        {

            List<Exception> FailedValidations = new List<Exception>();

            return FailedValidations;
        }
    }
}


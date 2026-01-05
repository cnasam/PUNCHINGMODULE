
using EMPLOYEE_PUNCHING.EmployeeModelClass.DateFormat;
using Microsoft.VisualBasic;
using Minio.Exceptions;
using Minio;
using Serilog;
using System.Globalization;
using System.IO.Compression;
using System.Text.Json;
using TokenManager;
using EMPLOYEE_PUNCHING.EmployeeModel;
using System;
using EMPLOYEE_PUNCHING.Sakila1;
using Minio.DataModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Configuration;

namespace EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails
{
    public class PostPunchingDetailsApi:BaseApi
    {
        public PostPunchingDetailsData Data { get; set; }
        public ResponseData Get(CustomerModelContext db)
        {
            return PostPunchdata(db);
        } 
        private ResponseData PostPunchdata(CustomerModelContext db)
        {
            try
            {
                DateTime puncheddt=Convert.ToDateTime(DateFunctions.GetCurrentTime());
                DateTime dateandtime = Convert.ToDateTime(DateFunctions.Timeformat());

                ModelContext model = new ModelContext(); 
                Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")}, postpunching Api try /post punching");
                var Shift = db.TimeTabs.Where(x => x.ShiftId == Data.Shiftid).SingleOrDefault();
                if (Shift != null)
                {

                    var Employee = db.EmployeeMasters.Where(x => x.EmpCode == Convert.ToInt32(Data.Employeecode) && x.ShiftId == Data.Shiftid && x.StatusId == 1).Select(x=>new { empName=x.EmpName}).SingleOrDefault();
                    var empphone = (from emp in db.EmployPersonalDtls
                                    where emp.EmpCode == Convert.ToInt32(Data.Employeecode)
                                    select new
                                    {
                                        phone = emp.ContPhone
                                    }).SingleOrDefault();
                    // DateTime PunchingTime = DateTime.ParseExact(DateFunctions.sysdatewithtime(db), "HH:mm:ss", CultureInfo.InvariantCulture);
                    //..........................
                    //DateTime PunchingTime = Convert.ToDateTime(DateFunctions.sysdatewithtime(db).ToString("HH:mm:ss"));
                    //  DateTime punchingtimesss = punchingtimes.TimeOfDay;

                    DateTime PunchingTime= Convert.ToDateTime(DateFunctions.Timeformat());


                    DateTime InTime = Convert.ToDateTime(Shift.InTime); 
                    DateTime StartTime = Convert.ToDateTime(Shift.StartTime);
                    DateTime OutTime = Convert.ToDateTime(Shift.OutTime);
                    DateTime EvngStartTime = Convert.ToDateTime(Shift.EarlyTime);
                    DateTime EarlyGoing = Convert.ToDateTime(Shift.LmtTime);
                    string overtimeString = Shift.OvrTime == "24:00:00" ? "23:59:59" : Shift.OvrTime;
                    DateTime OverTime = Shift.ShiftId == 6 ? Convert.ToDateTime(overtimeString).AddSeconds(-1) : Convert.ToDateTime(overtimeString);

                    // DateTime OverTime = Convert.ToDateTime(Shift.OvrTime); 24 hour checking
                    DateTime late = Convert.ToDateTime(Shift.McryTime);

                    var MrngDesr = " Welcome " + Employee.empName + " Your Punch Time is :" + Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                    var EvngDesr =  Employee.empName + "  Your Punch Time is :" + Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                    var EarlyDescr = Employee.empName + " You are Early..! Your Punch Time is : " + Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                    var LateDescr = " Welcome "+ Employee.empName + " You are Too Late..! Your Punch Time is : " + Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                    var LateDescrs = " Welcome "+ Employee.empName + " You are Late..! Your Punch Time is : " + Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                    var Tooearly =  Employee.empName + " You are Too early..! Your Punch Time is : " + Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                    var Punchinglist = db.DailyAttends.Where(x => x.EmpCode == Data.Employeecode && x.FirmId == Data.Firmid).ToList(); 

                    var morningtime = Convert.ToDateTime(OverTime).ToString("HH:mm:ss");
                    var eveningtime = Convert.ToDateTime(StartTime).ToString("HH:mm:ss");
                    if (Punchinglist.Count > 1)
                    {
                        foreach (var item in Punchinglist)
                        {

                            if (Punchinglist != null)
                            {
                                if (item.FirmId != Data.Firmid)
                                {
                                    Console.WriteLine("Success");
                                    ResponseData Response = new ResponseData();
                                    Response.responseCode = 200;
                                    var Jsonstring2 = JsonSerializer.Serialize(new { status = "Invalid Firm Login....!! ", falg = 2 });
                                    Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                                    return Response;
                                }
                            }
                            if (item.CurrDate != puncheddt && item.MTime != null /*|| dailypunch.ETime != null*/)


                               // if (item.CurrDate != DateFormat.DateFunctions.sysdatewithouttime(db) && item.MTime != null /*|| dailypunch.ETime != null*/)//cast
                             {

                                var Testing4Daymorningblock = (from emploeblk in db.EmployeeBlockDtls
                                                               join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                                               // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                                               where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 441
                                                               select new
                                                               {
                                                                   message = blckmst.BlockReason

                                                               }).SingleOrDefault();


                                if (Testing4Daymorningblock != null)
                                {
                                    Console.WriteLine("Success");
                                    ResponseData _Response = new ResponseData();
                                    _Response.responseCode = 200;
                                    var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Testing4Daymorningblock.message, flag = 3 });
                                    _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                                    return _Response;
                                }


                                if (PunchingTime > StartTime && PunchingTime > EvngStartTime)
                                {
                                    Console.WriteLine("startTime" + PunchingTime);
                                    // var olddata = db.DailyAttends.Where(x => x.EmpCode == Data.Employeecode && x.FirmId == Data.Firmid).SingleOrDefault();

                                    var attend = new Attend

                                    {
                                        BranchId = item.BranchId,//Attend table l branch id nullable aakki 

                                        // ep = Convert.FromBase64String(Data.Photo),
                                        FirmId = item.FirmId,
                                        EmpCode = item.EmpCode,
                                        CurrDate = item.CurrDate,
                                        MTime = item.MTime,
                                        MBranch = item.MBranch,
                                        ShiftId = item.ShiftId,
                                        ETime = item.ETime,
                                        EBranch = item.EBranch,
                                        MShift = item.MShift,
                                        EShift = item.EShift,
                                        PayId = item.PayId,
                                        Category = item.Category,
                                        GunStatus = item.GunStatus,
                                        StatusId = item.StatusId,
                                        McTime = item.McTime,
                                        EcTime = item.EcTime,
                                        Block = item.Block,

                                    };
                                    db.Attends.Add(attend);
                                    db.SaveChanges();
                                    //.....................................................

                                    Console.WriteLine("after daily attend");

                                    var attendPhoto = new AttendPhoto

                                    {
                                        EPhoto = item.EPhoto,
                                        MPhoto = item.MPhoto,
                                        CurrDate = item.CurrDate,
                                        EmpCode = item.EmpCode,
                                    };
                                    model.AttendPhotos.Add(attendPhoto);
                                    model.SaveChanges();
                                    Console.WriteLine("after attend photo");

                                    //....................................................
                                    db.DailyAttends.Remove(item);
                                    db.SaveChanges();

                                }

                                //today

                                if (PunchingTime > StartTime && PunchingTime < EvngStartTime)
                                {
                                    //Console.WriteLine("startTime" + PunchingTime);
                                    //var olddata = db.DailyAttends.Where(x => x.EmpCode == Data.Employeecode && x.FirmId == Data.Firmid).SingleOrDefault();

                                    var attend = new Attend

                                    {
                                        BranchId = item.BranchId,//Attend table l branch id nullable aakki 

                                        // ep = Convert.FromBase64String(Data.Photo),
                                        FirmId = item.FirmId,
                                        EmpCode = item.EmpCode,
                                        CurrDate = item.CurrDate,
                                        MTime = item.MTime,
                                        MBranch = item.MBranch,
                                        ShiftId = item.ShiftId,
                                        ETime = item.ETime,
                                        EBranch = item.EBranch,
                                        MShift = item.MShift,
                                        EShift = item.EShift,
                                        PayId = item.PayId,
                                        Category = item.Category,
                                        GunStatus = item.GunStatus,
                                        StatusId = item.StatusId,
                                        McTime = item.McTime,
                                        EcTime = item.EcTime,
                                        Block = item.Block,

                                    };
                                    db.Attends.Add(attend);
                                    db.SaveChanges();
                                    //.....................................................

                                    Console.WriteLine("after daily attend");

                                    var attendPhoto = new AttendPhoto

                                    {
                                        EPhoto = item.EPhoto,
                                        MPhoto = item.MPhoto,
                                        CurrDate = item.CurrDate,
                                        EmpCode = item.EmpCode,
                                    };
                                    model.AttendPhotos.Add(attendPhoto);
                                    model.SaveChanges();
                                    Console.WriteLine("after attend photo");

                                    //....................................................
                                    db.DailyAttends.Remove(item);
                                    db.SaveChanges();

                                }
                            }
                        }

                        if (PunchingTime > StartTime && PunchingTime > EvngStartTime)//NEW RAW INSERTING
                        {
                            var dailyattendnewvalues = new DailyAttend
                            {
                                BranchId = 0,
                                MPhoto = Convert.FromBase64String(Data.Photo),
                                MBranch = Data.branchid,
                                MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss"),
                                FirmId = Data.Firmid,
                                EmpCode = Data.Employeecode,
                                CurrDate=puncheddt,
                                //CurrDate = DateFunctions.sysdatewithouttime(db),
                                EBranch = Data.branchid,
                                Category = 0,
                                StatusId = 1,
                                ShiftId = Data.Shiftid,
                                GunStatus = 0,
                                PayId = 0,
                                MShift = Data.Shiftid,
                                EShift = Data.Shiftid
                                // MPhoto = Convert.FromBase64String("dfghj")
                            };
                            Console.WriteLine(dailyattendnewvalues);
                            db.DailyAttends.Add(dailyattendnewvalues);
                            db.SaveChanges();
                            Console.WriteLine("after new  daily attend commit");

                            //SEND SMS
                            string phn = empphone.phone != null ? empphone.phone : "0";
                            string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                                //"https://api.kaleyra.io/v1/HXIN1820330280IN/messages";

                            // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                            string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                            string channel = "whatsapp";
                            string toNumber = "+91" + phn;
                            //string toNumber = "918606267282";
                            // string toNumber = "919562178766";

                            string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                            //"919061101122";
                            string messageType = "template";
                            //string templateName = "punching_reminder";

                            string templateName = "punching_morning";

                            string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                            string langCode = "en";




                            using (HttpClient client = new HttpClient())
                            {
                                var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                // Create the HTTP request
                                var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                request.Headers.Add("api-key", apiKey);


                                // Send the HTTP request synchronously and get the response
                                HttpResponseMessage response = client.SendAsync(request).Result;

                                // Read the response content synchronously
                                string responseBody = response.Content.ReadAsStringAsync().Result;

                            }
                            //

                            ResponseData Response1 = new ResponseData();
                            Response1.responseCode = 200;
                            var Jsonstring3 = JsonSerializer.Serialize(new { status = MrngDesr, flag = 1 });
                            Response1.data = JsonSerializer.Deserialize<dynamic>(Jsonstring3);
                            return Response1;

                        }
                        if (PunchingTime > StartTime && PunchingTime < EvngStartTime)//NEW RAW INSERTING
                        {
                            var dailyattendnewvalues = new DailyAttend
                            {
                                BranchId = 0,
                                MPhoto = Convert.FromBase64String(Data.Photo),
                                MBranch = Data.branchid,
                                MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss"),
                                FirmId = Data.Firmid,
                                EmpCode = Data.Employeecode,
                                CurrDate=puncheddt,//cst

                                //CurrDate = DateFunctions.sysdatewithouttime(db),
                                EBranch = Data.branchid,
                                Category = 0,
                                StatusId = 1,
                                ShiftId = Data.Shiftid,
                                GunStatus = 0,
                                PayId = 0,
                                MShift = Data.Shiftid,
                                EShift = Data.Shiftid
                                // MPhoto = Convert.FromBase64String("dfghj")
                            };
                            Console.WriteLine(dailyattendnewvalues);
                            db.DailyAttends.Add(dailyattendnewvalues);
                            db.SaveChanges();
                            Console.WriteLine("after new  daily attend commit");

                            //SEND SMS
                            string phn = empphone.phone != null ? empphone.phone : "0";
                            string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";

                            // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                            string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                            string channel = "whatsapp";
                            string toNumber = "+91" + phn;
                            //string toNumber = "918606267282";
                            // string toNumber = "919562178766";

                            string fromNumber = "919061101122";
                            string messageType = "template";
                            //string templateName = "punching_reminder";

                            string templateName = "punching_morning";

                            string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                            string langCode = "en";




                            using (HttpClient client = new HttpClient())
                            {
                                var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                // Create the HTTP request
                                var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                request.Headers.Add("api-key", apiKey);


                                // Send the HTTP request synchronously and get the response
                                HttpResponseMessage response = client.SendAsync(request).Result;

                                // Read the response content synchronously
                                string responseBody = response.Content.ReadAsStringAsync().Result;

                            }
                            //


                            ResponseData Response1 = new ResponseData();
                            Response1.responseCode = 200;
                            var Jsonstring3 = JsonSerializer.Serialize(new { status = MrngDesr, flag = 1 });
                            Response1.data = JsonSerializer.Deserialize<dynamic>(Jsonstring3);
                            return Response1;

                        }


                    }
                    var dailypunch = db.DailyAttends.Where(x => x.EmpCode == Data.Employeecode && x.FirmId == Data.Firmid).SingleOrDefault();


                    //SUNDAY CONDITION START FROM HERE/////////////////////////////////////////////////////////////////////////////////

                    if (dailypunch != null)
                    {
                        if (dailypunch.FirmId != Data.Firmid)
                        {
                            Console.WriteLine("Success");
                            ResponseData Response = new ResponseData();
                            Response.responseCode = 200;
                            var Jsonstring2 = JsonSerializer.Serialize(new { status = "Invalid Firm Login....!! ", falg = 2 });
                            Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                            return Response;
                        }
                    }
                    if (PunchingTime > StartTime && PunchingTime < EvngStartTime && dailypunch == null)//MORNING SUNDAY PUNCH
                    {
                        var Testing4Daymorningblock = (from emploeblk in db.EmployeeBlockDtls
                                                       join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                                       // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                                       where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 441
                                                       select new
                                                       {
                                                           message = blckmst.BlockReason

                                                       }).SingleOrDefault();
                        var Testingmorningblock = (from emploeblk in db.EmployeeBlockDtls
                                                   join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                                   // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                                   where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 409
                                                   select new
                                                   {
                                                       message = blckmst.BlockReason

                                                   }).SingleOrDefault();
                        var Developermorningblock = (from emploeblk in db.EmployeeBlockDtls
                                                     join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                                     // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                                     where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 469
                                                     select new
                                                     {
                                                         message = blckmst.BlockReason

                                                     }).SingleOrDefault();
                        if (Developermorningblock != null)
                        {
                            //var prioritizedItems = morningblock.Select(x => x.message).FirstOrDefault();
                            //var morningtaskblock =;
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Developermorningblock.message, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }
                        if (Testingmorningblock != null)
                        {
                            //var prioritizedItems = morningblock.Select(x => x.message).FirstOrDefault();
                            //var morningtaskblock =;
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Testingmorningblock.message, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }
                        if (Testing4Daymorningblock != null)
                        {
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Testing4Daymorningblock.message, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }
                        var dailyattendvalues = new DailyAttend
                        {
                            MPhoto = Convert.FromBase64String(Data.Photo),
                            BranchId = Data.branchid,
                            MBranch = Data.branchid,
                            MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss"),
                            FirmId = Data.Firmid,
                            EmpCode = Data.Employeecode,
                            CurrDate =puncheddt,

                           // CurrDate = DateFunctions.sysdatewithouttime(db),//o
                            EBranch = Data.branchid,
                            Category = 0,
                            StatusId = 1,
                            ShiftId = Data.Shiftid,
                            GunStatus = 0,
                            PayId = 0,
                            MShift = Data.Shiftid,
                            EShift = Data.Shiftid
                            // MPhoto = Convert.FromBase64String("dfghj")

                        };
                       // Console.WriteLine(dailyattendvalues);                       
                        db.DailyAttends.Add(dailyattendvalues);
                        db.SaveChanges();

                        //SEND SMS

                        string phn = empphone.phone != null ? empphone.phone : "0";
                        //string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                        string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];

                        // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                        string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                        string channel = "whatsapp";
                        string toNumber = "+91" + phn;
                        //string toNumber = "918606267282";
                        // string toNumber = "919562178766";

                        //string fromNumber = "919061101122";

                        string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                        string messageType = "template";
                        //string templateName = "punching_reminder";

                        string templateName = "punching_morning";

                        string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                        string langCode = "en";




                        using (HttpClient client = new HttpClient())
                        {
                            var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                            // Create the HTTP request
                            var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                            request.Headers.Add("api-key", apiKey);


                            // Send the HTTP request synchronously and get the response
                            HttpResponseMessage response = client.SendAsync(request).Result;

                            // Read the response content synchronously
                            string responseBody = response.Content.ReadAsStringAsync().Result;

                        }

                        //



                        ResponseData Response = new ResponseData();
                        Response.responseCode = 200;
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = MrngDesr, flag = 1 });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;

                       
                    }


                    if (PunchingTime > OutTime && PunchingTime <= OverTime && dailypunch == null)//EVENING SUNDAY PUNCH
                    {
                        var employeeEveblock = (from emploeblk in db.EmployeeBlockDtls
                                             join blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                             where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockStatus != 0
                                             select new
                                             {
                                                 message = blkdtl.BlockReason

                                             }).ToList();





                        if (employeeEveblock.Count > 0)
                        {
                            var prioritizedItems = employeeEveblock.Select(x => x.message).FirstOrDefault();

                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = prioritizedItems, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }

                        var dailyattendvalue = new DailyAttend
                        {
                            EPhoto = Convert.FromBase64String(Data.Photo),
                            BranchId = Data.branchid,
                            MBranch = Data.branchid,
                            ETime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss"),
                            FirmId = Data.Firmid,
                            EmpCode = Data.Employeecode,
                            CurrDate=puncheddt,
                           // CurrDate = DateFunctions.sysdatewithouttime(db),//O
                            EBranch = Data.branchid,
                            Category = 0,
                            StatusId = 1,
                            ShiftId = Data.Shiftid,
                            GunStatus = 0,
                            PayId = 0,
                            MShift = Data.Shiftid,
                            EShift = Data.Shiftid
                            // MPhoto = Convert.FromBase64String("dfghj")

                        };
                        Console.WriteLine(dailyattendvalue);

                        db.DailyAttends.Add(dailyattendvalue);

                        db.SaveChanges();
                        //SEND SMS
                        string phn = empphone.phone != null ? empphone.phone : "0";
                        // string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                        string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                        // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                        string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                        string channel = "whatsapp";
                        string toNumber = "+91" + phn;
                        //string toNumber = "918606267282";
                        // string toNumber = "919562178766";
                        string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                        //string fromNumber = "919061101122";
                        string messageType = "template";
                        //string templateName = "punching_reminder";

                        string templateName = "punching_evening";

                        string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                        string langCode = "en";




                        using (HttpClient client = new HttpClient())
                        {
                            var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                            // Create the HTTP request
                            var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                            request.Headers.Add("api-key", apiKey);


                            // Send the HTTP request synchronously and get the response
                            HttpResponseMessage response = client.SendAsync(request).Result;

                            // Read the response content synchronously
                            string responseBody = response.Content.ReadAsStringAsync().Result;

                        }

                        //
                        ResponseData Response = new ResponseData();
                        Response.responseCode = 200;
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = EvngDesr, flag = 1 });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;
                    }





                    //++++++++++++++++++++++++++++++++++++++++++++++28-03-2025+++++++++++++++Compensatory Condition+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

                   // if (dailypunch.MTime == "COMPEN" && dailypunch.ETime == "COMPEN" && dailypunch.CurrDate == DateFormat.DateFunctions.sysdatewithouttime(db))//or


                        if (dailypunch.MTime == "COMPEN" && dailypunch.ETime == "COMPEN" && dailypunch.CurrDate == puncheddt)
                        {
                        Console.WriteLine("Compen COndition");
                        ResponseData Response = new ResponseData();
                        Response.responseCode = 200;    
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = "Compensatory Leave Sactioned You can not Punch Today", flag = 1 });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;

                    }

                    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
                    if (dailypunch.CurrDate != puncheddt && dailypunch.MTime == null /*|| dailypunch.ETime != null*/)


                        //if (dailypunch.CurrDate != DateFormat.DateFunctions.sysdatewithouttime(db) && dailypunch.MTime == null /*|| dailypunch.ETime != null*/)
                        {

                          var Testing4Daymorningblock = (from emploeblk in db.EmployeeBlockDtls
                                                       join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                                       // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                                       where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 441
                                                       select new
                                                       {
                                                           message = blckmst.BlockReason

                                                       }).SingleOrDefault();
                   

                        if (Testing4Daymorningblock != null)
                        {
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Testing4Daymorningblock.message, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }
                     

                        if (PunchingTime > StartTime && PunchingTime > EvngStartTime)
                            {
                            Console.WriteLine("startTime" + PunchingTime);
                                var olddata = db.DailyAttends.Where(x => x.EmpCode == Data.Employeecode && x.FirmId == Data.Firmid).SingleOrDefault();

                                var attend = new Attend

                                {
                                    BranchId = olddata.BranchId,//Attend table l branch id nullable aakki 

                                    // ep = Convert.FromBase64String(Data.Photo),
                                    FirmId = olddata.FirmId,
                                    EmpCode = olddata.EmpCode,
                                    CurrDate = olddata.CurrDate,
                                    MTime = olddata.MTime,
                                    MBranch = olddata.MBranch,
                                    ShiftId = olddata.ShiftId,
                                    ETime = olddata.ETime,
                                    EBranch = olddata.EBranch,
                                    MShift = olddata.MShift,
                                    EShift = olddata.EShift,
                                    PayId = olddata.PayId,
                                    Category = olddata.Category,
                                    GunStatus = olddata.GunStatus,
                                    StatusId = olddata.StatusId,
                                    McTime = olddata.McTime,
                                    EcTime = olddata.EcTime,
                                    Block = olddata.Block,

                                };
                                db.Attends.Add(attend);
                                db.SaveChanges();
                            //.....................................................

                            Console.WriteLine("after daily attend");

                            var attendPhoto = new AttendPhoto

                                {
                                    EPhoto = olddata.EPhoto,
                                    MPhoto = olddata.MPhoto,
                                    CurrDate = olddata.CurrDate,
                                    EmpCode = olddata.EmpCode,
                                };
                                model.AttendPhotos.Add(attendPhoto);
                                model.SaveChanges();
                            Console.WriteLine("after attend photo");

                            //....................................................
                            db.DailyAttends.Remove(olddata);
                                db.SaveChanges();
                                //...................................................................................................................

                                if (PunchingTime > StartTime && PunchingTime > EvngStartTime)//NEW RAW INSERTING
                                {
                                    var dailyattendnewvalues = new DailyAttend
                                    {
                                        BranchId = 0,
                                        MPhoto = Convert.FromBase64String(Data.Photo),
                                        MBranch = Data.branchid,
                                        MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss"),
                                        FirmId = Data.Firmid,
                                        EmpCode = Data.Employeecode,
                                        CurrDate=puncheddt,

                                        //CurrDate = DateFunctions.sysdatewithouttime(db),//org
                                        EBranch = Data.branchid,
                                        Category = 0,
                                        StatusId = 1,
                                        ShiftId = Data.Shiftid,
                                        GunStatus = 0,
                                        PayId = 0,
                                        MShift = Data.Shiftid,
                                        EShift = Data.Shiftid
                                        // MPhoto = Convert.FromBase64String("dfghj")
                                    };
                                    Console.WriteLine(dailyattendnewvalues);
                                    db.DailyAttends.Add(dailyattendnewvalues);
                                    db.SaveChanges();
                                Console.WriteLine("after new  daily attend commit");

                                //SEND SMS
                                string phn = empphone.phone != null ? empphone.phone : "0";
                                //string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                                string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                                // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                                string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                                string channel = "whatsapp";
                                string toNumber = "+91" + phn;
                                //string toNumber = "918606267282";
                                // string toNumber = "919562178766";
                                string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                                // string fromNumber = "919061101122";
                                string messageType = "template";
                                //string templateName = "punching_reminder";

                                string templateName = "punching_morning";

                                string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                                string langCode = "en";




                                using (HttpClient client = new HttpClient())
                                {
                                    var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                    // Create the HTTP request
                                    var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                    request.Headers.Add("api-key", apiKey);


                                    // Send the HTTP request synchronously and get the response
                                    HttpResponseMessage response = client.SendAsync(request).Result;

                                    // Read the response content synchronously
                                    string responseBody = response.Content.ReadAsStringAsync().Result;

                                }

                                //

                                ResponseData Response1 = new ResponseData();
                                    Response1.responseCode = 200;
                                    var Jsonstring3 = JsonSerializer.Serialize(new { status = MrngDesr, flag = 1 });
                                    Response1.data = JsonSerializer.Deserialize<dynamic>(Jsonstring3);
                                    return Response1;

                                }


                            }

                        if (PunchingTime > StartTime && PunchingTime < EvngStartTime)
                        {
                            Console.WriteLine("startTime" + PunchingTime);
                            var olddata = db.DailyAttends.Where(x => x.EmpCode == Data.Employeecode && x.FirmId == Data.Firmid).SingleOrDefault();

                            var attend = new Attend

                            {
                                BranchId = olddata.BranchId,//Attend table l branch id nullable aakki 

                                // ep = Convert.FromBase6v4String(Data.Photo),
                                FirmId = olddata.FirmId,
                                EmpCode = olddata.EmpCode,
                                CurrDate = olddata.CurrDate,
                                MTime = olddata.MTime,
                                MBranch = olddata.MBranch,
                                ShiftId = olddata.ShiftId,
                                ETime = olddata.ETime,
                                EBranch = olddata.EBranch,
                                MShift = olddata.MShift,
                                EShift = olddata.EShift,
                                PayId = olddata.PayId,
                                Category = olddata.Category,
                                GunStatus = olddata.GunStatus,
                                StatusId = olddata.StatusId,
                                McTime = olddata.McTime,
                                EcTime = olddata.EcTime,
                                Block = olddata.Block,

                            };
                            db.Attends.Add(attend);
                            db.SaveChanges();
                            //.....................................................

                            Console.WriteLine("after daily attend");

                            var attendPhoto = new AttendPhoto

                            {
                                EPhoto = olddata.EPhoto,
                                MPhoto = olddata.MPhoto,
                                CurrDate = olddata.CurrDate,
                                EmpCode = olddata.EmpCode,
                            };
                            model.AttendPhotos.Add(attendPhoto);
                            model.SaveChanges();
                            Console.WriteLine("after attend photo");

                            //....................................................
                            db.DailyAttends.Remove(olddata);
                            db.SaveChanges();
                            //...................................................................................................................

                            if (PunchingTime > StartTime && PunchingTime < EvngStartTime)//NEW RAW INSERTING
                            {
                                var dailyattendnewvalues = new DailyAttend
                                {
                                    BranchId = 0,
                                    MPhoto = Convert.FromBase64String(Data.Photo),
                                    MBranch = Data.branchid,
                                    MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss"),
                                    FirmId = Data.Firmid,
                                    EmpCode = Data.Employeecode,
                                    CurrDate=puncheddt,
                                    //CurrDate = DateFunctions.sysdatewithouttime(db),
                                    EBranch = Data.branchid,
                                    Category = 0,
                                    StatusId = 1,
                                    ShiftId = Data.Shiftid,
                                    GunStatus = 0,
                                    PayId = 0,
                                    MShift = Data.Shiftid,
                                    EShift = Data.Shiftid
                                    // MPhoto = Convert.FromBase64String("dfghj")
                                };
                                Console.WriteLine(dailyattendnewvalues);
                                db.DailyAttends.Add(dailyattendnewvalues);
                                db.SaveChanges();
                                Console.WriteLine("after new  daily attend commit");

                                //SEND SMS

                                string phn = empphone.phone != null ? empphone.phone : "0";
                                //string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                                string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];

                                // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                                string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                                string channel = "whatsapp";
                                string toNumber = "+91" + phn;
                                //string toNumber = "918606267282";
                                // string toNumber = "919562178766";
                                string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                                //string fromNumber = "919061101122";
                                string messageType = "template";
                                //string templateName = "punching_reminder";

                                string templateName = "punching_morning";

                                string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                                string langCode = "en";




                                using (HttpClient client = new HttpClient())
                                {
                                    var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                    // Create the HTTP request
                                    var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                    request.Headers.Add("api-key", apiKey);


                                    // Send the HTTP request synchronously and get the response
                                    HttpResponseMessage response = client.SendAsync(request).Result;

                                    // Read the response content synchronously
                                    string responseBody = response.Content.ReadAsStringAsync().Result;

                                }

                                //

                                ResponseData Response1 = new ResponseData();
                                Response1.responseCode = 200;
                                var Jsonstring3 = JsonSerializer.Serialize(new { status = MrngDesr, flag = 1 });
                                Response1.data = JsonSerializer.Deserialize<dynamic>(Jsonstring3);
                                return Response1;

                            }


                        }


                    }


                    ////////////////////////////////////////18-4-2025//////////////////////////////////////////
                    //  if (dailypunch.CurrDate != DateFormat.DateFunctions.sysdatewithouttime(db) && dailypunch.MTime != null /*|| dailypunch.ETime != null*/)//org

                      if (dailypunch.CurrDate !=puncheddt && dailypunch.MTime != null /*|| dailypunch.ETime != null*/)
                      {

                        var Testing4Daymorningblock = (from emploeblk in db.EmployeeBlockDtls
                                                       join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                                       // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                                       where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 441
                                                       select new
                                                       {
                                                           message = blckmst.BlockReason

                                                       }).SingleOrDefault();


                        if (Testing4Daymorningblock != null)
                        {
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Testing4Daymorningblock.message, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }


                        if (PunchingTime > StartTime && PunchingTime > EvngStartTime)
                        {
                            Console.WriteLine("startTime" + PunchingTime);
                            var olddata = db.DailyAttends.Where(x => x.EmpCode == Data.Employeecode && x.FirmId == Data.Firmid).SingleOrDefault();

                            var attend = new Attend

                            {
                                BranchId = olddata.BranchId,//Attend table l branch id nullable aakki 

                                // ep = Convert.FromBase64String(Data.Photo),
                                FirmId = olddata.FirmId,
                                EmpCode = olddata.EmpCode,
                                CurrDate = olddata.CurrDate,
                                MTime = olddata.MTime,
                                MBranch = olddata.MBranch,
                                ShiftId = olddata.ShiftId,
                                ETime = olddata.ETime,
                                EBranch = olddata.EBranch,
                                MShift = olddata.MShift,
                                EShift = olddata.EShift,
                                PayId = olddata.PayId,
                                Category = olddata.Category,
                                GunStatus = olddata.GunStatus,
                                StatusId = olddata.StatusId,
                                McTime = olddata.McTime,
                                EcTime = olddata.EcTime,
                                Block = olddata.Block,

                            };
                            db.Attends.Add(attend);
                            db.SaveChanges();
                            //.....................................................

                            Console.WriteLine("after daily attend");

                            var attendPhoto = new AttendPhoto

                            {
                                EPhoto = olddata.EPhoto,
                                MPhoto = olddata.MPhoto,
                                CurrDate = olddata.CurrDate,
                                EmpCode = olddata.EmpCode,
                            };
                            model.AttendPhotos.Add(attendPhoto);
                            model.SaveChanges();
                            Console.WriteLine("after attend photo");

                            //....................................................
                            db.DailyAttends.Remove(olddata);
                            db.SaveChanges();
                            //...................................................................................................................

                            if (PunchingTime > StartTime && PunchingTime > EvngStartTime)//NEW RAW INSERTING
                            {
                                var dailyattendnewvalues = new DailyAttend
                                {
                                    BranchId = 0,
                                    MPhoto = Convert.FromBase64String(Data.Photo),
                                    MBranch = Data.branchid,
                                    MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss"),
                                    FirmId = Data.Firmid,
                                    EmpCode = Data.Employeecode,
                                    CurrDate=puncheddt,

                                    //CurrDate = DateFunctions.sysdatewithouttime(db),or
                                    EBranch = Data.branchid,
                                    Category = 0,
                                    StatusId = 1,
                                    ShiftId = Data.Shiftid,
                                    GunStatus = 0,
                                    PayId = 0,
                                    MShift = Data.Shiftid,
                                    EShift = Data.Shiftid
                                    // MPhoto = Convert.FromBase64String("dfghj")
                                };
                                Console.WriteLine(dailyattendnewvalues);
                                db.DailyAttends.Add(dailyattendnewvalues);
                                db.SaveChanges();
                                Console.WriteLine("after new  daily attend commit");

                                //SEND MESSAGE

                                string phn = empphone.phone != null ? empphone.phone : "0";
                                // string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                                string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                                // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                                string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                                string channel = "whatsapp";
                                string toNumber = "+91" + phn;
                                //string toNumber = "918606267282";
                                // string toNumber = "919562178766";
                                string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                                //string fromNumber = "919061101122";
                                string messageType = "template";
                                //string templateName = "punching_reminder";

                                string templateName = "punching_morning";

                                string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                                string langCode = "en";




                                using (HttpClient client = new HttpClient())
                                {
                                    var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                    // Create the HTTP request
                                    var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                    request.Headers.Add("api-key", apiKey);


                                    // Send the HTTP request synchronously and get the response
                                    HttpResponseMessage response = client.SendAsync(request).Result;

                                    // Read the response content synchronously
                                    string responseBody = response.Content.ReadAsStringAsync().Result;

                                }

                                //

                                ResponseData Response1 = new ResponseData();
                                Response1.responseCode = 200;
                                var Jsonstring3 = JsonSerializer.Serialize(new { status = MrngDesr, flag = 1 });
                                Response1.data = JsonSerializer.Deserialize<dynamic>(Jsonstring3);
                                return Response1;

                            }


                        }

                        if (PunchingTime > StartTime && PunchingTime < EvngStartTime)
                        {
                            Console.WriteLine("startTime" + PunchingTime);
                            var olddata = db.DailyAttends.Where(x => x.EmpCode == Data.Employeecode && x.FirmId == Data.Firmid).SingleOrDefault();

                            var attend = new Attend

                            {
                                BranchId = olddata.BranchId,//Attend table l branch id nullable aakki 

                                // ep = Convert.FromBase64String(Data.Photo),
                                FirmId = olddata.FirmId,
                                EmpCode = olddata.EmpCode,
                                CurrDate = olddata.CurrDate,
                                MTime = olddata.MTime,
                                MBranch = olddata.MBranch,
                                ShiftId = olddata.ShiftId,
                                ETime = olddata.ETime,
                                EBranch = olddata.EBranch,
                                MShift = olddata.MShift,
                                EShift = olddata.EShift,
                                PayId = olddata.PayId,
                                Category = olddata.Category,
                                GunStatus = olddata.GunStatus,
                                StatusId = olddata.StatusId,
                                McTime = olddata.McTime,
                                EcTime = olddata.EcTime,
                                Block = olddata.Block,

                            };
                            db.Attends.Add(attend);
                            db.SaveChanges();
                            //.....................................................

                            Console.WriteLine("after daily attend");

                            var attendPhoto = new AttendPhoto

                            {
                                EPhoto = olddata.EPhoto,
                                MPhoto = olddata.MPhoto,
                                CurrDate = olddata.CurrDate,
                                EmpCode = olddata.EmpCode,
                            };
                            model.AttendPhotos.Add(attendPhoto);
                            model.SaveChanges();
                            Console.WriteLine("after attend photo");

                            //....................................................
                            db.DailyAttends.Remove(olddata);
                            db.SaveChanges();
                            //...................................................................................................................

                            if (PunchingTime > StartTime && PunchingTime < EvngStartTime)//NEW RAW INSERTING
                            {
                                var dailyattendnewvalues = new DailyAttend
                                {
                                    BranchId = 0,
                                    MPhoto = Convert.FromBase64String(Data.Photo),
                                    MBranch = Data.branchid,
                                    MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss"),
                                    FirmId = Data.Firmid,
                                    EmpCode = Data.Employeecode,
                                    CurrDate=puncheddt,

                                    //CurrDate = DateFunctions.sysdatewithouttime(db),o
                                    EBranch = Data.branchid,
                                    Category = 0,
                                    StatusId = 1,
                                    ShiftId = Data.Shiftid,
                                    GunStatus = 0,
                                    PayId = 0,
                                    MShift = Data.Shiftid,
                                    EShift = Data.Shiftid
                                    // MPhoto = Convert.FromBase64String("dfghj")
                                };
                                Console.WriteLine(dailyattendnewvalues);
                                db.DailyAttends.Add(dailyattendnewvalues);
                                db.SaveChanges();
                                Console.WriteLine("after new  daily attend commit");


                                //SEND MESSAGE

                                string phn = empphone.phone != null ? empphone.phone : "0";
                                // string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                                string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                                // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                                string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                                string channel = "whatsapp";
                                string toNumber = "+91" + phn;
                                //string toNumber = "918606267282";
                                // string toNumber = "919562178766";
                                string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                                // string fromNumber = "919061101122";
                                string messageType = "template";
                                //string templateName = "punching_reminder";

                                string templateName = "punching_morning";

                                string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                                string langCode = "en";




                                using (HttpClient client = new HttpClient())
                                {
                                    var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                    // Create the HTTP request
                                    var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                    request.Headers.Add("api-key", apiKey);


                                    // Send the HTTP request synchronously and get the response
                                    HttpResponseMessage response = client.SendAsync(request).Result;

                                    // Read the response content synchronously
                                    string responseBody = response.Content.ReadAsStringAsync().Result;

                                }

                                //


                                ResponseData Response1 = new ResponseData();
                                Response1.responseCode = 200;
                                var Jsonstring3 = JsonSerializer.Serialize(new { status = MrngDesr, flag = 1 });
                                Response1.data = JsonSerializer.Deserialize<dynamic>(Jsonstring3);
                                return Response1;

                            }


                        }


                    }


                    //*************************************...MORNING PUNCH..(CHECK MORNING BLOCK 409 TESTERS)........*************************************//

                    if (PunchingTime >= StartTime && PunchingTime < EvngStartTime && dailypunch != null)//morinng
                    {

                        Console.WriteLine("punching morning");
                        var Testingmorningblock = (from emploeblk in db.EmployeeBlockDtls
                                            join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                           // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                            where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId ==409
                                            select new
                                            {
                                                message = blckmst.BlockReason

                                            }).SingleOrDefault();
                        var Testing4Daymorningblock = (from emploeblk in db.EmployeeBlockDtls
                                                       join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                                       // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                                       where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 441
                                                       select new
                                                       {
                                                           message = blckmst.BlockReason

                                                       }).SingleOrDefault();

                     

                        if (Testingmorningblock!=null)
                        {
                            //var prioritizedItems = morningblock.Select(x => x.message).FirstOrDefault();
                            //var morningtaskblock =;
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome "+ Employee.empName + "....!"  + Testingmorningblock.message,flag=3});
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }
                        if (Testing4Daymorningblock != null)
                        {
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Testing4Daymorningblock.message, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }

                    }
                    //*****************************MORNING PUNCH..(CHECK MORNING BLOCK 469 DEVELOPERS)****************************
                    if (PunchingTime >= StartTime && PunchingTime < EvngStartTime && dailypunch != null)//morinng
                    {


                        var Developermorningblock = (from emploeblk in db.EmployeeBlockDtls
                                            join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                            // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                            where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 469
                                            select new
                                            {
                                                message = blckmst.BlockReason

                                            }).SingleOrDefault();
                        var Developer4Daysmorningblock = (from emploeblk in db.EmployeeBlockDtls
                                                     join blckmst in db.BlockMaster1s on emploeblk.BlockId equals blckmst.BlockId
                                                     // blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                                     where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockId == 441
                                                     select new
                                                     {
                                                         message = blckmst.BlockReason

                                                     }).SingleOrDefault();

                       

                        if (Developermorningblock != null)
                        {
                            //var prioritizedItems = morningblock.Select(x => x.message).FirstOrDefault();
                            //var morningtaskblock =;
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Developermorningblock.message, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }
                        if (Developer4Daysmorningblock != null)
                        {
                            Console.WriteLine("Success");
                            ResponseData _Response = new ResponseData();
                            _Response.responseCode = 200;
                            var Jsonstring = JsonSerializer.Serialize(new { status = " Welcome " + Employee.empName + "....!" + Developer4Daysmorningblock.message, flag = 3 });
                            _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                            return _Response;
                        }


                    }


                    //*************************************************************************************************************

                    if (dailypunch.EmpCode == Data.Employeecode && dailypunch.MTime == null && PunchingTime > StartTime && PunchingTime <= InTime)//Morning Punching on time 
                    {

                        //UploadMinio.Upload(Data.Photo, imagename, bucketname);
                        dailypunch.MPhoto = Convert.FromBase64String(Data.Photo);
                        dailypunch.MBranch = Data.branchid;
                        dailypunch.MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                        db.SaveChanges();


                        string phn = empphone.phone != null ? empphone.phone : "0";
                        // string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                        string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                        // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                        string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                        string channel = "whatsapp";
                        string toNumber = "+91" + phn;
                        //string toNumber = "918606267282";
                        // string toNumber = "919562178766";
                        string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                        //string fromNumber = "919061101122";
                        string messageType = "template";
                        //string templateName = "punching_reminder";

                        string templateName = "punching_morning";

                        string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                        string langCode = "en";




                        using (HttpClient client = new HttpClient())
                        {
                            var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                            // Create the HTTP request
                            var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                            request.Headers.Add("api-key", apiKey);


                            // Send the HTTP request synchronously and get the response
                            HttpResponseMessage response = client.SendAsync(request).Result;

                            // Read the response content synchronously
                            string responseBody = response.Content.ReadAsStringAsync().Result;

                        }

                        Console.WriteLine("Success");
                        ResponseData Response = new ResponseData();
                        Response.responseCode = 200;
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = MrngDesr, flag = 1 });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;


                    }
                    else if (dailypunch.MTime != null && PunchingTime >= StartTime && PunchingTime < EvngStartTime)
                    {
                        Console.WriteLine("Already Punched");
                        //db.SaveChanges();
                        Console.WriteLine("Success");
                        ResponseData Response = new ResponseData();
                        //DateTime time = DateTime.Parse(dailypunch.MTime);
                        //string formattedTime = time.ToString("h:mm tt").ToUpper();
                        Response.responseCode = 200;
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.MTime });
                           // dailypunch.MTime });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;

                    }

                    if (PunchingTime > InTime && PunchingTime <= late && dailypunch.MTime == null)// morning late punch
                    {

                        dailypunch.MPhoto = Convert.FromBase64String(Data.Photo);

                        dailypunch.MBranch = Data.branchid;
                        dailypunch.MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                        db.SaveChanges();
                        ResponseData Response5 = new ResponseData();

                        //SEND SMS

                        string phn = empphone.phone != null ? empphone.phone : "0";
                        //string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                        string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                        // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                        string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                        string channel = "whatsapp";
                        string toNumber = "+91" + phn;
                        //string toNumber = "918606267282";
                        // string toNumber = "919562178766";

                        string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                        //string fromNumber = "919061101122";
                        string messageType = "template";
                        //string templateName = "punching_reminder";

                        string templateName = "punching_morning";

                        string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                        string langCode = "en";




                        using (HttpClient client = new HttpClient())
                        {
                            var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                            // Create the HTTP request
                            var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                            request.Headers.Add("api-key", apiKey);


                            // Send the HTTP request synchronously and get the response
                            HttpResponseMessage response = client.SendAsync(request).Result;

                            // Read the response content synchronously
                            string responseBody = response.Content.ReadAsStringAsync().Result;

                        }
                        //

                        Response5.responseCode = 200;
                         var Jsonstring5 = JsonSerializer.Serialize(new { status = LateDescrs , flag = 1, });
                        //var Jsonstring5 = JsonSerializer.Serialize(new { status = LateDescrs + " " + "Monthly Cool-Off Time Used : " +result.Minute + " "  +"min"  + " "+ "&" + " " + result.Second +" " +"sec" +" " + " "  +"min"+ "&" + " " + remaininglatetime.Seconds +" " +  " " +"sec", flag = 1 , });
                        Response5.data = JsonSerializer.Deserialize<dynamic>(Jsonstring5);
                        return Response5;
                     
                    }
                    else if (PunchingTime > InTime && PunchingTime < EvngStartTime && dailypunch.MTime != null)
                    {
                        Console.WriteLine("Success");
                        ResponseData Response = new ResponseData();
                        Response.responseCode = 200;
                        //DateTime time = DateTime.Parse(dailypunch.MTime);
                        //string formattedTime = time.ToString("h:mm tt").ToUpper();
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.MTime });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;

                    }
                    if (PunchingTime > late && PunchingTime < EvngStartTime && dailypunch.MTime == null)// Morning Too late punch 
                    {
                        //UploadMinio.Upload(Data.Photo, imagename, bucketname);

                        dailypunch.MPhoto = Convert.FromBase64String(Data.Photo);

                        dailypunch.MBranch = Data.branchid;
                        dailypunch.MTime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                        db.SaveChanges();
                        Console.WriteLine("Success");
                        ResponseData Response = new ResponseData();
                        Response.responseCode = 200;
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = LateDescr, flag = 1 });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;
                    }

                    else if (PunchingTime > late && PunchingTime < EvngStartTime && dailypunch.MTime != null)
                    {
                        Console.WriteLine("Success");
                        ResponseData Response = new ResponseData();
                        //DateTime time = DateTime.Parse(dailypunch.MTime);
                        //string formattedTime = time.ToString("h:mm tt").ToUpper();
                        Response.responseCode = 200;
                        var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.MTime });
                        Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                        return Response;

                    }



                    //***************************** CHECK ASSET BLOCK ******************************************//

                    var assestBlock = db.FamAssetAllocations.Where(x => x.AllocatedTo == Data.Employeecode && x.AssetStatus == 1).ToList();
                   // var firstDayMonth = new DateTime(DateFormat.DateFunctions.sysdatewithouttime(db).Year, DateFormat.DateFunctions.sysdatewithouttime(db).Month, 1);//org
                                                                                                                                                                     // var firstDayMonth = new DateTime(DateFunctions.GetCurrentTime()).Year, DateFormat.DateFunctions.sysdatewithouttime(db).Month, 1);
                   // var firstDayMonth = (puncheddt.Day,puncheddt.Month, 1);//org


                    Console.WriteLine("------------------Data is available in firstDayMonth-------------------------");

                    // var firstday = firstDayMonth.Day;
                    var firstday = DateFunctions.GetFirstDayNumber();
                    var tyyu = Convert.ToInt32(firstday);
                    // var today = DateFunctions.sysdatewithouttime(db).Date;


                    // var days = today.Day;
                    //var dayscount = days - firstday;
                    var frs = Convert.ToInt32(puncheddt);
                    var dayscount = frs - tyyu;

                    Console.WriteLine("count is : ", dayscount);
                    //if (assestBlock.Count() != 0 && dayscount <= 19)
                    var employeeblock = (from emploeblk in db.EmployeeBlockDtls
                                         join blkdtl in db.BlockMaster1s on emploeblk.BlockId equals blkdtl.BlockId


                                         where emploeblk.EmpCode == Data.Employeecode && emploeblk.BlockStatus == 1 && emploeblk.BlockStatus != 0
                                         select new
                                         {
                                             message = blkdtl.BlockReason

                                         }).ToList();





                    if (employeeblock.Count > 0)
                    {
                        var prioritizedItems = employeeblock.Select(x => x.message).FirstOrDefault();

                        Console.WriteLine("Success");
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 200;
                        var Jsonstring = JsonSerializer.Serialize(new { status = prioritizedItems , flag = 3});
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);

                        return _Response;
                    }

                    //************************************EVENING PUNCH WITH ASSET BLOCK***************************************//


                    if (assestBlock.Count() != 0 && dayscount <= 4)
                    {
                        if (PunchingTime >= EvngStartTime && PunchingTime < EarlyGoing)//  too early
                        {
                            if (dailypunch.ETime == null)
                            {
                                 dailypunch.EPhoto = Convert.FromBase64String(Data.Photo);
                                //UploadMinio.Upload(Data.Photo, imagename, bucketname);

                                dailypunch.ETime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                                db.SaveChanges();
                                //var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt == /*DateFormat.DateFunctions.sysdatewithouttime(db)*/ Convert.ToDateTime(DateFunctions.GetCurrentTime()) && x.Status == 1);

                                var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt == Convert.ToDateTime(DateFunctions.GetCurrentTime()) && x.Status == 1);
                                if (shiftt != null)
                                {
                                    var employe = db.EmployeeMasters.FirstOrDefault(e => e.EmpCode == Data.Employeecode);

                                    if (employe != null)
                                    {
                                        employe.ShiftId = shiftt.ShiftId;
                                    }

                                    // Update the shift status
                                    shiftt.Status = 2;

                                    db.SaveChanges(); // Save the changes to the database
                                }
                                Console.WriteLine("Success");
                                ResponseData Response = new ResponseData();
                                Response.responseCode = 200;
                                var Jsonstring2 = JsonSerializer.Serialize(new { status = "Please update your asset status ,Otherwise your punching will be blocked", Tooearly,flag = 2 });
                                Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                                return Response;

                            }
                            else
                            {
                                Console.WriteLine("Success");
                                ResponseData Response = new ResponseData();
                               
                                Response.responseCode = 200;
                                var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.ETime });
                                Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                                return Response;

                            }
                            //return null;

                        }

                        if (PunchingTime >= EarlyGoing && PunchingTime < OutTime) //early going
                        {
                            if (dailypunch.EmpCode == Data.Employeecode && dailypunch.ETime == null)
                            {
                                

                                dailypunch.EPhoto = Convert.FromBase64String(Data.Photo);

                                dailypunch.ETime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                                db.SaveChanges();

                                string phn = empphone.phone != null ? empphone.phone : "0";
                                // string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                                string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];

                                string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                                string channel = "whatsapp";
                                string toNumber = "+91" + phn;

                                string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                                //string fromNumber = "919061101122";
                                string messageType = "template";
                                //string templateName = "punching_reminder";

                                string templateName = "punching_evening";

                                string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                                string langCode = "en";




                                using (HttpClient client = new HttpClient())
                                {
                                    var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                   
                                    var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                    request.Headers.Add("api-key", apiKey);


                                    
                                    HttpResponseMessage response = client.SendAsync(request).Result;

                                   
                                    string responseBody = response.Content.ReadAsStringAsync().Result;

                                }
                                var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt ==puncheddt && x.Status == 1);

                                //var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt == DateFormat.DateFunctions.sysdatewithouttime(db) && x.Status == 1);
                                if (shiftt != null)
                                {
                                    var employe = db.EmployeeMasters.FirstOrDefault(e => e.EmpCode == Data.Employeecode);

                                    if (employe != null)
                                    {
                                        employe.ShiftId = shiftt.ShiftId;
                                    }

                                  
                                    shiftt.Status = 2;

                                    db.SaveChanges(); // Save the changes to the database
                                }
                                Console.WriteLine("Success");
                                ResponseData Response = new ResponseData();
                                Response.responseCode = 200;
                                var Jsonstring2 = JsonSerializer.Serialize(new { status = "Please update your asset status ,Otherwise your punching will be blocked", EarlyDescr, flag = 2 });
                                Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                                return Response;
                            }
                            else
                            {
                                Console.WriteLine("Success");
                                ResponseData Response = new ResponseData();
                               
                                Response.responseCode = 200;
                                var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.ETime });
                                Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                                return Response;

                            }
                        }


                        if (PunchingTime >= OutTime && PunchingTime <= OverTime&&PunchingTime>EarlyGoing)//evening punch
                        {
                            if (dailypunch.EmpCode == Data.Employeecode && dailypunch.ETime == null)
                            {
                                dailypunch.EPhoto = Convert.FromBase64String(Data.Photo);
                               
                                dailypunch.ETime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                                db.SaveChanges();

                                string phn = empphone.phone != null ? empphone.phone : "0";
                                //string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                                string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];

                                string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                                string channel = "whatsapp";
                                string toNumber = "+91" + phn;


                                string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                                //string fromNumber = "919061101122";
                                string messageType = "template";
                                //string templateName = "punching_reminder";

                                string templateName = "punching_evening";

                                string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                                string langCode = "en";




                                using (HttpClient client = new HttpClient())
                                {
                                    var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                    // Create the HTTP request
                                    var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                    request.Headers.Add("api-key", apiKey);


                                    // Send the HTTP request synchronously and get the response
                                    HttpResponseMessage response = client.SendAsync(request).Result;

                                    // Read the response content synchronously
                                    string responseBody = response.Content.ReadAsStringAsync().Result;

                                }
                                var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt == puncheddt && x.Status == 1);
                                if (shiftt != null)
                                {
                                    var employe = db.EmployeeMasters.FirstOrDefault(e => e.EmpCode == Data.Employeecode);

                                    if (employe != null)
                                    {
                                        employe.ShiftId = shiftt.ShiftId;
                                    }

                                    // Update the shift status
                                    shiftt.Status = 2;

                                    db.SaveChanges(); // Save the changes to the database
                                }
                                Console.WriteLine("Success");
                                ResponseData Response = new ResponseData();
                                Response.responseCode = 200;
                                var Jsonstring2 = JsonSerializer.Serialize(new { status = "Please update your asset status ,Otherwise your punching will be blocked", EvngDesr, flag = 2 });
                                Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                                return Response;
                            }
                            else
                            {
                                Console.WriteLine("Success");
                                ResponseData Response = new ResponseData();
                                //DateTime time = DateTime.Parse(dailypunch.ETime);
                                //string formattedTime = time.ToString("h:mm tt").ToUpper();
                                Response.responseCode = 200;
                                var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.ETime });
                                Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                                return Response;
                            }
                        }
                    }

                    //***************************************EVENING WITHOUT ASSET BLOCK///////////////////////////////////

                    if (PunchingTime > EvngStartTime && PunchingTime < EarlyGoing)//  too early
                    {
                        if (dailypunch.ETime == null)
                        {
                            dailypunch.EPhoto = Convert.FromBase64String(Data.Photo);
                            //UploadMinio.Upload(Data.Photo, imagename, bucketname);

                            dailypunch.ETime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                            db.SaveChanges();
                            var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt == puncheddt && x.Status == 1);
                            if (shiftt != null)
                            {
                                var employe = db.EmployeeMasters.FirstOrDefault(e => e.EmpCode == Data.Employeecode);

                                if (employe != null)
                                {
                                    employe.ShiftId = shiftt.ShiftId;
                                }

                                // Update the shift status
                                shiftt.Status = 2;

                                db.SaveChanges(); // Save the changes to the database
                            }


                            //SEND SMS
                            string phn = empphone.phone != null ? empphone.phone : "0";
                            // string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                            string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                            // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                            string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                            string channel = "whatsapp";
                            string toNumber = "+91" + phn;
                            //string toNumber = "918606267282";
                            // string toNumber = "919562178766";


                            string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                            //string fromNumber = "919061101122";
                            string messageType = "template";
                            //string templateName = "punching_reminder";

                            string templateName = "punching_evening";

                            string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                            string langCode = "en";




                            using (HttpClient client = new HttpClient())
                            {
                                var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                // Create the HTTP request
                                var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                request.Headers.Add("api-key", apiKey);


                                // Send the HTTP request synchronously and get the response
                                HttpResponseMessage response = client.SendAsync(request).Result;

                                // Read the response content synchronously
                                string responseBody = response.Content.ReadAsStringAsync().Result;

                            }
                            //


                            Console.WriteLine("Success");
                            ResponseData Response = new ResponseData();
                            Response.responseCode = 200;
                            var Jsonstring2 = JsonSerializer.Serialize(new { status = Tooearly, flag = 1 });
                            Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                            return Response;

                        }

                        else

                        {
                            Console.WriteLine("Success");
                            ResponseData Response = new ResponseData();
                            //DateTime time = DateTime.Parse(dailypunch.ETime);
                            //string formattedTime = time.ToString("h:mm tt").ToUpper();
                            Response.responseCode = 200;
                            var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.ETime
                            });
                            Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                            return Response;

                        }
                        //return null;

                    }

                    if (PunchingTime >= EarlyGoing && PunchingTime <= OutTime) //early going
                    {
                        if (dailypunch.EmpCode == Data.Employeecode && dailypunch.ETime == null)
                        {
                            dailypunch.EPhoto = Convert.FromBase64String(Data.Photo);
                            //UploadMinio.Upload(Data.Photo, imagename, bucketname);

                            dailypunch.ETime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                            db.SaveChanges();

                            string phn = empphone.phone != null ? empphone.phone : "0";
                            //string apiUrl = "https://api.kaleyra.io/v1/HXIN1820330280IN/messages";
                            string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                            // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                            string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                            string channel = "whatsapp";
                            string toNumber = "+91" + phn;
                            //string toNumber = "918606267282";
                            // string toNumber = "919562178766";
                            string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                            // string fromNumber = "919061101122";
                            string messageType = "template";
                            //string templateName = "punching_reminder";

                            string templateName = "punching_evening";

                            string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                            string langCode = "en";




                            using (HttpClient client = new HttpClient())
                            {
                                var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                // Create the HTTP request
                                var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                request.Headers.Add("api-key", apiKey);


                                // Send the HTTP request synchronously and get the response
                                HttpResponseMessage response = client.SendAsync(request).Result;

                                // Read the response content synchronously
                                string responseBody = response.Content.ReadAsStringAsync().Result;

                            }
                            var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt == puncheddt && x.Status == 1);
                            if (shiftt != null)
                            {
                                var employe = db.EmployeeMasters.FirstOrDefault(e => e.EmpCode == Data.Employeecode);

                                if (employe != null)
                                {
                                    employe.ShiftId = shiftt.ShiftId;
                                }

                                // Update the shift status
                                shiftt.Status = 2;

                                db.SaveChanges(); // Save the changes to the database
                            }
                            Console.WriteLine("Success");
                            ResponseData Response = new ResponseData();
                            Response.responseCode = 200;
                            var Jsonstring2 = JsonSerializer.Serialize(new { status = EarlyDescr , flag = 1 });
                            Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                            return Response;
                        }
                        else
                        {
                            Console.WriteLine("Success");
                            ResponseData Response = new ResponseData();
                            //DateTime time = DateTime.Parse(dailypunch.ETime);
                            //string formattedTime = time.ToString("h:mm tt").ToUpper();
                            Response.responseCode = 200;
                            var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.ETime });
                            Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                            return Response;

                        }
                    }


                    if (PunchingTime >= EvngStartTime && PunchingTime >= OutTime && PunchingTime <= OverTime)//evening punch
                    {
                        if (dailypunch.EmpCode == Data.Employeecode && dailypunch.ETime == null)
                        {
                            dailypunch.EPhoto = Convert.FromBase64String(Data.Photo);
                           // UploadMinio.Upload(Data.Photo, imagename, bucketname);

                            dailypunch.ETime = Convert.ToDateTime(PunchingTime).ToString("HH:mm:ss");
                            db.SaveChanges();

                            string phn = empphone.phone != null ? empphone.phone : "0";
                            string apiUrl = System.Configuration.ConfigurationManager.AppSettings["kaleyraurl"];
                                //"https://api.kaleyra.io/v1/HXIN1820330280IN/messages";

                            // string apiKey = "A45f6bacfec839c1324b62187ee95c500";
                            string apiKey = "A89c9b4cf074540e2e0632c7c4e1726d6";

                            string channel = "whatsapp";
                            string toNumber = "+91" + phn;
                            //string toNumber = "918606267282";
                            // string toNumber = "919562178766";

                            string fromNumber = System.Configuration.ConfigurationManager.AppSettings["mobilenumber"];
                                //"919061101122";
                            string messageType = "template";
                            //string templateName = "punching_reminder";

                            string templateName = "punching_evening";

                            string paramsValue = PunchingTime.ToString("hh:mm:ss:tt");  //"Dear Member Please enter your registered number with us"
                            string langCode = "en";




                            using (HttpClient client = new HttpClient())
                            {
                                var requestUri = $"{apiUrl}?channel={channel}&to={toNumber}&from={fromNumber}&type={messageType}&params={paramsValue}&template_name={templateName}&lang_code={langCode}";
                                // Create the HTTP request
                                var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
                                request.Headers.Add("api-key", apiKey);


                                // Send the HTTP request synchronously and get the response
                                HttpResponseMessage response = client.SendAsync(request).Result;

                                // Read the response content synchronously
                                string responseBody = response.Content.ReadAsStringAsync().Result;

                            }
                            //var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt == DateFormat.DateFunctions.sysdatewithouttime(db) && x.Status == 1);//or
                            var shiftt = db.HrmShiftChanges.FirstOrDefault(x => x.EmpCode == Data.Employeecode && x.EffDt == puncheddt && x.Status == 1);

                            if (shiftt != null)
                            {
                                var employe = db.EmployeeMasters.FirstOrDefault(e => e.EmpCode == Data.Employeecode);

                                if (employe != null)
                                {
                                    employe.ShiftId = shiftt.ShiftId;
                                }

                                // Update the shift status
                                shiftt.Status = 2;

                                db.SaveChanges(); // Save the changes to the database
                            }
                            Console.WriteLine("Success");
                            ResponseData Response = new ResponseData();
                            Response.responseCode = 200;
                            var Jsonstring2 = JsonSerializer.Serialize(new { status = EvngDesr, flag = 1 });
                            Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                            return Response;
                        }
                        else
                        {
                            Console.WriteLine("Success");
                            ResponseData Response = new ResponseData();
                            //DateTime time = DateTime.Parse(dailypunch.ETime);
                            //string formattedTime = time.ToString("h:mm tt").ToUpper();
                            Response.responseCode = 200;
                            var Jsonstring2 = JsonSerializer.Serialize(new { status = "You have Already Punched at " + dailypunch.ETime });
                            Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring2);
                            return Response;
                        }
                    }
                    else
                    {
                       // var message = new {  };
                        ResponseData _Response = new ResponseData();
                        _Response.responseCode = 404;
                        var Jsonstring = JsonSerializer.Serialize(new { status = "Your shift starts at " + eveningtime });
                        _Response.data = JsonSerializer.Deserialize<dynamic>(Jsonstring);
                        return _Response;
                    }

                }
                else
                {
                    ResponseData _Response = new ResponseData();
                    _Response.responseCode = 404;
                    var Jsonstring = JsonSerializer.Serialize(new { status = "Invalid Shift" });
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
        protected override bool ValidToken()
        {
            //var id = TokenManagement.ValidateToken(JwtToken);
            bool TokenValid = true;//_cache.DeviceId == TokenManager.TokenManagement.ValidateToken(JwtToken);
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

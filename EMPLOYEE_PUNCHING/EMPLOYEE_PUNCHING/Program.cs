using EMPLOYEE_PUNCHING;
using EMPLOYEE_PUNCHING.EmployeeModel;
using EMPLOYEE_PUNCHING.EmployeeModelClass;
using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationApprove;
using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegistrationRequest;
using EMPLOYEE_PUNCHING.EmployeeModelClass.BrachRegRecomentation;
using EMPLOYEE_PUNCHING.EmployeeModelClass.DateFormat;
using EMPLOYEE_PUNCHING.EmployeeModelClass.EmployeeLogin;
using EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchName;
using EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRegRecomentation;
using EMPLOYEE_PUNCHING.EmployeeModelClass.GetBranchRequestDetails;
using EMPLOYEE_PUNCHING.EmployeeModelClass.GetFirmName;
using EMPLOYEE_PUNCHING.EmployeeModelClass.GetPunchingDetails;
using EMPLOYEE_PUNCHING.EmployeeModelClass.PostPunchingDetails;
using EMPLOYEE_PUNCHING.EmployeeModelClass.PunchSplash;
using EMPLOYEE_PUNCHING.EmployeeModelClass.RegistrationSplash;
using EMPLOYEE_PUNCHING.EmployeeModelClass.RejectRequest;

//using EMPLOYEE_PUNCHING.EmployeeModelClass.RegistrationSplash;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<CustomerModelContext>();

var app = builder.Build();
app.UsePathBase("/punching-service");
app.UseRouting();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapControllers();

Response _response = new Response();

app.MapPost("/PostPunchingdetails", (CustomerModelContext db, [FromBody] PostPunchingDetailsRequest _req) =>
{

    try
    {

        Console.WriteLine("PostPunching");
        CustomerModelContext[] customercontext = { db };
        var RequestJson = JsonSerializer.Serialize<PostPunchingDetailsRequest>(_req);
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson);

        PostPunchingDetailsRequest postPunchingDetailsRequest = new PostPunchingDetailsRequest();

        if (_request.Type == PostPunchingDetailsRequest.Requesttype && _request.Ver == (decimal)1.0)
        {


            PostPunchingDetailsApi postPunchingDetailsApi = new PostPunchingDetailsApi();
            postPunchingDetailsApi.JwtToken = _req.JwtToken;
            postPunchingDetailsApi.Hash = _req.Hash;
            postPunchingDetailsApi.Data = _req.Data.Data;
            return postPunchingDetailsApi.Validate(db);
        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }
    }
    catch (Exception ex)
    {

        Console.WriteLine(ex.Message);
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");




app.MapGet("/PunchingDetails", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/PUNCHING DETAILS program cs Entry /Punching details/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        GetPunchingDetailsRequest _getPunchingDetailsRequest = new GetPunchingDetailsRequest();

        if (_request.Type == GetPunchingDetailsRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            _getPunchingDetailsRequest = JsonSerializer.Deserialize<GetPunchingDetailsRequest>(RequestJson)!;

            GetPunchingDetailsApi _getPunchingDetailsApi = new GetPunchingDetailsApi();
            _getPunchingDetailsApi.JwtToken = _getPunchingDetailsRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            _getPunchingDetailsApi.Hash = _getPunchingDetailsRequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            _getPunchingDetailsApi.Data = _getPunchingDetailsRequest.Data.Data;

            return _getPunchingDetailsApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/CustomerOutstanding program cs Exception Entry /CustomerOutstanding/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");


app.MapPut("/BranchRegistrationApproval", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/branch Registration ApproveApi /branchRegistrationApproveApi/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        BranchRegistrationApproveRequest branchRegistrationApproveRequest = new BranchRegistrationApproveRequest();

        if (_request.Type == BranchRegistrationApproveRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            branchRegistrationApproveRequest = JsonSerializer.Deserialize<BranchRegistrationApproveRequest>(RequestJson)!;
            BranchRegistrationApproveApi branchRegistrationApproveApi = new BranchRegistrationApproveApi();
            branchRegistrationApproveApi.JwtToken = branchRegistrationApproveRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            branchRegistrationApproveApi.Hash = branchRegistrationApproveRequest.Hash;
            branchRegistrationApproveApi.Data = branchRegistrationApproveRequest.Data.Data;
            return branchRegistrationApproveApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/branch Registration ApproveApi/branchRegistrationApproveApi/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");

app.MapPost("/BranchRegistrationSplash", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/ SPLASH /");

        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        RegistrationRequest branchRegistrationRequest = new RegistrationRequest();

        if (_request.Type != RegistrationRequest.Requesttype || _request.Ver != (decimal)1.0)
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }
        else
        {
            branchRegistrationRequest = JsonSerializer.Deserialize<RegistrationRequest>(RequestJson)!;

            RegistrationApi branchRegistrationApi = new RegistrationApi();
            //branchRegistrationApi.JwtToken = branchRegistrationRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            branchRegistrationApi.Hash = branchRegistrationRequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            branchRegistrationApi.Data = branchRegistrationRequest.Data.Data;

            return branchRegistrationApi.Validate(db);

        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/BranchRegistratioSplash program cs Exception Entry /BranchRegistratioSplash/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");


app.MapPost("/BranchRegistrationRequest", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/branch Registration ApproveApi /branchRegistrationApproveApi/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        BranchRegRequestRequest branchRegRequestRequest = new BranchRegRequestRequest();

        if (_request.Type == BranchRegRequestRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            branchRegRequestRequest = JsonSerializer.Deserialize<BranchRegRequestRequest>(RequestJson)!;
            BranchRegRequestApi branchRegRequestApi = new BranchRegRequestApi();
            branchRegRequestApi.JwtToken = branchRegRequestRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            branchRegRequestApi.Hash = branchRegRequestRequest.Hash;
            branchRegRequestApi.Data = branchRegRequestRequest.Data.Data;
            return branchRegRequestApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/branch Registration RequestApi/branchRegistrationApproveApi/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");


app.MapPut("/BranchRegistrationRecomentation", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/branch Registration Recomentation/branchRegistrationRecomentation/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        BranchRegRecomentationRequest branchRegRecomentationRequest = new BranchRegRecomentationRequest();

        if (_request.Type == BranchRegRecomentationRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            branchRegRecomentationRequest = JsonSerializer.Deserialize<BranchRegRecomentationRequest>(RequestJson)!;
            BranchRegRecomentationApi branchRegRecomentationApi = new BranchRegRecomentationApi();
            branchRegRecomentationApi.JwtToken = branchRegRecomentationRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            branchRegRecomentationApi.Hash = branchRegRecomentationRequest.Hash;
            branchRegRecomentationApi.Data = branchRegRecomentationRequest.Data.Data;
            return branchRegRecomentationApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/branch Registration RequestApi/branchRegistrationApproveApi/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");

app.MapGet("/EmployeeLogin", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/branch Registration ApproveApi /branchRegistrationApproveApi/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        EmployeeLoginRequest employeeLoginRequest = new EmployeeLoginRequest();

        if (_request.Type == EmployeeLoginRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            employeeLoginRequest = JsonSerializer.Deserialize<EmployeeLoginRequest>(RequestJson)!;
            EmployeeLoginApi employeeLoginApi = new EmployeeLoginApi();
            employeeLoginApi.JwtToken = employeeLoginRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            employeeLoginApi.Hash = employeeLoginRequest.Hash;
            employeeLoginApi.Data = employeeLoginRequest.Data.Data;
            return employeeLoginApi.Validate(db);
        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/Employee Login/Employee Login/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }

}).WithTags("Punching Module");

app.MapGet("/GetBranchName", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/PUNCHING DETAILS program cs Entry /Punching details/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        GetBranchNameRequest GetBranchNameRequest = new GetBranchNameRequest();

        if (_request.Type == GetBranchNameRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            GetBranchNameRequest = JsonSerializer.Deserialize<GetBranchNameRequest>(RequestJson)!;

            GetBranchNameApi GetBranchNameApi = new GetBranchNameApi();
            GetBranchNameApi.JwtToken = GetBranchNameRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            GetBranchNameApi.Hash = GetBranchNameRequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            GetBranchNameApi.Data = GetBranchNameRequest.Data.Data;

            return GetBranchNameApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/CustomerOutstanding program cs Exception Entry /CustomerOutstanding/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");

app.MapGet("/GetBranchRegisterRecomentation", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/PUNCHING DETAILS program cs Entry /Punching details/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        GetBranchRegRecomentationRequest getBranchRegRecomentationRequest = new GetBranchRegRecomentationRequest();

        if (_request.Type == GetBranchRegRecomentationRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            getBranchRegRecomentationRequest = JsonSerializer.Deserialize<GetBranchRegRecomentationRequest>(RequestJson)!;

            GetBranchRegRecomentationApi getBranchRegRecomentationApi = new GetBranchRegRecomentationApi();
            getBranchRegRecomentationApi.JwtToken = getBranchRegRecomentationRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            getBranchRegRecomentationApi.Hash = getBranchRegRecomentationRequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            getBranchRegRecomentationApi.Data = getBranchRegRecomentationRequest.Data.Data;

            return getBranchRegRecomentationApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/Get Branch Registration Recomentation Request /GetBranchRegRecomentationRequest/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");

app.MapGet("/GetBranchRequestDetails", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/PUNCHING DETAILS program cs Entry /Punching details/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        GetBranchRequestDetailsRequest getBranchRequestDetailsRequest = new GetBranchRequestDetailsRequest();

        if (_request.Type == GetBranchRequestDetailsRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            getBranchRequestDetailsRequest = JsonSerializer.Deserialize<GetBranchRequestDetailsRequest>(RequestJson)!;

            GetBranchRequestDetailsApi getBranchRequestDetailsApi = new GetBranchRequestDetailsApi();
            getBranchRequestDetailsApi.JwtToken = getBranchRequestDetailsRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            getBranchRequestDetailsApi.Hash = getBranchRequestDetailsRequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            getBranchRequestDetailsApi.Data = getBranchRequestDetailsRequest.Data.Data;

            return getBranchRequestDetailsApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/CustomerOutstanding program cs Exception Entry /CustomerOutstanding/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");
app.MapGet("/GetFirmname", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/PUNCHING DETAILS program cs Entry /Punching details/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        GetFirmNameRequest getFirmNameRequest = new GetFirmNameRequest();

        if (_request.Type == GetFirmNameRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            getFirmNameRequest = JsonSerializer.Deserialize<GetFirmNameRequest>(RequestJson)!;

            GetFirmNameApi getFirmNameApi = new GetFirmNameApi();
            getFirmNameApi.JwtToken = getFirmNameRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            getFirmNameApi.Hash = getFirmNameRequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            getFirmNameApi.Data = getFirmNameRequest.Data.Data;

            return getFirmNameApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/CustomerOutstanding program cs Exception Entry /CustomerOutstanding/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");

app.MapPut("/RejectRequest", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/PUNCHING DETAILS program cs Entry /Punching details/");
        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        RejectRequestRequest rejectRequestRequest = new RejectRequestRequest();

        if (_request.Type == RejectRequestRequest.Requesttype && _request.Ver == (decimal)1.0)
        {
            rejectRequestRequest = JsonSerializer.Deserialize<RejectRequestRequest>(RequestJson)!;

            RejectRequestApi rejectRequestApi = new RejectRequestApi();
            rejectRequestApi.JwtToken = rejectRequestRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            rejectRequestApi.Hash = rejectRequestRequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            rejectRequestApi.Data = rejectRequestRequest.Data.Data;

            return rejectRequestApi.Validate(db);

        }
        else
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/CustomerOutstanding program cs Exception Entry /CustomerOutstanding/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");
app.MapPost("/PunchingSplash", async (CustomerModelContext db, string RequestJson) =>
{
    try
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/ SPLASH /");

        Request _request = JsonSerializer.Deserialize<Request>(RequestJson)!;

        PunchingSplashRequest punchingSplashRequest = new PunchingSplashRequest();

        if (_request.Type != PunchingSplashRequest.Requesttype || _request.Ver != (decimal)1.0)
        {
            Log.Warning("invalid request");
            return Results.NotFound(new { status = "invalid request" });
        }
        else
        {
            punchingSplashRequest = JsonSerializer.Deserialize<PunchingSplashRequest>(RequestJson)!;

            PunchingSplashApi punchingSplashApi = new PunchingSplashApi();
            // punchingSplashApi.JwtToken = punchingSplashRequest.JwtToken;// _AccountDetailrequest.JwtToken;
            punchingSplashApi.Hash = punchingSplashRequest.Hash;
            //string DataBlockSerialised = JsonSerializer.Serialize<AccountdetailsApi>(_AccountDetailrequest.Data.Data);
            punchingSplashApi.Data = punchingSplashRequest.Data.Data;

            return punchingSplashApi.Validate(db);

        }

    }
    catch (Exception ex)
    {
        Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/PostPunching program cs Exception Entry /PostPunching/");
        Log.Error(ex.Message);
        if (ex.Message == "A null key is not valid in this context")
        {
            return Results.UnprocessableEntity(new { status = "session timeout" });
        }
        else
        {
            return Results.BadRequest(new { status = "something went wrong" });
        }

    }


}).WithTags("Punching Module");




//................................................................................................................................................................................
app.MapPost("/PostIntOutRDtoPNLSettlement", async (CustomerModelContext db, int Employeecode, string PunchingTime, string InTime) =>
{
    try
    {
        int data = 15;
        TimeSpan fifminutes = TimeSpan.FromMinutes(data);

        Console.WriteLine(fifminutes); // Outputs 00:15:00


        //.......................................................
        var isavailable = db.EmployeeLateDtls.Where(x => x.EmpCode == Employeecode).SingleOrDefault();




        DateTime currectPunchingTime = Convert.ToDateTime(PunchingTime);

        DateTime morningInTime = Convert.ToDateTime(InTime);



        var lateTime = currectPunchingTime - morningInTime;
        if (isavailable == null)
        {
            var employeelatedetails = new EmployeeLateDtl
            {

                EmpCode =Employeecode,
                // CooloffTime=
                CooloffTime = "00:15:00",//Convert.ToDateTime(fifteenminutes).ToString("HH:mm:ss"),
                LateTime = lateTime.ToString(),
            };

            db.EmployeeLateDtls.Add(employeelatedetails);
            //dailypunch.MPhoto = Convert.FromBase64String(Data.Photo);

           
            db.SaveChanges();
            Log.Information("Success");
            Results.Ok();
            //ResponseData Response3 = new ResponseData();
            //Response3.responseCode = 200;
            //var Jsonstring3 = JsonSerializer.Serialize(new { status = LateDescrs, flag = 1 });
            //Response3.data = JsonSerializer.Deserialize<dynamic>(Jsonstring3);
            //return Response3;
        }
        //  dynamic time = db.EmployeeLateDtls.Where(x => x.EmpCode == Data.Employeecode).Select(x => new { latetimes = x.LateTime }).SingleOrDefault();


        Console.WriteLine(isavailable.LateTime);

        DateTime s1 = Convert.ToDateTime(isavailable.LateTime);
        //DateTime s2 = Convert.ToDateTime(lateTime);


        var result = s1.Add(lateTime);
        string c = result.ToString("HH:mm:ss");
        isavailable.LateTime = c.ToString();

        db.SaveChanges();
        TimeSpan timeSpan = TimeSpan.Parse(isavailable.LateTime);
        var remaininglatetime = fifminutes.Subtract(timeSpan);

        //TimeSpan ouputTime = Convert.ToDateTime(remaininglatetime);
       
        db.SaveChanges();


        if (result.Minute > 15)
        {
            Console.WriteLine("reult time" + result.Minute);
           
            db.SaveChanges();
            var cooloffmessage = "";
            Results.Ok();
            //ResponseData Response4 = new ResponseData();
            //Response4.responseCode = 200;
            //var Jsonstring4 = JsonSerializer.Serialize(new { status = "You Have Exhausted Your  Maximum Monthly Cool-off Time", LateDescrs, flag = 2 });
            //Response4.data = JsonSerializer.Deserialize<dynamic>(Jsonstring4);
            //return Response4;
        }
       
        db.SaveChanges();
        Results.Ok();
        //ResponseData Response5 = new ResponseData();
        //Response5.responseCode = 200;
        //var Jsonstring5 = JsonSerializer.Serialize(new { status = LateDescrs + " " + "Monthly Remaining Cool-Off Time is  : " + remaininglatetime.Minutes + "" + " " + "min" + " " + "and" + " " + remaininglatetime.Seconds + " " + " " + "sec", flag = 1, });
        ////var Jsonstring5 = JsonSerializer.Serialize(new { status = LateDescrs + " " + "Monthly Cool-Off Time Used : " +result.Minute + " "  +"min"  + " "+ "&" + " " + result.Second +" " +"sec" +" " + " "  +"min"+ "&" + " " + remaininglatetime.Seconds +" " +  " " +"sec", flag = 1 , });
        //Response5.data = JsonSerializer.Deserialize<dynamic>(Jsonstring5);
        //return Response5;

    }
    catch (Exception ex)
    {
        //Console.WriteLine($"{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss:fff")},/PostSettleRDtoPNLSettlement program cs Exception");
        //Console.WriteLine(ex.Message);
        //_response.responseCode = 400;
        //var message = ex.Message;
        //return _response;
        Results.Ok();
    }


});



//...............................................................................................................................................................................


app.MapPost("CheckingTime", (CustomerModelContext db) =>
{
    var today = DateFunctions.sysdatewithouttime(db).Date;

    DateTime puncheddt = Convert.ToDateTime(DateFunctions.GetCurrentTime());
   
    return Results.Ok(puncheddt);
  
});
app.MapPost("Checking", (CustomerModelContext db) =>
{
    var firstDayMonth = new DateTime(DateFunctions.sysdatewithouttime(db).Year, DateFunctions.sysdatewithouttime(db).Month, 1);//org
    var trs = firstDayMonth.Day;
    var today = DateFunctions.sysdatewithouttime(db).Date;
    var days = today.Day;
    var dayscount = days - trs;



    var firstday = DateFunctions.GetFirstDayNumber();
    var tyyu = Convert.ToInt32(firstday);
    // var today = DateFunctions.sysdatewithouttime(db).Date;


    // var days = today.Day;
    //var dayscount = days - firstday;
    DateTime puncheddt = Convert.ToDateTime(DateFunctions.GetCurrentTime());
    int day = puncheddt.Day;
    Console.WriteLine("Day: " + day);

    //var frs = Convert.ToInt32(puncheddt);
    var dayscunt = day - tyyu;

    return Results.Ok(dayscunt);

});


app.Run();


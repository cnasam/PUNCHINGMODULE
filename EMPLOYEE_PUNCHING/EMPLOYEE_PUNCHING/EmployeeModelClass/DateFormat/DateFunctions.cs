
using EMPLOYEE_PUNCHING.EmployeeModelClass;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
//using HrModule.Model1;
//using HrModule.Employee;
namespace EMPLOYEE_PUNCHING.EmployeeModelClass.DateFormat;


    public class DateFunctions
    {
    //public static DateTime sysdate(CustomerModelContext db)
    //{
    //    var date = db.Duals.FromSqlRaw("Select sysdate from dual;").ToListAsync();
    //    var timeonly = date.Result.Select(x => x.SysDate).SingleOrDefault();
    //    return timeonly;
    //}
    //public static DateTime LastMonthDate(CustomerModelContext db)
    //{
    //    var firstDayMonth = new DateTime(sysdate(db).Year, sysdate(db).Month, 1);
    //    var lastDayMonth = firstDayMonth.AddMonths(-1);
    //    return lastDayMonth;
    //}
    //public static DateTime LastMonthDate1(CustomerModelContext db)
    //{
    //    var firstDayMonth = new DateTime(sysdate(db).Year, sysdate(db).Month, 1);
    //    var lastDayMonth = firstDayMonth.AddDays(-1);
    //    return firstDayMonth;
    //}



    //public static DateTime dateonly(CustomerModelContext db)
    //{
    //    var dateTimeResult = db.Duals.FromSqlRaw("SELECT SYSDATE FROM DUAL;").ToListAsync();

    //    // Extract the date part from the first (and only) result
    //    var dateOnly = dateTimeResult.Result.Select(x => x.SysDate).SingleOrDefault();
    //    var date = dateOnly.Date;
    //    return (DateTime)date;
    //}
    public static DateTime sysdatewithouttime(CustomerModelContext db)
    {
        var dateTimeResult = db.Duals.FromSqlRaw("SELECT SYSDATE FROM DUAL;").ToListAsync();

        // Extract the date part from the first (and only) result
        var dateOnly = dateTimeResult.Result.Select(x => x.SysDate).SingleOrDefault();
        var date = dateOnly.Date;
        return (DateTime)date;
    }
    public static DateTime sysdatewithtime(CustomerModelContext db)
        {
            var date = db.Duals.FromSqlRaw("Select sysdate from dual;").ToListAsync();
            var timeonly = date.Result.Select(x => x.SysDate).SingleOrDefault();
            return timeonly;
        }


    //public static (DateTime sysdate, TimeSpan time) GetSysTime(CustomerModelContext db)
    //{
    //    var date = db.Duals.FromSqlRaw("Select sysdate from dual;").ToListAsync();
    //    var sysdateWithTime = date.Result.Select(x => x.SysDate).SingleOrDefault();
    //    var timeOnly = sysdateWithTime.TimeOfDay;
    //    return (sysdateWithTime.Date, timeOnly);
    //}
    //"HH:mm:ss", CultureInfo.InvariantCulture

    public static TimeSpan CalculateLateTime(DateTime punchTimeString, DateTime empPunchString)
    {
       
        TimeSpan lateTime = punchTimeString - empPunchString;

        // Return the total minutes of late time
        return lateTime;
    }

    //date and time
    public static string Timeformat()
    {
        dynamic result = "";

        string connectionString = "User Id=mactech;Password=tech#1234;Data Source=10.192.5.15:1521/macuat";


        string sql = "select sysdate from dual";
        //string sql = @"update table detail set staff_id=500 where staff_name='Anju'";

        using (OracleConnection conn = new OracleConnection(connectionString))
        {
            conn.Open();

            using (OracleCommand cmd = new OracleCommand(sql, conn))
            using (OracleDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Console.WriteLine("SALARY: " + reader["salary"] + ", STAFF_ID: " + reader["staff_id"]);
                    Console.WriteLine("currentdate: " + reader["sysdate"]);
                    //object result = cmd.ExecuteScalar();
                    result = cmd.ExecuteScalar();
                    return result?.ToString();
                }

                return result?.ToString();

            }

        }


    }

    public static string FirstdayofMonth()
    {
        dynamic result = "";

        string connectionString = "User Id=mactech;Password=tech#1234;Data Source=10.192.5.15:1521/macuat";


        string sql = "SELECT TRUNC(SYSDATE, 'MM') AS first_day FROM dual;";
        //string sql = @"update table detail set staff_id=500 where staff_name='Anju'";

        using (OracleConnection conn = new OracleConnection(connectionString))
        {
            conn.Open();

            using (OracleCommand cmd = new OracleCommand(sql, conn))
            using (OracleDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    // Console.WriteLine("SALARY: " + reader["salary"] + ", STAFF_ID: " + reader["staff_id"]);
                    Console.WriteLine("currentdate: " + reader["sysdate"]);
                    //object result = cmd.ExecuteScalar();
                    result = cmd.ExecuteScalar();
                    return result?.ToString();
                }

                return result?.ToString();

            }

        }


    }

    //date only
    public static string GetCurrentTime()
    {
        string timeOnly = null;
        string connectionString = "User Id=mactech;Password=tech#1234;Data Source=10.192.5.15:1521/macuat";



        using (OracleConnection conn = new OracleConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT TO_CHAR(TRUNC(SYSDATE), 'YYYY-MM-DD') AS current_date FROM dual";

            using (OracleCommand cmd = new OracleCommand(query, conn))
            {
                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        timeOnly = reader.GetString(0);
                    }
                }
            }
        }

        return timeOnly;
    }

    public static string GetFirstDayNumber()
    {
        string day = null;
        string connectionString = "User Id=mactech;Password=tech#1234;Data Source=10.192.5.15:1521/macuat";

        using (OracleConnection conn = new OracleConnection(connectionString))
        {
            conn.Open();

            // Get just the day part ('DD') from the first day of the current month
            string query = "SELECT TO_CHAR(TRUNC(SYSDATE, 'MM'), 'DD') FROM dual";

            using (OracleCommand cmd = new OracleCommand(query, conn))
            {
                using (OracleDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        day = reader.GetString(0); // This will be "01"
                    }
                }
            }
        }

        return day;
    }




}


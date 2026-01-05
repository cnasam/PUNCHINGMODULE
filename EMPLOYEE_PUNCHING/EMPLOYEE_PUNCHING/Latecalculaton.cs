namespace EMPLOYEE_PUNCHING
{
    public class Latecalculaton
    {


        static double CalculateLateTime(string punchTimeString, string empPunchString)
        {
            // Convert strings to TimeSpan
            TimeSpan punchTime = TimeSpan.Parse(punchTimeString);
            TimeSpan empPunch = TimeSpan.Parse(empPunchString);

            // Calculate late time
            TimeSpan lateTime = empPunch - punchTime;

            // Return the total minutes of late time
            return lateTime.TotalMinutes;
        }
    }
}

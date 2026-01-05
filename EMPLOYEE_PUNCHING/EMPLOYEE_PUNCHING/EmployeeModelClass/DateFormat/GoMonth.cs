namespace CustomerModule.ModelClass.DateFormat
{
    public class GoMonth
    {


        public static DateTime GMonth(DateTime dateInput, int no)
        {
            DateTime dt = dateInput;
            DateTime tempDt = dt.AddMonths(no);

            if (tempDt.Day > dt.Day)
            {
                string formattedDate = $"{dt.Day:00}-{tempDt.ToString("MMM")}-{tempDt.Year:0000}";
                return DateTime.ParseExact(formattedDate, "dd-MMM-yyyy", null);
            }
            else
            {
                return dt.AddMonths(no);
            }
        }














    }
}

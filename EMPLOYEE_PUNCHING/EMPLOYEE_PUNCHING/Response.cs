namespace EMPLOYEE_PUNCHING
{
    public class Response
    {

        public int responseCode { get; set; }

        public System.Text.Json.JsonElement data { get; set; }
        public string message { get; set; }
    }
}

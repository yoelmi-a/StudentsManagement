namespace StudentsManagement
{
    /// <summary>
    /// Generic class to handle operation results with success status and message
    /// </summary>
    public class Result
    {
        public string Message { get; set; }
        public bool Success { get; set; }
        public dynamic Data { get; set; }

        public Result(bool success, string message, dynamic data = null)
        {
            Success = success;
            Message = message;
            Data = data;
        }
    }
}

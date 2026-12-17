using System.Net;

namespace TichuCounter.Model;

public class ErrorResponseException : Exception
{
    public string Title { get; }
    public string Detail { get; }
    public int StatusCode { get; }
    public string CustomErrorCode { get; }

    private ErrorResponseException(string title, string detail, int status, string customErrorCode) : base($"{title}-{customErrorCode}: {detail}")
    {
        Title = title;
        Detail = detail;
        StatusCode = status;
        CustomErrorCode = customErrorCode;
    }

    public static ErrorResponseException NotFound(Guid id, string objectName)
    {
        return new ErrorResponseException("Not Found", $"No {objectName} found for Id '{id}'", (int) HttpStatusCode.NotFound, "NOT_FOUND");
    }
}

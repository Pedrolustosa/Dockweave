namespace Dockweave.API.Errors;

public static class ProblemCodes
{
    public static string FromStatus(int? status)
    {
        return status switch
        {
            400 => "bad_request",
            401 => "unauthorized",
            403 => "forbidden",
            404 => "not_found",
            405 => "method_not_allowed",
            415 => "unsupported_media_type",
            429 => "too_many_requests",
            >= 500 => "internal_error",
            _ => $"error_{status}"
        };
    }
}

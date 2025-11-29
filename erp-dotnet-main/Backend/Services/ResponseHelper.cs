using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;


public static class ApiResponseHelper
{
    public static IActionResult CreateSuccessResponse<T>(T data, string message = "Success")
    {
        var response = new
        {
            Message = message,
            Data = data
        };

        return new OkObjectResult(response); // Mengembalikan status 200 OK dengan data
    }

    public static IActionResult CreateErrorResponse(string errorMessage)
    {
        var response = new
        {
            Message = "Error",
            Error = errorMessage
        };

        return new ObjectResult(response) // Mengembalikan status 500 dengan pesan error
        {
            StatusCode = StatusCodes.Status500InternalServerError
        };
    }

    public static IActionResult CreateNotFoundResponse(string? errorMessage)
    {
        var response = new
        {
            Message = "Not Found",
            Error = errorMessage
        };

        return new NotFoundObjectResult(response); // Mengembalikan status 404 Not Found
    }

    public static IActionResult CreateNoContentResponse()
    {

        return new NoContentResult(); // Mengembalikan status 204 No Content
    }
}

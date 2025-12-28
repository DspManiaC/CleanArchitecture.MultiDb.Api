using Application.Interfaces;
using Dapper;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Text;

namespace Infrastructure.Middleware;

public class GlobalLoggingMiddleware
{
  private readonly RequestDelegate _next;

  public GlobalLoggingMiddleware(RequestDelegate next)
  {
    _next = next;
  }

  public async Task Invoke(HttpContext context, IDbConnectionFactory dbFactory)
  {
    // 1. Read Request
    context.Request.EnableBuffering();
    var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();
    context.Request.Body.Position = 0;

    // 2. Capture Response
    var originalBodyStream = context.Response.Body;
    using var responseBody = new MemoryStream();
    context.Response.Body = responseBody;

    try
    {
      await _next(context); // Run the actual API request
    }
    catch (Exception ex)
    {
      // If the Controller crashes, we still want to log it, then re-throw
      Console.WriteLine($"Controller Error: {ex.Message}");
      throw;
    }

    // 3. Read Response
    context.Response.Body.Position = 0;
    var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
    context.Response.Body.Position = 0;

    // 4. Log to Database (dhruvlog)
    try
    {
      using var db = dbFactory.CreateConnection("dhruvlog");
      var sql = @"INSERT INTO apilogs (path, method, requestbody, responsebody, timestamp) 
            VALUES (@Path, @Method, @Req, @Res, @Time)";

      await db.ExecuteAsync(sql, new
      {
        Path = context?.Request?.Path.Value ?? string.Empty,
        Method = context?.Request?.Method ?? string.Empty,
        Req = requestBody,
        Res = responseText,
        Time = DateTime.UtcNow
      });
    }
    catch (Exception ex)
    {
      // Fallback logging (e.g. Console) if DB logging fails, to prevent API crash
      Console.WriteLine($"Logging failed: {ex.Message}");
    }

    await responseBody.CopyToAsync(originalBodyStream);
  }
}
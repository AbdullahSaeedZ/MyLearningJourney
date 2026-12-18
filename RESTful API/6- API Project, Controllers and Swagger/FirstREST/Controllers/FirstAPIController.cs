using Microsoft.AspNetCore.Mvc;

// What is a Controller?
// A controller is the entry point (link / حلقة وصل) between the outside HTTP world
// and your backend C# application.
// - It does NOT hold heavy business logic or SQL queries (keep controllers thin).
// - Its job is to receive incoming HTTP requests (URL, verb, headers, parameters),
//   call your Business Logic Layer (BLL / Services), and return an HTTP response
//   (status code + data, usually JSON).

// What is Swagger (Swashbuckle / OpenAPI)?
// Swagger is an interactive API documentation tool and a built-in client simulator
// that runs in your browser.
// - It reads your controllers and endpoints to generate a visual UI automatically.
// - It lets you test endpoints without building a real frontend or opening Postman.

// What happens when you run the API project?
// 1. Kestrel (ASP.NET Core's web server) starts listening on a local port
//    defined in Properties/launchSettings.json (e.g., http://localhost:5041).
// 2. Your browser opens Swagger UI at http://localhost:5041/swagger, acting as
//    the client application.
// 3. When you execute an endpoint in Swagger, it sends an HTTP request to that port.
// 4. ASP.NET Core routes the request to the matching controller and method (Action),
//    processes it on the server, and sends back the HTTP response (status code + result).

// Full system architecture (high-level):
// Frontend (Client / UI Layer: Angular, mobile app, Swagger, Postman)
//   └── Backend (Server)
//         ├── API Layer (Controllers - HTTP / JSON entry point)
//         ├── Business Logic Layer (BLL / Services - core rules)
//         └── Data Access Layer (DAL / Repositories - DB communication)
//               └── Database (SQL Server, PostgreSQL, etc.)


namespace FirstREST.Controllers
{
    // [Route("api/[controller]")] maps incoming requests to "api/{controllerName}".
    // The [controller] placeholder automatically takes the class name (FirstAPIController)
    // and strips the "Controller" suffix -> resulting route: api/FirstAPI
    [Route("api/[controller]")]
    // [ApiController] enables API-specific behaviors: automatic model validation
    // (400 Bad Request) and automatic parameter binding.
    [ApiController]
    public class FirstAPIController : ControllerBase
    {
        // Routing matches the HTTP verb ([HttpGet], [HttpPost], etc.) plus the route template.
        // When a controller has multiple GET endpoints, each one needs a distinct route name
        // (e.g., "GetMyName", "GetYourName") so ASP.NET Core knows which method to invoke.
        [HttpGet("GetMyName")]
        public string GetMyName() => "My name is Abdullah";

        // Query parameters (like ?yourName=Ali) are automatically bound to method arguments.
        // The optional Name property (Name = "Sdf") gives the route a logical name internally
        // (useful for link generation), separate from the URL path "GetYourName".
        [HttpGet("GetYourName", Name = "Sdf")]
        public string GetYourName(string yourName) => $"Your name is {yourName}";

        // Multiple query parameters are passed like: /api/FirstAPI/Sum2Numbers?a=5&b=3
        [HttpGet("Sum2Numbers")]
        public int Sum2Numbers(int a, int b) => a + b;
    }
}

// PROJECT STRUCTURE OVERVIEW

// Properties/launchSettings.json:
//   Defines local development run profiles, including Kestrel URLs/ports (e.g., 5041),
//   browser launch behavior (launchBrowser/launchUrl), and ASPNETCORE_ENVIRONMENT.
//   General: Startup settings for running the server on your own machine only.

// appsettings.json:
//   Stores global key-value configuration loaded in all environments, such as
//   connection strings, logging levels, API keys, and custom app settings.
//   General: The main settings file shared by the whole application everywhere.

// appsettings.Development.json:
//   Overrides matching keys from appsettings.json when ASPNETCORE_ENVIRONMENT
//   is set to "Development" during local execution.
//   General: Local-only setting overrides so you can test without touching production config.

// Program.cs:
//   Serves as the application entry point (Main()), registers framework services via
//   builder.Services, builds the HTTP middleware pipeline, and calls app.Run().
//   General: The app's starting point that sets up ASP.NET Core and boots the server.
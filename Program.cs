var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Simple Hello World route
app.MapGet("/", () => "Hello World from .NET 8!");

// HTML page route
app.MapGet("/page", () => Results.Content(@"
<!DOCTYPE html>
<html>
<head>
    <title>Hello World - .NET 8</title>
    <style>
        body { 
            font-family: Arial, sans-serif; 
            margin: 50px; 
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
        }
        .container { 
            max-width: 600px; 
            margin: 0 auto; 
            text-align: center; 
            background: rgba(255,255,255,0.1);
            padding: 30px;
            border-radius: 15px;
            backdrop-filter: blur(10px);
        }
        h1 { color: #fff; margin-bottom: 20px; }
        .info { 
            background: rgba(255,255,255,0.2); 
            padding: 20px; 
            border-radius: 10px; 
            margin: 20px 0; 
        }
        .btn {
            background: #4CAF50;
            color: white;
            padding: 10px 20px;
            text-decoration: none;
            border-radius: 5px;
            display: inline-block;
            margin: 10px;
        }
        .btn:hover { background: #45a049; }
    </style>
</head>
<body>
    <div class='container'>
        <h1>🎉 Hello World from .NET 8!</h1>
        <div class='info'>
            <p><strong>This is a simple .NET 8 web application</strong></p>
            <p>✅ Built for Jenkins CI/CD pipeline demo</p>
            <p>✅ Ready for Docker deployment</p>
            <p>✅ Perfect for Kubernetes</p>
            <p>✅ Modern minimal API</p>
        </div>
        <a href='/api/hello' class='btn'>JSON API</a>
        <a href='/health' class='btn'>Health Check</a>
        <a href='/info' class='btn'>System Info</a>
    </div>
</body>
</html>
", "text/html"));

// JSON API route
app.MapGet("/api/hello", () => new { 
    message = "Hello World from .NET 8 API!", 
    timestamp = DateTime.Now,
    framework = ".NET 8",
    version = "1.0.0",
    environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
    machineName = Environment.MachineName,
    platform = Environment.OSVersion.ToString()
});

// Health check route
app.MapGet("/health", () => new { 
    status = "healthy", 
    time = DateTime.Now,
    uptime = Environment.TickCount64,
    dotnetVersion = Environment.Version.ToString()
});

// System info route
app.MapGet("/info", () => new {
    application = "Hello World .NET 8",
    version = "1.0.0",
    framework = Environment.Version.ToString(),
    platform = Environment.OSVersion.ToString(),
    architecture = Environment.Is64BitProcess ? "x64" : "x86",
    machineName = Environment.MachineName,
    userDomain = Environment.UserDomainName,
    currentDirectory = Environment.CurrentDirectory,
    environmentVariables = new {
        aspnetcoreEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"),
        path = Environment.GetEnvironmentVariable("PATH")?.Split(';').Take(3).ToArray()
    }
});

app.Run();

using FlightPlanApi.Auth;
using FlightPlanApi.Data;
using Microsoft.AspNetCore.Authentication;
using System.Reflection;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("flightplan", new OpenApiInfo
    {
        Title = "Flight Plan API",
        Version = "v1",
        Description = "Todd Boothroyd Web API Demo"
    });
    options.AddSecurityDefinition("basicAuth", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "basic",
        In = ParameterLocation.Header,
        Description = "Basic authentication using your username and password."
    });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("basicAuth", document, null),
            new List<string>()
        }
    });
    options.EnableAnnotations();

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});
builder.Services
    .AddAuthentication("BasicAuthentication")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>(
        authenticationScheme: "BasicAuthentication",
        configureOptions: null);
builder.Services.AddHybridCache(options => {
    options.MaximumPayloadBytes = 10 * 1024 * 1024;
    options.MaximumKeyLength = 256;
});

builder.Services.AddScoped<DatabaseAdapter>();
builder.Services.AddScoped<IDatabaseAdapter, CachedFlightPlanService>();
builder.Services.AddScoped<IDatabase, TextDatabase>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI( options => 
    options.SwaggerEndpoint(
        "/swagger/flightplan/swagger.json",
        "Flight Plan API v1"));
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();



using System.Text.Json.Serialization;
using BAMWatchtower.Modules.Auth.Extensions;
using BAMWatchtower.Modules.Towns.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

var dbConnectionString = builder.Configuration.GetConnectionString("bamwatchtower-db")
    ?? throw new InvalidOperationException("Connection string 'bamwatchtower-db' not found.");

// AddAuthModule registers Identity, cookie auth, authorization policies, and ICurrentUser
builder.Services.AddAuthModule(dbConnectionString);
builder.Services.AddTownsModule(dbConnectionString);

// CORS for local React dev server — credentials required for cookie auth
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseDeveloperExceptionPage();
}

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();
app.MapAccountEndpoints();
app.MapAdminEndpoints();
app.MapTownsEndpoints();
app.MapPlayersEndpoints();

app.Run();


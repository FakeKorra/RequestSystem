using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using RequestAPI.Repositories;
using RequestAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        o.JsonSerializerOptions.Encoder =
            JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        o.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(o =>
    o.AddDefaultPolicy(p =>
        p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var dataPath = Path.Combine(
    AppContext.BaseDirectory, "Data", "requests.json");

builder.Services.AddSingleton<IRequestRepository>(
    new JsonRequestRepository(dataPath));
builder.Services.AddScoped<IRequestService, RequestService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "RequestAPI v1");
    c.RoutePrefix = "swagger";
});

app.UseCors();
app.MapControllers();
app.Run();
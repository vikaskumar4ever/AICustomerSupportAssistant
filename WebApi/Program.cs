using System.Security.Cryptography;
using System.Text;
using AICustomerSupportAssistant.Application;
using AICustomerSupportAssistant.Infrastructure;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ISupportData,DemoSupportData>();
builder.Services.AddHttpClient<ISupportAssistant,AzureSupportAssistant>(client=>{
 var endpoint=builder.Configuration["AzureOpenAI:ChatUrl"] ?? throw new InvalidOperationException("Missing AzureOpenAI:ChatUrl");
 client.BaseAddress=new Uri(endpoint);
 client.DefaultRequestHeaders.Add("api-key",builder.Configuration["AzureOpenAI:Key"] ?? throw new InvalidOperationException("Missing AzureOpenAI:Key"));
 client.Timeout=TimeSpan.FromSeconds(60);
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o=>{
 o.AddSecurityDefinition("DemoKey",new Microsoft.OpenApi.Models.OpenApiSecurityScheme{Type=Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,Name="X-Api-Key",In=Microsoft.OpenApi.Models.ParameterLocation.Header});
 o.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement{{new Microsoft.OpenApi.Models.OpenApiSecurityScheme{Reference=new Microsoft.OpenApi.Models.OpenApiReference{Type=Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,Id="DemoKey"}},Array.Empty<string>()}});
});
var app=builder.Build();
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}

app.UseExceptionHandler();
app.MapPost("/api/support/ask",async (AskRequest request,HttpContext context,ISupportAssistant assistant,CancellationToken ct)=>{
 var key=app.Configuration["Support:DemoKey"];
 var supplied=context.Request.Headers["X-Api-Key"].ToString();
 if(string.IsNullOrEmpty(key)||!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key),Encoding.UTF8.GetBytes(supplied))) return Results.Unauthorized();
 if(string.IsNullOrWhiteSpace(request.Question)||request.Question.Length>2000) return Results.BadRequest(new{error="Question must contain 1–2000 characters."});
 return Results.Ok(new{answer=await assistant.AskAsync("demo",request.Question,ct)});
});
app.Run();
public sealed record AskRequest(string Question);

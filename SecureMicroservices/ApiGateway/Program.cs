using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("ocelot.json");

builder.Services.AddOcelot();
string authProviderKey = "IdentityApiKey";
builder.Services.AddAuthentication()
    .AddJwtBearer(authProviderKey, opts =>
    {
        opts.Authority = "https://localhost:5002";
        opts.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateAudience = false
        };
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
await app.UseOcelot();

app.MapControllers();
app.MapGet("/", () => "Hello World!");

app.Run();

using IdentityServer;
using IdentityServerHost;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIdentityServer()
    .AddInMemoryClients(Config.Clients)
    .AddInMemoryIdentityResources(Config.IdentityResources)
    //.AddInMemoryApiResources(Config.ApiResources)
    .AddInMemoryApiScopes(Config.ApiScopes)
    .AddTestUsers(TestUsers.Users)
    .AddDeveloperSigningCredential();

builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("*")
            .WithHeaders("*")
            .WithMethods("*")
            .SetPreflightMaxAge(TimeSpan.FromSeconds(100));
    });
});

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseCors();
app.UseStaticFiles();
app.UseRouting();
app.UseIdentityServer();

app.UseAuthorization();

app.MapRazorPages();

app.Run();

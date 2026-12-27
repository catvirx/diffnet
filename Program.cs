using System.Security.Claims;
using Diffnet.Data;
using Diffnet.Services;
using Diffnet.Components;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting.StaticWebAssets;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

if (builder.Configuration.GetValue<bool>("UseStaticWebAssets"))
{
    StaticWebAssetsLoader.UseStaticWebAssets(builder.Environment, builder.Configuration);
}

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();





builder.Services.AddSingleton<ChatService>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddScoped<CurrentUserService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<UserRelationshipService>();
builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseSqlite("Data Source=diffnet.db"));
builder.Services.AddAuthentication("Cookies").AddCookie("Cookies");
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{

    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();

app.MapPost("/api/set-cookie", async (HttpContext ctx, string userId) =>
{
    var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, userId) };
    var identity = new ClaimsIdentity(claims, "Cookies");
    await ctx.SignInAsync("Cookies", new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = true });
    return Results.Ok();
});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
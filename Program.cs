using ExpenseTracker.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IExpenseService, ExpenseService>();

// --- AWS IAM Identity Center (OIDC) interactive login -----------------------
// The API drives the login: an unauthenticated request is redirected to IAM
// Identity Center, which redirects back to /signin-oidc, and the resulting
// session is kept in an encrypted cookie.
var oidc = builder.Configuration.GetSection("Authentication:Oidc");
var authority = oidc["Authority"];
var authEnabled = !string.IsNullOrWhiteSpace(authority);

if (authEnabled)
{
    builder.Services
        .AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
        })
        .AddCookie(options =>
        {
            options.Cookie.Name = "ExpenseTracker.Auth";
            options.Cookie.SameSite = SameSiteMode.Lax;
        })
        .AddOpenIdConnect(options =>
        {
            options.Authority = authority;
            options.ClientId = oidc["ClientId"];
            options.ClientSecret = oidc["ClientSecret"];

            // Authorization Code + PKCE — the flow IAM Identity Center uses for
            // browser-based apps.
            options.ResponseType = "code";
            options.UsePkce = true;

            // Keep the id/access tokens so downstream code can read them if needed.
            options.SaveTokens = true;
            options.GetClaimsFromUserInfoEndpoint = true;

            options.CallbackPath = "/signin-oidc";
            options.SignedOutCallbackPath = "/signout-callback-oidc";

            options.Scope.Clear();
            foreach (var scope in oidc.GetSection("Scopes").Get<string[]>() ?? new[] { "openid" })
            {
                options.Scope.Add(scope);
            }

            options.TokenValidationParameters.NameClaimType = "email";
        });

    builder.Services.AddAuthorization(options =>
    {
        // Everything requires an authenticated user unless it opts out with
        // [AllowAnonymous] / .AllowAnonymous(). This also gates Swagger.
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();
    });
}
else
{
    builder.Services.AddAuthorization();
}

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// Start the OIDC login. `returnUrl` lets the SPA/Swagger send the user back to
// where they were after a successful sign-in.
app.MapGet("/login", (string? returnUrl) =>
        Results.Challenge(
            new AuthenticationProperties { RedirectUri = returnUrl ?? "/" },
            new[] { OpenIdConnectDefaults.AuthenticationScheme }))
    .AllowAnonymous();

// Clear the local cookie and sign out at IAM Identity Center.
app.MapPost("/logout", () =>
        Results.SignOut(
            new AuthenticationProperties { RedirectUri = "/" },
            new[]
            {
                CookieAuthenticationDefaults.AuthenticationScheme,
                OpenIdConnectDefaults.AuthenticationScheme
            }))
    .AllowAnonymous();

// Who am I — handy for the frontend to check the current session.
app.MapGet("/me", (HttpContext ctx) =>
        Results.Ok(new
        {
            name = ctx.User.Identity?.Name,
            claims = ctx.User.Claims.Select(c => new { c.Type, c.Value })
        }));

app.MapControllers();

app.Run();

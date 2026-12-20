using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sabel.Api.Data;
using Sabel.Api.Models;
using Sabel.Api.Seed;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Sabel") ?? "Data Source=sabel.db";
builder.Services.AddDbContext<SabelDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddIdentityApiEndpoints<ApplicationUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SabelDbContext>();
builder.Services.Configure<IdentityOptions>(options => options.SignIn.RequireConfirmedAccount = false);
builder.Services.AddAuthorization();
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy =>
{
    var origins = builder.Configuration.GetSection("Frontend:Origins").Get<string[]>() ?? ["http://localhost:5173"];
    policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
}));
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0,
            AutoReplenishment = true
        }));
});
builder.Services.AddOpenApi();

var app = builder.Build();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

await DatabaseSeeder.InitializeAsync(app.Services, app.Configuration);

app.MapGet("/api/health", () => Results.Ok(new { status = "ok", service = "Sabel Frozen Foods API" }))
    .WithName("Health").WithTags("System");

var catalog = app.MapGroup("/api/catalog").WithTags("Catalog");
catalog.MapGet("/groups", async (SabelDbContext db, CancellationToken ct) =>
    Results.Ok(await db.ProductGroups.AsNoTracking().OrderBy(x => x.SortOrder)
        .Select(x => new { id = x.Id, label = x.Name }).ToListAsync(ct)));
catalog.MapGet("/products", async (SabelDbContext db, string? search, string? groupId, CancellationToken ct) =>
{
    var query = db.Products.AsNoTracking().Where(p => p.IsActive);
    if (!string.IsNullOrWhiteSpace(groupId)) query = query.Where(p => p.GroupId == groupId);
    if (!string.IsNullOrWhiteSpace(search)) query = query.Where(p => EF.Functions.Like(p.Name, $"%{search.Trim()}%"));
    var products = await query.OrderBy(p => p.Group!.SortOrder).ThenBy(p => p.SortOrder)
        .Select(p => new { p.Id, p.Name, p.Price, groupId = p.GroupId, group = p.Group!.Name, p.ImageUrl, p.Badge, p.Unit, p.SortOrder })
        .ToListAsync(ct);
    return Results.Ok(products);
});
catalog.MapPut("/products/{id}/price", async (string id, PriceUpdateRequest request, SabelDbContext db, CancellationToken ct) =>
{
    if (request.Price < 0 || request.Price > 100_000_000) return Results.ValidationProblem(new Dictionary<string, string[]> { ["price"] = ["Price must be between 0 and 100,000,000."] });
    var product = await db.Products.SingleOrDefaultAsync(p => p.Id == id, ct);
    if (product is null) return Results.NotFound();
    product.Price = request.Price;
    await db.SaveChangesAsync(ct);
    return Results.Ok(new { product.Id, product.Price });
}).RequireAuthorization(policy => policy.RequireRole("Admin"));

var auth = app.MapGroup("/api/auth").WithTags("Authentication").RequireRateLimiting("auth");
auth.MapIdentityApi<ApplicationUser>();
auth.MapGet("/me", (System.Security.Claims.ClaimsPrincipal principal) =>
    Results.Ok(new { id = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, email = principal.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value, name = principal.FindFirst("name")?.Value }))
    .RequireAuthorization();

app.Run();

public sealed record PriceUpdateRequest(decimal Price);

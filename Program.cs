using Microsoft.EntityFrameworkCore;
using TP1_ASP_Core.Data;
using MongoDB.Driver;
using TP1_ASP_Core.Services;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.Repositories;

using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection2")));

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection3")));

builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<IGenericRepository<Movie>>(sp =>
    new GenericRepository<Movie>(sp.GetRequiredService<ApplicationDbContext>()));
builder.Services.AddScoped<IGenericRepository<Genre>>(sp =>
    new GenericRepository<Genre>(sp.GetRequiredService<ApplicationDbContext>()));
builder.Services.AddScoped<IGenericRepository<Customer>>(sp =>
    new GenericRepository<Customer>(sp.GetRequiredService<RentalDbContext>()));
builder.Services.AddScoped<IGenericRepository<Rental>>(sp =>
    new GenericRepository<Rental>(sp.GetRequiredService<RentalDbContext>()));
builder.Services.AddScoped<IGenericRepository<MembershipType>>(sp =>
    new GenericRepository<MembershipType>(sp.GetRequiredService<RentalDbContext>()));
builder.Services.AddSingleton<IMongoClient>(_ =>
    new MongoClient(builder.Configuration["MongoDb:ConnectionString"]));


builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase(builder.Configuration["MongoDb:DatabaseName"]));

builder.Services.AddDefaultIdentity<ApplicationUser>(o => o.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();
builder.Services.AddRazorPages();

builder.Services.Configure<IdentityOptions>(o =>
{
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = true;
    o.Password.RequireUppercase = true;
    o.Password.RequireNonAlphanumeric = false;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Convention-based routing
// app.MapControllerRoute(
//    name: "byRelease",
//    pattern: "Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}",
//    defaults: new { controller = "Movie", action = "ByRelease" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages();

app.Run();

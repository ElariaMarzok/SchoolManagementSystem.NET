using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mini_School.Data;
using Mini_School.Interfaces;
using Mini_School.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();



// Razor Pages for Identity UI
builder.Services.AddRazorPages();


//connect with database 
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
}
)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SchoolDbContext>();




// Cookie configuration
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

//builder.Services.AddScoped(
//    typeof(IGenaricRepo<>),
//    typeof(GenaricRepositories<>)
//);


builder.Services.AddScoped<IGradeRepository , GradeRepository>();
builder.Services.AddScoped<IClassRepository , ClassRepository>();
builder.Services.AddScoped<IStudentRepository , StudentRepository>();
builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();


// who user now 
app.UseAuthentication();
// what role has
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

app.Run();

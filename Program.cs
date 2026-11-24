using Amazon.S3;
using Amazon.Runtime;
using Cauldron.Data;
using Cauldron.Models;
using Cauldron.Services;
using Cauldron.State;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var awsOptions = builder.Configuration.GetSection("AWS");
var region = Amazon.RegionEndpoint.GetBySystemName(awsOptions["Region"]);
var credentials = new BasicAWSCredentials(awsOptions["AccessKey"], awsOptions["SecretKey"]);

// Add services to the container.
builder.Services.AddSingleton<IAmazonS3>(new AmazonS3Client(credentials, region));
builder.Services.AddScoped<S3Service>();

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddDbContext<AppDbContext>(options =>
  options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<UserSessionState>();
builder.Services.AddScoped<RecipeService>();
builder.Services.AddScoped<PantryService>();

builder.Services.AddDefaultIdentity<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<AppDbContext>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

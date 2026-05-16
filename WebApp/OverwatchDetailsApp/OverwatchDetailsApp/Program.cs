using ClassesLibrary;
using DatabaseAccessLayers.Reviews;
using DatabaseInsertLibrary.Heroes;
using DatabaseInsertLibrary.PlayerData;
using DatabaseInsertLibrary.Products;
using DatabaseInsertLibrary.Users;
using ManagersLibrary;
using SharedLibrary.Interface;
using UsersLibrary;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession( options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<IDBInsertHeroInfo, DBInsertHeroInfo>();
builder.Services.AddScoped<IDBGetAllHeroes, DBGetAllHeroes>();
builder.Services.AddScoped<HeroManager>();

builder.Services.AddScoped<IDBGetAllProducts, DBGetAllProducts>();
builder.Services.AddScoped<IDBInsertProduct, DBInsertProduct>();
builder.Services.AddScoped<ProductManager>();

builder.Services.AddScoped<IDBGetPlayerData, DBGetPlayerData>();
builder.Services.AddScoped<IDBInsertPlayerData, DBInsertPlayerData>();
builder.Services.AddScoped<PlayerManager>();

builder.Services.AddScoped<IDBGetUserData, DBGetUserData>();
builder.Services.AddScoped<IDBChangeUserData, DBChangeUserData>();
builder.Services.AddScoped<UserManager>();

builder.Services.AddScoped<IDBGetAllReviews, DBGetAllReviews>();
builder.Services.AddScoped<IDBInsertReview, DBInsertReview>();
builder.Services.AddScoped<ReviewManager>();

//Fix This Build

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

app.UseAuthorization();

app.UseSession();

app.MapRazorPages();

app.Run();

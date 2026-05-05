var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the container.
builder.Services.AddControllersWithViews();

// 2. HttpClient පාවිච්චි කිරීම සඳහා මෙය අනිවාර්යයෙන්ම අවශ්‍ය වේ
builder.Services.AddHttpClient();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// .NET 8 වල Static Files (CSS, JS, Images) load කිරීමට මෙය අනිවාර්යයි
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// මෙතැන තිබුණු MapStaticAssets() ඉවත් කර ඇත

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// මෙතැන තිබුණු WithStaticAssets() ඉවත් කර ඇත

app.Run();
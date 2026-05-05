var builder = WebApplication.CreateBuilder(args);

// 1. MVC පාවිච්චි කරනවා නම් (Controllers/Views) මේක ඕනේ
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 2. wwwroot එකේ තියෙන HTML, CSS, JS ෆයිල් පෙන්වන්න මේක අනිවාර්යයි
app.UseStaticFiles();

// 3. Routing පද්ධතිය සක්‍රීය කිරීම
app.UseRouting();

// 4. ආරක්ෂාව (Authentication & Authorization)
// දැනට මේවා සරලව තියමු, පස්සේ Identity දාන්න පුළුවන්
app.UseAuthentication();
app.UseAuthorization();

// 5. Default පිටුව විදියට login.html එක සෙට් කිරීම
app.MapGet("/", (context) =>
{
    context.Response.Redirect("/login.html");
    return Task.CompletedTask;
});

// 6. MVC Controller routes (අවශ්‍ය නම්)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
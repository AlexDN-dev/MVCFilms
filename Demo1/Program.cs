using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
Console.OutputEncoding = Encoding.UTF8;

var app = builder.Build();

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "films_ajouter",
    pattern: "films/ajouter",
    defaults: new { Controller = "Film", action = "Ajouter" });
app.MapControllerRoute(
    name: "films_genre",
    pattern: "films/{genre}/{action=Index}/{id?}",
    defaults: new {Controller = "Film"});
app.MapControllerRoute(
    name: "about",
    pattern: "about",
    defaults: new { Controller = "Film", action = "About" });
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Film}/{action=Index}/{id?}");


app.Run();
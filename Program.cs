using Microsoft.EntityFrameworkCore;
using RecipesMVC_MIST450.Data;
//using RecipesMVC_MIST450.Services;

namespace RecipesMVC_MIST450;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews(); //makes the MVC framework available to the application

        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection"); 

        builder.Services.AddDbContext<RecipeDbContext>(options => options.UseSqlServer(connectionString)); 

        //weather service registration
        //builder.Services.AddHttpClient<INOAAWeatherService, NOAAWeatherService>();

        //register the recipe recommendation service
        //builder.Services.AddScoped<IRecipeRecommendationService, RecipeRecommendationService>();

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

        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}

namespace Session1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews(); //Register BUlitin services for MVC
            //Regser Any services here
            
            var app = builder.Build();
            app.UseStaticFiles(); 
            //Configureand middleware here
            app.UseRouting();
            //app.MapGet("/", () => "Hello World!");
            ////app.MapGet("/Loggin", () => "Hello You Are Signed ID!");
            //app.MapGet("/Loggin", SignIn);

            //MVC
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}" 
                );
            app.Run();
        }
        public static string SignIn()
        {
            return "You Are Signed In";
        }
    }
}

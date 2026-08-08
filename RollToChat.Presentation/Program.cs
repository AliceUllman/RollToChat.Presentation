using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RollToChat.Presentation.Api;
using RollToChat.Presentation.Components;
using RollToChat.Presentation.Components.Account;
using RollToChat.Presentation.Data;
using RollToChat.Presentation.Services;

namespace RollToChat.Presentation;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorComponents().AddInteractiveServerComponents();

        //Dependency Injection here
        builder.Services.AddScoped<IApiClient, ApiClient>();

        builder.Services.AddScoped<FriendApiService>();
        builder.Services.AddScoped<UserApiService>();
        builder.Services.AddScoped<TopicApiService>();
        builder.Services.AddScoped<DiscussionThreadApiService>();
        builder.Services.AddScoped<CommentApiService>();
        builder.Services.AddScoped<ReportApiService>();
        builder.Services.AddScoped<ConversationApiService>();
        builder.Services.AddScoped<MessageApiService>();


        builder.Services.AddHttpClient("ApiClient", client =>
        {
            client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]);
        });

        //Authentication
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddScoped<IdentityUserAccessor>();
        builder.Services.AddScoped<IdentityRedirectManager>();
        builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

        builder.Services.AddAuthentication(options =>
        {
            options.DefaultScheme = IdentityConstants.ApplicationScheme;
            options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
        })
        .AddIdentityCookies();

        //Identity DbConnection
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddDbContext<RollToChattDbContext>(options => options.UseSqlServer(connectionString));

        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        //Identity
        builder.Services.AddIdentityCore<ForumUser>(options =>{ options.SignIn.RequireConfirmedAccount = false;})

        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<RollToChattDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();


        builder.Services.AddSingleton<IEmailSender<ForumUser>, IdentityNoOpEmailSender>();

        var app = builder.Build();

        //Adding some default roles
        using (var scope = app.Services.CreateScope())
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // Don't fully understand what happens here vvv
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseMigrationsEndPoint();
        }
        else
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        // Api http
        app.UseHttpsRedirection();

        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        // Add additional endpoints required by the Identity /Account Razor components.
        app.MapAdditionalIdentityEndpoints();

        app.Run();
    }
}

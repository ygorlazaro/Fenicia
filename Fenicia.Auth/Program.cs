using Fenicia.Auth.Domains.Company;
using Fenicia.Auth.Domains.Company.Interfaces;
using Fenicia.Auth.Domains.Configuration;
using Fenicia.Auth.Domains.Configuration.Interfaces;
using Fenicia.Auth.Domains.ForgotPassword;
using Fenicia.Auth.Domains.ForgotPassword.Interfaces;
using Fenicia.Auth.Domains.LoginAttempt;
using Fenicia.Auth.Domains.LoginAttempt.Interfaces;
using Fenicia.Auth.Domains.Module;
using Fenicia.Auth.Domains.Module.Interfaces;
using Fenicia.Auth.Domains.Notification;
using Fenicia.Auth.Domains.Notification.Interfaces;
using Fenicia.Auth.Domains.NotificationHistory;
using Fenicia.Auth.Domains.NotificationHistory.Interfaces;
using Fenicia.Auth.Domains.Order;
using Fenicia.Auth.Domains.Order.Interfaces;
using Fenicia.Auth.Domains.RefreshToken;
using Fenicia.Auth.Domains.RefreshToken.Interfaces;
using Fenicia.Auth.Domains.Register;
using Fenicia.Auth.Domains.Register.Interfaces;
using Fenicia.Auth.Domains.Role;
using Fenicia.Auth.Domains.Role.Interfaces;
using Fenicia.Auth.Domains.Security;
using Fenicia.Auth.Domains.Security.Interfaces;
using Fenicia.Auth.Domains.Subscription;
using Fenicia.Auth.Domains.Subscription.Interfaces;
using Fenicia.Auth.Domains.Token;
using Fenicia.Auth.Domains.Token.Interfaces;
using Fenicia.Auth.Domains.Upload;
using Fenicia.Auth.Domains.Upload.Interfaces;
using Fenicia.Auth.Domains.User;
using Fenicia.Auth.Domains.User.Interfaces;
using Fenicia.Auth.Domains.UserRole;
using Fenicia.Auth.Domains.UserRole.Interfaces;
using Fenicia.Auth.Domains.Address;
using Fenicia.Auth.Domains.Address.Interfaces;
using Fenicia.Auth.Domains.Person;
using Fenicia.Auth.Domains.Person.Interfaces;
using Fenicia.Auth.Domains.PersonAddress;
using Fenicia.Auth.Domains.PersonAddress.Interfaces;
using Fenicia.Auth.Domains.State;
using Fenicia.Auth.Domains.State.Interfaces;
using Fenicia.Common.API.Startup;
using Fenicia.Common.Data;
using Fenicia.Common.Data.Contexts;
using Fenicia.Common.DTOs.Auth.Upload;
using Fenicia.Externals.Email;

namespace Fenicia.Auth;

internal static class Program
{
    public static void Main(string[] args)
    {
        var configuration = new ConfigurationManager();
        var commonApiSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.Common.json");

        if (!File.Exists(commonApiSettingsPath))
        {
            throw new FileNotFoundException($"Could not find shared appsettings.json at {commonApiSettingsPath}");
        }

        configuration.AddJsonFile(commonApiSettingsPath, false, true);
        configuration.AddEnvironmentVariables();

        var builder = WebApplication.CreateBuilder(args);
        builder.Configuration.AddConfiguration(configuration);

        builder.AddFeniciaLogging().AddFeniciaRateLimiting(configuration).AddFeniciaCors()
            .AddFeniciaAuthentication(configuration).AddFeniciaControllers().AddFeniciaLocalization()
            .AddFeniciaDependencyInjection(() =>
            {



                builder.Services.AddTransient<IBrevoProvider, BrevoProvider>();
                builder.Services.AddSingleton<ICompanyContext, CompanyContext>();
                builder.Services.AddHttpContextAccessor();
                builder.Services.AddScoped<IUploadService, UploadService>();
                builder.Services.AddScoped<IUploadRepository, UploadRepository>();
                builder.Services.AddScoped<IUserRepository, UserRepository>();
                builder.Services.AddScoped<IUserRoleRepository, UserRoleRepository>();
                builder.Services.AddScoped<IRoleRepository, RoleRepository>();
                builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
                builder.Services.AddScoped<IConfigurationRepository, ConfigurationRepository>();
                builder.Services.AddScoped<IForgotPasswordRepository, ForgotPasswordRepository>();
                builder.Services.AddScoped<IModuleRepository, ModuleRepository>();
                builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
                builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
                builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
                builder.Services.AddScoped<IAddressRepository, AddressRepository>();
                builder.Services.AddScoped<IPersonRepository, PersonRepository>();
                builder.Services.AddScoped<IPersonAddressRepository, PersonAddressRepository>();
                builder.Services.AddScoped<IStateRepository, StateRepository>();
                builder.Services.AddScoped<ISecurityService, SecurityService>();
                builder.Services.AddScoped<ILoginAttemptService, LoginAttemptService>();
                builder.Services.AddScoped<ICompanyService, CompanyService>();
                builder.Services.AddScoped<IUserService, UserService>();
                builder.Services.AddScoped<IUserRoleService, UserRoleService>();
                builder.Services.AddScoped<IRoleService, RoleService>();
                builder.Services.AddScoped<IModuleService, ModuleService>();
                builder.Services.AddScoped<Lazy<IModuleService>>(sp => new Lazy<IModuleService>(() => sp.GetRequiredService<IModuleService>()));
                builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
                builder.Services.AddScoped<ITokenService, TokenService>();
                builder.Services.AddScoped<IRegisterService, RegisterService>();
                builder.Services.AddScoped<INotificationService, NotificationService>();
                builder.Services.AddScoped<IConfigurationService, ConfigurationService>();
                builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
                builder.Services.AddScoped<IForgotPasswordService, ForgotPasswordService>();
                builder.Services.AddScoped<IAddressService, AddressService>();
                builder.Services.AddScoped<IPersonService, PersonService>();
                builder.Services.AddScoped<IPersonAddressService, PersonAddressService>();
                builder.Services.AddScoped<IStateService, StateService>();
                builder.Services.AddScoped<IOrderService, OrderService>();
                builder.Services.AddScoped<IOrderRepository, OrderRepository>();
                builder.Services.AddScoped<INotificationHistoryRepository, NotificationHistoryRepository>();
                builder.Services.AddScoped<INotificationHistoryService, NotificationHistoryService>();
                builder.Services.Configure<UploadOptions>(configuration.GetSection("Upload"));
            }).AddFeniciaDbContext<DefaultContext>(configuration, "Fenicia.Auth", "Auth");

        var app = builder.Build();

        app.UseFeniciaLocalization();

        if (Environment.GetEnvironmentVariable("ASPNETCORE_TESTING") != "true")
        {
            DbInitializer.DbInitializer.InitializeAsync(app.Services).GetAwaiter().GetResult();
        }

        app.UseCors(app.Environment.IsDevelopment() ? "DevCors" : "RestrictedCors");
        app.UseStaticFiles();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}

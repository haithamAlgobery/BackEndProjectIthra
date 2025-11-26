using FluentValidation.AspNetCore;
using FluentValidation;
using Infrastructure.Data;
using Infrastructure.FolderRepository.IRepository;
using Infrastructure.FolderRepository.Repository;
using Infrastructure.FolderUnitOfWork;
using Infrastructure.Helpers;
using Infrastructure.ManagmentFiles;
using Infrastructure.Services.IManagerServices;
using Infrastructure.Services.ManagerServices;
using Infrastructure.SettingsClass;
using Infrastructure.SettingsClass.ValidationSettings;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using WebApiProject.Extenstion;
using WebApiProject.Helpers;
using WebApiProject.Services.ServicesAuth;
using Infrastructure.Validators.ContentValidator;
using Infrastructure.Limitations;
using Infrastructure.Services.GlobalNotificationServices;
using Infrastructure.Hubs;
using Infrastructure.Services.NotificationServicesByHeb;
using Infrastructure.ConnectionManagmaint;
using Infrastructure.EmailService;
using Infrastructure.CacheService;
using Infrastructure.ContentBrowserCache;
using WebApiProject.Services.UsernameGeneratorService;
using Infrastructure.CacheService.view;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;






var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

builder.Services.Configure<ValidationSettings>(
    builder.Configuration.GetSection("ValidationSettings"));
builder.Services.Configure<MailSettings>(
    builder.Configuration.GetSection("MailSettings"));




var frontendOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>();

builder.Services.Configure<SwaggerAuthOptions>(
    builder.Configuration.GetSection("SwaggerAuth"));


builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", policy =>
    {
        // أسلوب آمن: حدّد origins حرفياً
        policy.WithOrigins(frontendOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();

      
    });
});



// Add services to the container.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<IRepositoryTags, RepositoryTags>();


builder.Services.AddScoped<IManagerFiles, ManagerFile>();

builder.Services.AddScoped<IAuthServices, AuthServices>();

builder.Services.AddScoped<ICategoryServices, CategoryServices>();

builder.Services.AddScoped<ITypeContentServices, TypeConetntServices>();

builder.Services.AddScoped<IContentServices, ContentServices>();

builder.Services.AddScoped<IResourceServives, ResourceService>();

builder.Services.AddScoped<IFileServices, FileServices>();


builder.Services.AddScoped<ITagServices, TagServices>();


builder.Services.AddScoped<ICommentServices, CommentServices>();


builder.Services.AddScoped<IReactionServices, ReactionService>();


builder.Services.AddScoped<IFavoriteServices, FavoriteServices>();

builder.Services.AddSingleton<IViewCacheService, ViewCacheService>(); // Singleton ok for IMemoryCache
builder.Services.AddScoped<IViewService, ViewService>();


builder.Services.AddMemoryCache();

builder.Services.AddScoped<IDataBasicServices, DataBasicServices>();

builder.Services.AddScoped<IFileDownloadServices, FileDownloadServices>();

builder.Services.AddScoped<IReportTypeServices, ReportTypeServices>();

builder.Services.AddScoped<IReportServices, ReportServices>();

builder.Services.AddScoped<IUserServices, UserServices>();


builder.Services.AddScoped<IRoleServices, RoleServices>();

builder.Services.AddSingleton<HelperOptions>();

builder.Services.AddScoped<IContentBrowserRepository, ContentBrowserRepository>();
builder.Services.AddScoped<IContentBrowserServices, ContentBrowserServices>();

builder.Services.AddScoped<ILimitationRepository, LimitationRepository>();
builder.Services.AddScoped<IServiceLimitation, ServiceLimitation>();

builder.Services.AddScoped<IRegistrUserRepository, RegistrUserRepository>();

builder.Services.AddScoped<IRegistryServices, RegistryServices>();

builder.Services.AddScoped<IGlobalNotificationRepository, GlobalNotificationRepository>();

builder.Services.AddScoped<IGlobalNotificationService, GlobalNotificationService>();
builder.Services.AddScoped<INotificationServiceByHeb, NotificationServiceByHeb>();

builder.Services.AddSingleton<IConnectionManager, ConnectionManager>();

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<IEmailIntegrationService, EmailIntegrationService>();

builder.Services.AddScoped<ICacheServiceMain, CacheServiceMain>();

builder.Services.AddScoped<IContentBrowserCache, ContentBrowserCache>();
builder.Services.AddScoped<IUsernameGenerator, UsernameGenerator>();
builder.Services.AddScoped<IRepositoryContent, RepositoryContent>();

builder.Services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddDbContext<MyAppDBContext>(options =>
{
    options.UseSqlServer(
    builder.Configuration.GetConnectionString("conText"));
});



builder.Services.AddControllers().AddFluentValidation();

builder.Services.AddValidatorsFromAssembly(typeof(CreateNewContentDtoValidator).Assembly);

ValidatorOptions.Global.LanguageManager.Culture = new System.Globalization.CultureInfo("en");

builder.Services.AddSignalR();

builder.Services.AddIdentity<ModelUser, IdentityRole>(options =>
{
    // تعطيل التعقيدات في كلمة المرور
    options.Password.RequireDigit = false;              // لا يشترط رقم
    options.Password.RequireLowercase = false;          // لا يشترط حرف صغير
    options.Password.RequireUppercase = false;          // لا يشترط حرف كبير
    options.Password.RequireNonAlphanumeric = false;    // لا يشترط رموز خاصة مثل @ أو #
    options.Password.RequiredLength = 5;                // الطول الأدنى مثلاً 3 أحرف
    options.Password.RequiredUniqueChars = 1;           // عدد الأحرف الفريدة الأدنى
})
.AddEntityFrameworkStores<MyAppDBContext>()
.AddDefaultTokenProviders();


builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));

builder.Services.AddOptionsJWT(builder.Configuration);

builder.Services.AddRateLimiter(options =>
{
    // تعريف سياسة محددة للاسم "Fixed"
    options.AddFixedWindowLimiter("Fixed", opt =>
    {
        opt.PermitLimit = 100; // عدد الطلبات المسموح بها لكل نافذة
        opt.Window = TimeSpan.FromSeconds(10); // النافذة الزمنية (كل 10 ثواني)
        opt.QueueLimit = 2; // كم طلب إضافي يُسمح بالانتظار
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});




// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.OptionsSwagger();



var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMiddleware<SwaggerAuthMiddleware>();

    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowAnyOrigins");
app.UseCors("CorsPolicy");

app.UseStaticFiles();  // مهم لو بتشغل HTML من نفس المشروع




app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapHub<NotificationHub>("/hubs/notification");


app.MapControllers();
app.MapControllers().RequireRateLimiting("Fixed");

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;
await Startup.SeedData(services);

app.Run();

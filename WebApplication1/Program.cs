using Application.CacheService;
using Application.Common;
using Application.ConfigFileFirstKindService;
using Application.ConfigFileSecondKindService;
using Application.ConfigFileThirdKindService;
using Application.ConfigMajorKindService;
using Application.ConfigMajorService;
using Application.ConfigPrimaryKeyService;
using Application.ConfigPublicCharService;
using Application.EmailService;
using Application.EngageInterviewService;
using Application.EngagemajorreleaseService;
using Application.EngageresumeService;
using Application.HumanFileService;
using Application.MajorChangeService;
using Application.PositionPermissionService;
using Application.PositionService;
using Application.Profiles;
using Application.SalaryGrantQueryService;
using Application.SalaryGrantReviewService;
using Application.SalaryPaymentMethodService;
using Application.SalaryStandardService;
using Application.UsersService;
using Domain.Repository;
using EFCore.Repositorys;
using Service;
using SqlCore;
using SqlSugar;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{

    #region 为Swagger JSON and UI设置xml文档注释路径 
    string basePath = Path.GetDirectoryName(typeof(Program).Assembly.Location);//获取应用程序所在目录（绝对，不受工作目录影响，建议采用此方法获取路径）
    string xmlPath = Path.Combine(basePath, "WebApplication1.xml");
    c.IncludeXmlComments(xmlPath);
    #endregion
});
{  //注册上下文
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddAutoMapper(typeof(UsersProfiles));
    builder.Services.AddAutoMapper(typeof(EngagemajorreleaseProfiles));
    builder.Services.AddAutoMapper(typeof(ConfigFileFirstKindProfiles));
    builder.Services.AddAutoMapper(typeof(ConfigFileSecondKindProfiles));
    builder.Services.AddAutoMapper(typeof(ConfigFileThirdKindProfiles));
    builder.Services.AddAutoMapper(typeof(ConfigPublicCharProfiles));
    builder.Services.AddAutoMapper(typeof(ConfigMajorKindProfiles));
    builder.Services.AddAutoMapper(typeof(ConfigMajorProfiles));
    builder.Services.AddAutoMapper(typeof(EngageResumeProfiles));
    builder.Services.AddAutoMapper(typeof(EngageInterviewProfiles));
    builder.Services.AddAutoMapper(typeof(HumanFileProfiles));
    builder.Services.AddAutoMapper(typeof(HumanFileDigProfiles));
    builder.Services.AddAutoMapper(typeof(SalaryStandardProfile));
    builder.Services.AddAutoMapper(typeof(ConfigPrimaryKeyProfiles));
    builder.Services.AddAutoMapper(typeof(MajorChangeProfiles));
    builder.Services.AddAutoMapper(typeof(PositionProfiles));
    builder.Services.AddAutoMapper(typeof(PositionPermissionProfiles));

    //配置下划线转换

    builder.Services.AddAutoMapper(typeof(SalaryPaymentMethodProfiles));



    //配置下划线转换
    

    //配置下划线转换


    //注册服务
    builder.Services.AddScoped<IEmailService, EmailService>();

    builder.Services.AddScoped<IUsersService, UsersService>();
    builder.Services.AddScoped<IUsersRepository, UsersRepositorys>();
    builder.Services.AddScoped<IPositionPermissionRepository, PositionPermissionRepository>();

    builder.Services.AddScoped<IEngagemajorreleaseService, EngagemajorreleaseService>();
    builder.Services.AddScoped<Iengage_major_releaseRepository, EngagemajorreleaseRepositorys>();

    builder.Services.AddScoped<IConfigFileFirstKindService, ConfigFileFirstKindService>();
    builder.Services.AddScoped<IConfig_file_first_kindResitory, Config_file_first_kindRepositorys>();

    builder.Services.AddScoped<IConfigFileSecondKindService, ConfigFileSecondKindService>();
    builder.Services.AddScoped<IConfigFileSecondKindRepository, ConfigFileSecondKindRepositorys>();

    builder.Services.AddScoped<IConfigFileThirdKindService, ConfigFileThirdKindService>();
    builder.Services.AddScoped<IConfigFilethirdKindRepository, ConfigFileThirdKindRepositorys>();

    builder.Services.AddScoped<IConfigPublicCharService, ConfigPublicCharService>();
    builder.Services.AddScoped<IConfigPublicCharRepository, ConfigPublicCharRepositorys>();

    builder.Services.AddScoped<IConfigMajorKindService, ConfigMajorKindService>();
    builder.Services.AddScoped<IConfigMajorKindRepository, ConfigMajorKindRepositorys>();

    builder.Services.AddScoped<IConfigMajorService, ConfigMajorService>();
    builder.Services.AddScoped<IConfigMajorRepository, ConfigMajorRepositorys>();

    builder.Services.AddScoped<IEngageresumeService, EngageresumeService>();
    builder.Services.AddScoped<IEngageresumeRepository, EngageResumeRepositorys>();

    builder.Services.AddScoped<IHumanFileService, HumanFileService>();
    builder.Services.AddScoped<IHumanFileRepository, HumanFileRepositorys>();

    builder.Services.AddScoped<IHumanFileRepository, HumanFileRepositorys>();

    builder.Services.AddScoped<IHumanFileRepository, HumanFileRepositorys>();

    builder.Services.AddScoped<IHumanFileDigRepository, HumanFileDigRepositorys>();

    builder.Services.AddScoped<ISalaryStandardRepository, SalaryStandardRepositorys>();
    builder.Services.AddScoped<ISalaryStandardService, SalaryStandardService>();

    builder.Services.AddScoped<IConfigPrimaryKeyService, ConfigPrimaryKeyService>();
 
    builder.Services.AddScoped<IConfigPrimaryKeyService,ConfigPrimaryKeyService>();

    builder.Services.AddScoped<ISalaryPaymentMethodRepository, SalaryPaymentMethodRepositorys>();
    builder.Services.AddScoped<ISalaryPaymentMethodService, SalaryPaymentMethodService>();

    builder.Services.AddScoped<ISalaryGrantRepository, SalaryGrantRepositorys>();

    builder.Services.AddScoped<ISalaryGrantReviewRepository, SalaryGrantReviewRepositorys>();
    builder.Services.AddScoped<ISalaryGrantReviewService, SalaryGrantReviewService>();

    builder.Services.AddScoped<ISalaryGrantQueryRepository, SalaryGrantQueryRepositorys>();
    builder.Services.AddScoped<ISalaryGrantQueryService, SalaryGrantQueryService>();

    builder.Services.AddScoped<IConfigPrimaryKeyService, ConfigPrimaryKeyService>();
    builder.Services.AddScoped<IConfigPrimaryKeyRepository, ConfigPrimaryKeyRepositorys>();

    builder.Services.AddScoped<IEngageInterviewServices, EngageInterviewServices>();
    builder.Services.AddScoped<IEngageInterviewResitory, EngageInterviewRepositorys>();
    builder.Services.AddScoped<IFileService, FileService>();//创建照片上传服务

    builder.Services.AddScoped<IPositionRepository, PositionRepositorys>();
    builder.Services.AddScoped<IPositionService, PositionService>();

    builder.Services.AddScoped<IPositionPermissionRepository, PositionPermissionRepository>();
    builder.Services.AddScoped<IPositionPermissionService, PositionPermissionService>();


    builder.Services.AddScoped<IMajorChangeRepository, MajorChangeRepositorys>();
    builder.Services.AddScoped<IMajorChangeServices, MajorChangeService>();

    builder.Services.AddScoped<IEngageInterviewResitory, EngageInterviewRepositorys>();
    builder.Services.AddScoped<IEngageInterviewServices, EngageInterviewServices>();

    // 在你的注册服务区域添加这一行
    builder.Services.AddScoped<IEmailService, EmailService>();
    builder.Services.AddScoped<Application.CacheService.ICacheService, Application.CacheService.CacheService>();

    //IEngageresumeRepository
    builder.Services.AddScoped(sp => new SqlSugarUsersContext(
            new SqlSugarClient(new ConnectionConfig()
            {
                ConnectionString = builder.Configuration.GetSection("SqlServer")["Connection"], //数据库连接串
                DbType = DbType.SqlServer,      //数据库类型
                IsAutoCloseConnection = true, //自动释放

            },
            db =>
            {
                db.Aop.OnLogExecuting = (sql, pars) =>
                {
                    Console.WriteLine(sql);//生成执行Sql语句
                };
            }

            )
        ));
    // 添加 Redis 连接
    builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
    {
        var configuration = ConfigurationOptions.Parse("localhost:6379");
        configuration.AbortOnConnectFail = false;
        return ConnectionMultiplexer.Connect(configuration);
    });

    // 添加 Redis 分布式缓存
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = "localhost:6379";
        options.InstanceName = "HR_";
    });



}
string[] urls = new[] {
        "http://localhost:8080",
        "http://localhost:8081",
        "http://localhost:8082",
        "http://localhost:8083",
         "http://localhost:8084"
    };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins(urls)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials());
});

var app = builder.Build();
app.UseStaticFiles();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 重要：必须添加 UseCors
app.UseCors("AllowFrontend");  // 必须在 UseHttpsRedirection 之前

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

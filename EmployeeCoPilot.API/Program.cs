using EmployeeCoPilot.API.DatabaseEngine.Reader;
using EmployeeCoPilot.API.Filters;
using EmployeeCoPilot.API.Middlewares;
using EmployeeCoPilot.API.Models;
using EmployeeCoPilot.API.UIBuilders;
using EmployeeCoPilot.BusinessLogic.Cache;
using EmployeeCoPilot.DataAccess.Models;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(CustomExceptionFilter));
});


builder.Services.AddHttpClient();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
            .AllowAnyHeader();
        });
});

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("AllowSpecificOrigins", policy =>
//    {
//        policy.WithOrigins("http://172.20.68.38:5555") // Replace with your frontend's origin
//              .AllowAnyMethod()
//              .AllowAnyHeader();
//    });
//});

//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//registering the dataaccess and business logic

//builder.Services.AddScoped<UserAccountDataAccess>();
////builder.Services.AddScoped<UserAccountRoleService>();

builder.Services.AddMemoryCache();
builder.Services.AddHttpContextAccessor();
// Register the master service
builder.Services.AddScoped<UserAccountBusinessLogic>();

// Register the ApplicationForms service
builder.Services.AddScoped<ApplicationFormBusinessLogic>();



// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "My API",
        Version = "v1"
    });
});

builder.Services.AddSingleton<CacheService>();
builder.Services.AddSingleton<DbReaderFactory>();
//builder.Services.AddScoped<WorkflowInstanceStepStatusBusinessLogic>();
//builder.Services.AddScoped<WorkflowInstanceStatusBusinessLogic>();


builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

builder.Services.AddScoped<ApplicationUIManager>();
builder.Services.AddScoped<HTMLTemplatesEngine>();
builder.Services.AddScoped<UIContent>();
//builder.Services.AddScoped<ApplicationFormComponentBusinessLogic>();
//builder.Services.AddCors(options =>
//{
//    options.AddDefaultPolicy(
//        policy =>
//        {
//            policy.WithOrigins("*");
//        });
//});
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Enable CORS middleware
//app.UseCors("AllowSpecificOrigins");

//app.UseCors("CustomPolicy");

app.UseCors("AllowAll");

app.UseAuthenticationMiddleware();

app.UseAuthorization();

app.MapControllers();
app.Run();

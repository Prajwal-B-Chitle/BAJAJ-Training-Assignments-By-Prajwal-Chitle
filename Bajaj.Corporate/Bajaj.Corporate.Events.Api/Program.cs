using Asp.Versioning;
using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Application.Service;
using Bajaj.Corporate.Events.Dal;
using Bajaj.Corporate.Events.Domain;
using Bajaj.Corporate.Events.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

    var resolver = new DefaultJsonTypeInfoResolver();
    resolver.Modifiers.Add(typeInfo =>
    {
        if (typeInfo.Type == typeof(User))
        {
            var passwordProperty = typeInfo.Properties.FirstOrDefault(property => property.Name == nameof(User.Password));
            if (passwordProperty != null)
                passwordProperty.ShouldSerialize = (_, _) => false;
        }
    });
    options.JsonSerializerOptions.TypeInfoResolver = resolver;

});

//string policyName = "BajajPolicy";
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy(policyName, policy =>
//    {
//        policy.AllowAnyHeader();
//        policy.AllowAnyMethod();
//        policy.WithOrigins("http://localhost:5500", "http://localhost:4200", "http://localhost:3000", "http://localhost:5173");
//    });
//});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(options =>
    {
        options.AllowAnyHeader();
        options.AllowAnyMethod();
        options.AllowAnyOrigin();
    });
});

builder.Services.AddScoped<ISecurityRepository, SecurityRepository>();
builder.Services.AddScoped<ITokenGenerator, TokenGeneratorService>();
builder.Services.AddScoped<SecurityService>();

// Register DbContext
builder.Services.AddDbContext<Bajaj.Corporate.Events.Dal.DbContext>();

// API Versioning
builder.Services.AddApiVersioning(setup =>
{
    setup.AssumeDefaultVersionWhenUnspecified = true;
    setup.DefaultApiVersion = new ApiVersion(1, 0);
    setup.ReportApiVersions = true;

    setup.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("X-Api-Version"));

}).AddMvc();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["BajajJwt:Secret"])),
        ValidateIssuer = false,
        ValidateAudience = false,
    };
});

// OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<RolesService>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<UsersService>();

builder.Services.AddScoped<IOrganizationRepository, OrganizationRepository>();
builder.Services.AddScoped<OrganizationsService>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<DepartmentsService>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<EmployeesService>();
builder.Services.AddScoped<IEventCategoryRepository, EventCategoryRepository>();
builder.Services.AddScoped<EventCategoriesService>();
builder.Services.AddScoped<IVenueRepository, VenueRepository>();
builder.Services.AddScoped<VenuesService>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<EventsService>();
builder.Services.AddScoped<IEventSessionRepository, EventSessionRepository>();
builder.Services.AddScoped<EventSessionsService>();
builder.Services.AddScoped<IEventRegistrationRepository, EventRegistrationRepository>();
builder.Services.AddScoped<EventRegistrationsService>();
builder.Services.AddScoped<IEventFeedbackRepository, EventFeedbackRepository>();
builder.Services.AddScoped<EventFeedbacksService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}
app.UseCors();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
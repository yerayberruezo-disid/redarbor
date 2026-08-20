var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options => JsonOptionsConfiguration.Configure(options.JsonSerializerOptions));

builder.Services
    .AddOptions<AuthenticationOptions>()
    .Bind(builder.Configuration.GetSection(AuthenticationOptions.SectionName));

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateEmployeeRequestValidator>();
builder.Services.AddMediatR(typeof(GetEmployeesQuery).Assembly);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton<TokenService>();

var authenticationOptions = builder.Configuration
    .GetSection(AuthenticationOptions.SectionName)
    .Get<AuthenticationOptions>() ?? new AuthenticationOptions();

var signingKey = new SymmetricSecurityKey(TokenService.GetSigningKeyBytes(authenticationOptions.SigningKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = authenticationOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = authenticationOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Redarbor API",
        Version = "v1"
    });

    var bearerScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = JwtBearerDefaults.AuthenticationScheme
        }
    };

    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, bearerScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        [bearerScheme] = Array.Empty<string>()
    });
});

var app = builder.Build();

const string DockerEnvironmentName = "Docker";

ValidateAuthenticationConfiguration(app.Services.GetRequiredService<IOptions<AuthenticationOptions>>().Value);

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment(DockerEnvironmentName))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<RedarborDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();

static void ValidateAuthenticationConfiguration(AuthenticationOptions options)
{
    if (string.IsNullOrWhiteSpace(options.Issuer) ||
        string.IsNullOrWhiteSpace(options.Audience) ||
        string.IsNullOrWhiteSpace(options.SigningKey) ||
        options.TokenExpirationMinutes <= 0 ||
        string.IsNullOrWhiteSpace(options.TestUser.Username) ||
        string.IsNullOrWhiteSpace(options.TestUser.Password))
    {
        throw new InvalidOperationException("Authentication settings are not fully configured.");
    }
}

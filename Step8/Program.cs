using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Use((HttpContext context, RequestDelegate next) =>
{
    var user = context.User;

    string userName = context.Request.Headers["UserName"];

    if(userName == "Arsheed")
    {
        var isAuthenticated = context.User.Identity.IsAuthenticated;

        //We need to prepare the Identity

        // Claims = userInfo

        var claims = new List<Claim>()
        { 
            new Claim(ClaimTypes.Name, "Arsheed"),
            new Claim(ClaimTypes.HomePhone, "8432872394"),
            new Claim(ClaimTypes.Email, "arsheed.muz@gmail.com"),
            new Claim(ClaimTypes.Country, "India")
        };

        var identity = new ClaimsIdentity("CustomAuthentication");
        context.User = new ClaimsPrincipal(identity);

        var isAuthenticatedAfter = context.User.Identity.IsAuthenticated;


    }



    return next(context);

});
   

app.UseSwaggerUI();
app.UseSwagger();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

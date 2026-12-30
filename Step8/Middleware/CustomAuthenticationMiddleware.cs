using System.Security.Claims;

namespace Step8.Middleware
{

    public class CustomAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        //Execute for every incoming Request
        public async Task invokeAsync(HttpContext context)
        {
            var user = context.User;

            string? userName = context.Request.Headers["UserName"];

            if (userName == "Arsheed")
            {
                var isAuthenticated = context.User.Identity?.IsAuthenticated;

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

                var isAuthenticatedAfter = context.User.Identity?.IsAuthenticated;
                }
            await _next(context);
        }
    }

    
}

using Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controller;

public static class HomeController
{
    public static WebApplication MaperControllerHome(this WebApplication app)
    {
        var group = app.MapGroup("home");

        group
            .MapGet("client",
                async ([FromServices] IHomeService service) =>
                {
                    var response = await service.ObterAsync();
                    return Results.Ok(response);
                });

        return app;
    }
}
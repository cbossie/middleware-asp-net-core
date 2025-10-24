using Microsoft.AspNetCore.Mvc;
using MiddlewareApp.Middleware;

namespace MiddlewareApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VariousErrors : Controller
{
    static Random _rnd = new Random(DateTime.Now.Millisecond);


    [HttpGet("{id}")]
    public async Task<IActionResult>Get(int id) 
    {
        var rand = _rnd.Next(1,9);
        
        return GenerateOutput(rand);
    }

    ActionResult GenerateOutput(int id)
    {
        return id switch
        {
            1 => BadRequest(new DataOutput("Bad Request Generated",id)),
            2 => Unauthorized(new DataOutput("Unauthorized Generated",id)),
            4 => NotFound(new DataOutput("Not Found Generated", id)),
            5 => StatusCode(409, new DataOutput("Conflict Generated",id)),
            6 => StatusCode(500, new DataOutput("Internal Server Error Generated",id)),
            7 => StatusCode(503, new DataOutput("Service Unavailable Generated",id)),
            8 => throw new HttpResponseException( 500, $"Exception Generated for {id}"),
            _ => Ok(new DataOutput("Success", 42))
        };
    }


}


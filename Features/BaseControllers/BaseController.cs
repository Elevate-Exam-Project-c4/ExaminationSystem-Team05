using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace exam_system.Features.BaseControllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class BaseController : ControllerBase
    {
    }
}

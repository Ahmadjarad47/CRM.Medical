using CRM.Medical.Application.Features.Users.Constants;
using Microsoft.AspNetCore.Authorization;

namespace CRM.Medical.API.Controllers.Admin;

/// <summary>Base for all admin-area controllers; only the Admin role may enter.</summary>
[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin")]
public abstract class AdminBaseController : ControllerBase;

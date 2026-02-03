using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Ozon.Controllers;

public abstract class ApiBaseController : ControllerBase
{
   public Guid UserId => !User.Identity.IsAuthenticated
       ? Guid.Empty
       : Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
}
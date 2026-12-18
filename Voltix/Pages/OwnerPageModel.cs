using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Voltix.Data;

[Authorize(Roles = "Owner")]
public class OwnerPageModel : PageModel
{
    
    public int CurrentOwnerId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
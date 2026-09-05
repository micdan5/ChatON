using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Webserver.Backend;
using Webserver.Services;

namespace Webserver.Pages;

public class LoginModel : PageModel
{
    public string? ErrorMessage { get; set; }
    public bool? CameFromClient { get; set; } = false;

    private readonly ILogger<LoginModel> _logger;

    public LoginModel(ILogger<LoginModel> logger)
    {
        _logger = logger;
    }

    public IActionResult OnGet()
    {
        CameFromClient = TempData.Peek("CameFromClient") as bool?;

        if (User?.Identity?.IsAuthenticated == true)
        {
            return LocalRedirect("~/");
        }

        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        Users U = new Users();
        Authentication A = new Authentication();
        // userId=www.aintleakinmymail%40gmail.com&password=never&__RequestVerificationToken=CfDJ...
        var userId = Request.Form["userId"].ToString();
        var password = Request.Form["password"].ToString();
        // cors later
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(password))
        {
            ErrorMessage = "Please enter both username and password.";
            return Page();
        }
        var result = await U.ConfirmUser(password, null, userId);
        if (!result.Contains("success"))
        {
            ErrorMessage = result;
            return Page();
        }
        int id = await U.GetIDByEmail(userId);
        await A.LogMeIn(HttpContext, id);
        //ViewData["Error"] = ErrorMessage;
        if (CameFromClient == true)
        {
            return Redirect("/mobile/account/check.do");
        }
        return LocalRedirect("~/");
    }
}

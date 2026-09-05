using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Webserver.Backend;
using Webserver.Services;

namespace Webserver.Pages;

public class RegisterModel : PageModel
{
    public string? ErrorMessage { get; set; }
    public bool? CameFromClient { get; set; } = false;

    private readonly ILogger<RegisterModel> _logger;

    public RegisterModel(ILogger<RegisterModel> logger)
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
        var username = Request.Form["username"].ToString();
        // cors later
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(username))
        {
            ErrorMessage = "Please fill in all the fields.";
            return Page();
        }
        var result = await U.CreateUser(username, password, userId);
        if (!result.Contains("success"))
        {
            ErrorMessage = result;
            return Page();
        }

        int id = await U.GetIDByEmail(userId);
        await A.LogMeIn(HttpContext, id);
        if (CameFromClient == true)
        {
            return Redirect("/mobile/account/check.do");
        }
        //ViewData["Error"] = ErrorMessage;
        return LocalRedirect("~/");
    }
}

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TP1_ASP_Core.Models;
using TP1_ASP_Core.Services;

namespace TP1_ASP_Core.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICustomerService _customers;

    public RegisterModel(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        ICustomerService customers)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _customers = customers;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public class InputModel
    {
        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = "";

        [Required, StringLength(100)]
        [Display(Name = "Ville")]
        public string City { get; set; } = "";

        [Required, StringLength(100, MinimumLength = 8)]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = "";

        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le mot de passe")]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet(string? returnUrl = null) => ReturnUrl = returnUrl;

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        if (!ModelState.IsValid) return Page();

        var user = new ApplicationUser { UserName = Input.Email, Email = Input.Email, City = Input.City };
        var result = await _userManager.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        Customer? customer = null;
        try
        {
            customer = new Customer { Name = Input.Email, Email = Input.Email, MembershipTypeId = 1 };
            await _customers.CreateAsync(customer);

            user.CustomerId = customer.Id;
            if (!(await _userManager.UpdateAsync(user)).Succeeded)
                throw new InvalidOperationException("Mise à jour de l'utilisateur impossible.");
            if (!(await _userManager.AddToRoleAsync(user, "Customer")).Succeeded)
                throw new InvalidOperationException("Attribution du rôle impossible.");
        }
        catch (Exception)
        {
            if (customer is { Id: > 0 })
                await _customers.DeleteAsync(customer.Id);
            await _userManager.DeleteAsync(user);

            ModelState.AddModelError(string.Empty, "L'inscription a échoué, veuillez réessayer.");
            return Page();
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return LocalRedirect(returnUrl);
    }
}
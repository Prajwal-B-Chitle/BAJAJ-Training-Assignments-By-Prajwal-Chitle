using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using eCommerce.Application.Service;
using eCommerce.Mvc.UI.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace eCommerce.Mvc.UI.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private const string CustomerRole = "Customer";
    private const string AdminRole = "Admin";

    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IUserStore<ApplicationUser> _userStore;
    private readonly IUserEmailStore<ApplicationUser> _emailStore;
    private readonly ILogger<RegisterModel> _logger;
    private readonly IEmailSender _emailSender;
    private readonly IConfiguration _configuration;
    private readonly OrdersService _ordersService;

    public RegisterModel(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IUserStore<ApplicationUser> userStore,
        SignInManager<ApplicationUser> signInManager,
        ILogger<RegisterModel> logger,
        IEmailSender emailSender,
        IConfiguration configuration,
        OrdersService ordersService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _userStore = userStore;
        _emailStore = GetEmailStore();
        _signInManager = signInManager;
        _logger = logger;
        _emailSender = emailSender;
        _configuration = configuration;
        _ordersService = ordersService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public IList<AuthenticationScheme>? ExternalLogins { get; set; }

    public class InputModel
    {
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = default!;

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = default!;

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string? ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Please select a role.")]
        [Display(Name = "Register as")]
        public string Role { get; set; } = CustomerRole;

        [MaxLength(100)]
        [Display(Name = "Full name")]
        public string? FullName { get; set; }

        [MaxLength(20)]
        [Display(Name = "Phone")]
        public string? Phone { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Admin registration key")]
        public string? AdminKey { get; set; }
    }

    public async Task OnGetAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        ReturnUrl = returnUrl;
        ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

        // Only these two roles can be chosen from the form.
        if (Input.Role != CustomerRole && Input.Role != AdminRole)
        {
            ModelState.AddModelError("Input.Role", "Please select a valid role.");
        }

        // Customers must give a name (it is stored in the Customers table).
        if (Input.Role == CustomerRole && string.IsNullOrWhiteSpace(Input.FullName))
        {
            ModelState.AddModelError("Input.FullName", "Full name is required.");
        }

        // Admin registration needs the secret key from configuration.
        if (Input.Role == AdminRole)
        {
            var expectedKey = _configuration["Registration:AdminKey"];

            if (string.IsNullOrWhiteSpace(expectedKey))
            {
                ModelState.AddModelError("Input.AdminKey",
                    "Admin registration is not enabled on this server.");
            }
            else if (!KeysMatch(Input.AdminKey, expectedKey))
            {
                ModelState.AddModelError("Input.AdminKey", "Invalid admin registration key.");
            }
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Make sure both roles exist in the AspNetRoles table.
        foreach (var roleName in new[] { CustomerRole, AdminRole })
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var user = CreateUser();

        await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
        await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
        var result = await _userManager.CreateAsync(user, Input.Password);

        if (result.Succeeded)
        {
            var roleResult = await _userManager.AddToRoleAsync(user, Input.Role);

            if (!roleResult.Succeeded)
            {
                // Don't leave a user without a role behind.
                await _userManager.DeleteAsync(user);

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return Page();
            }

            _logger.LogInformation("User created a new account with role {Role}.", Input.Role);

            // Create the matching row in the Customers table.
            if (Input.Role == CustomerRole)
            {
                await CreateCustomerRecordAsync();
            }

            var userId = await _userManager.GetUserIdAsync(user);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                protocol: Request.Scheme)!;

            await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

            if (_userManager.Options.SignIn.RequireConfirmedAccount)
            {
                return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl);
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        // If we got this far, something failed, redisplay form
        return Page();
    }

    private async Task CreateCustomerRecordAsync()
    {
        try
        {
            // If a customer row already exists for this email, keep it as it is.
            var existing = await _ordersService.GetCustomerByEmailAsync(Input.Email);
            if (existing != null)
            {
                return;
            }

            // Address, city and zipcode are completed at checkout.
            await _ordersService.SaveOrUpdateCustomerAsync(
                name: Input.FullName!.Trim(),
                email: Input.Email,
                phone: Input.Phone?.Trim() ?? string.Empty,
                address: string.Empty,
                city: string.Empty,
                zipcode: 0);
        }
        catch (Exception ex)
        {
            // Registration still succeeds; checkout will create the row if this failed.
            _logger.LogError(ex, "Could not create Customers row for {Email}.", Input.Email);
        }
    }

    // Constant-time comparison so the key can't be guessed by timing.
    private static bool KeysMatch(string? provided, string expected)
    {
        if (string.IsNullOrEmpty(provided))
        {
            return false;
        }

        var a = Encoding.UTF8.GetBytes(provided);
        var b = Encoding.UTF8.GetBytes(expected);
        return CryptographicOperations.FixedTimeEquals(a, b);
    }

    private ApplicationUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<ApplicationUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor.");
        }
    }

    private IUserEmailStore<ApplicationUser> GetEmailStore()
    {
        if (!_userManager.SupportsUserEmail)
        {
            throw new NotSupportedException("The default UI requires a user store with email support.");
        }
        return (IUserEmailStore<ApplicationUser>)_userStore;
    }
}
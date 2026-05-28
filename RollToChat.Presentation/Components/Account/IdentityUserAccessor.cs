using Microsoft.AspNetCore.Identity;
using RollToChat.Presentation.Data;

namespace RollToChat.Presentation.Components.Account
{
    internal sealed class IdentityUserAccessor(UserManager<ForumUser> userManager, IdentityRedirectManager redirectManager)
    {
        public async Task<ForumUser> GetRequiredUserAsync(HttpContext context)
        {
            var user = await userManager.GetUserAsync(context.User);

            if (user is null)
            {
                redirectManager.RedirectToWithStatus("Account/InvalidUser", $"Error: Unable to load user with ID '{userManager.GetUserId(context.User)}'.", context);
            }

            return user;
        }
    }
}

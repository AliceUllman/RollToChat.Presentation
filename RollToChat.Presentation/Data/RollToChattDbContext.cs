using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RollToChat.Presentation.Data
{
    public class RollToChattDbContext(DbContextOptions<RollToChattDbContext> options) : IdentityDbContext<ForumUser>(options)
    {
    }
}

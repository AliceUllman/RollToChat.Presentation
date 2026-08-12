using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RollToChat.Presentation.Dto
{
    public class GroupMembershipDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public DateTime JoinedAt { get; set; }
    }
}

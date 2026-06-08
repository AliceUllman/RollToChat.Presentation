using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RollToChat.Presentation.Dto
{
    public class GroupDto
    {
        public int Id { get; set; }
        public string GroupName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatorId { get; set; }

        public MessageSnippetDto? LastMessage { get; set; }
        public ICollection<GroupMembershipDto> Members { get; set; } = new List<GroupMembershipDto>();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RollToChat.Presentation.Dto
{
    public class PrivateMessageDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime TimeStamp { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsPinned { get; set; }
        public bool IsEdited { get; set; }
        public bool IsRead { get; set; }

        public string? SenderId { get; set; }
        public int? ConversationId { get; set; }
        public int? GroupId { get; set; }
        public MessageSnippetDto? ReplyTo { get; set; }
    }
}

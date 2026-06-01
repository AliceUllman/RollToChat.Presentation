using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RollToChat.Presentation.Dto
{
    public class MessageSnippetDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string SenderId { get; set; }
    }
}

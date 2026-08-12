using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RollToChat.Presentation.Dto;

public class CommentDto 
{
    public int Id { get; set; }
    public string Content { get; set; }
    public DateTime TimeStamp { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsPinned { get; set; }
    public bool IsEdited { get; set; }
    public bool IsReported { get; set; }

    public int DiscussionThreadId { get; set; } 
    public string? UserId { get; set; } 
    public int? ParentCommentId { get; set; }
}

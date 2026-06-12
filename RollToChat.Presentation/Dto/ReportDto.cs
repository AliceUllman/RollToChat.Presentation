using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RollToChat.Presentation.Dto;

public class ReportDto
{
    public int Id { get; set; }
    public string Reason { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? ReporterId { get; set; }
    public int CommentId { get; set; }
    public CommentDto ReprotedComment { get; set; }
}

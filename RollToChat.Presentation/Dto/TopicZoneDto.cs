using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RollToChat.Presentation.Dto;

public class TopicZoneDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    //public string Rules { get; set; }
    public string? CreatorId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int ThreadCount { get; set; }
}

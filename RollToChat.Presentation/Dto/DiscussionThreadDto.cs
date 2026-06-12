using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RollToChat.Presentation.Dto;

public class DiscussionThreadDto
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsPinned { get; set; }
    public bool IsLocked { get; set; }
    public string? CreatorId { get; set; }
    public int TopicZoneId { get; set; }
    public int CommentCount { get; set; } //need to make a comment counter

    //First comment maybe?

}

//new DiscussionThreadDto{
//      Id
//      Title 
//      Content
//      CreatedAt
//      UpdatedAt
//      IsPinned
//      IsLocked
//      CreatorId
//      TopicZoneId
//      CommentCount 
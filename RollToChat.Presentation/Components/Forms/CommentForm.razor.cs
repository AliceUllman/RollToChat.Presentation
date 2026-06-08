using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using RollToChat.Presentation.Dto;
using RollToChat.Presentation.Services;
using System.ComponentModel.DataAnnotations;

namespace RollToChat.Presentation.Components.iduno;

public partial class CommentForm
{
    [Parameter] public int SelectedTopicId { get; set; }
    [Parameter] public int DiscussionThreadId { get; set; }
    [Parameter] public string UserId { get; set; }
    [Parameter] public int? ParentCommentId { get; set; }
    [Parameter] public EventCallback OnSubmitted { get; set; }
    private CommentModel NewComment = new();
    private async void FormSubmitted(EditContext editContext)
    {
        bool formIsValidated = editContext.Validate();

        if (formIsValidated)
        {
            var newTopic = (CommentModel)editContext.Model;

            var apiComment = new CommentDto();

            apiComment.Content = newTopic.Content;
            apiComment.UserId = UserId;
            apiComment.DiscussionThreadId = DiscussionThreadId;
            apiComment.ParentCommentId = ParentCommentId;

            await CommentApiService.SaveNewCommentAsync(SelectedTopicId, DiscussionThreadId, apiComment);

            await OnSubmitted.InvokeAsync();//with this i can reload only what needs reloading
            //await InvokeAsync(StateHasChanged);//this would reload entire page
        }
    }
}

public class CommentModel : IValidatableObject
{

    [Required(ErrorMessage = "Don't forget to add comment content")]
    public string Content { get; set; }
    //george says: rules no now, yes later

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Content.Length > 300)
        {
            yield return new ValidationResult("Comment too long, keep it below 300 characters");
        }

    }
}

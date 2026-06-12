using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;
using RollToChat.Presentation.Data;
using RollToChat.Presentation.Dto;
using RollToChat.Presentation.Services;
using System.ComponentModel.DataAnnotations;
using System.Threading;

namespace RollToChat.Presentation.Components.Forms;

public partial class DiscussionThreadForm
{
    [Parameter] public int SelectedTopicId { get; set; }
    [Parameter] public string UserId { get; set; }
    [Parameter] public EventCallback OnSubmitted { get; set; }

    private DiscussionThreadModel NewDiscussionThread = new();

    private bool addThreadClicked = false;

    private async void FormSubmitted(EditContext editContext)
    {
        bool formIsValidated = editContext.Validate();

        if (formIsValidated)
        {
            var newTopic = (DiscussionThreadModel)editContext.Model;

            var apiDiscussionThread = new DiscussionThreadDto();

            apiDiscussionThread.Title = newTopic.Title;
            apiDiscussionThread.Content = newTopic.Content;
            apiDiscussionThread.CreatorId = UserId;
            apiDiscussionThread.TopicZoneId = SelectedTopicId;

            await DiscussionThreadApiService.SaveNewDiscussionThreadAsync(SelectedTopicId, apiDiscussionThread);

            addThreadClicked = false;
            NewDiscussionThread = new();

            await OnSubmitted.InvokeAsync();//with this i can reload only what needs reloading
            //await InvokeAsync(StateHasChanged);//this would reload entire page
        }
    }
}

public class DiscussionThreadModel : IValidatableObject
{
    [Required(ErrorMessage = "Don't forget to set a discussion title")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Don't forget to add discussion content")]
    public string Content { get; set; }
    //george says: rules no now, yes later

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Title.Length > 100)
        {
            yield return new ValidationResult("Title too long, keep it below 100 characters");
        }

    }
}

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;
using RollToChat.Presentation.Data;
using RollToChat.Presentation.Dto;
using RollToChat.Presentation.Services;
using System.ComponentModel.DataAnnotations;

namespace RollToChat.Presentation.Components.Forms;

public partial class TopicForm
{
    [Parameter] public string UserId { get; set; }
    [Parameter] public EventCallback OnSubmitted { get; set; }

    private TopicModel NewTopic = new();

    private bool addTopicClicked = false;
    private bool isAdmin;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        isAdmin = authState.User.IsInRole("Admin");
    }

    private async void FormSubmitted(EditContext editContext)
    {
        bool formIsValidated = editContext.Validate();

        if (formIsValidated)
        {
            var newTopic = (TopicModel)editContext.Model;

            var apiTopic = new TopicZoneDto();

            apiTopic.Name = newTopic.Name;
            apiTopic.Description = newTopic.Description ?? "";
            apiTopic.CreatorId = UserId;

            NewTopic = new();
            addTopicClicked = false;

            await TopicApiService.SaveNewTopicAsync(apiTopic);

            await OnSubmitted.InvokeAsync();


        }
    }
}

public class TopicModel : IValidatableObject
{
    [Required(ErrorMessage = "Don't forget to name topic")]
    public string Name { get; set; }
    public string Description { get; set; } 
    //george says: rules no now, yes later

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Name.Length > 25)
        {
            yield return new ValidationResult("name too long, keep it below 25 characters");
        }

    }
}

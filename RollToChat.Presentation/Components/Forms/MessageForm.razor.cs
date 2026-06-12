using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using RollToChat.Presentation.Dto;
using System.ComponentModel.DataAnnotations;

namespace RollToChat.Presentation.Components.Forms
{
    public partial class MessageForm
    {
        [Parameter] public int SelectedConversationId { get; set; }
        [Parameter] public string UserId { get; set; }
        //[Parameter] public int? ReplyToId { get; set; }
        [Parameter] public EventCallback OnSubmitted { get; set; }

        private MessageModel NewMessage = new();
        private async void FormSubmitted(EditContext editContext)
        {
            bool formIsValidated = editContext.Validate();

            if (formIsValidated)
            {
                var newMessage = (MessageModel)editContext.Model;

                var apiMessage = new PrivateMessageDto();

                apiMessage.Content = newMessage.Content;
                apiMessage.SenderId = UserId;
                apiMessage.ConversationId = SelectedConversationId;

                await MessageApiService.SaveNewMessageAsync(UserId, apiMessage);

                NewMessage = new();

                await InvokeAsync(StateHasChanged);

                await OnSubmitted.InvokeAsync();
            }
        }
    }

    public class MessageModel : IValidatableObject
    {

        [Required]
        public string Content { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Content.Length > 500)
            {
                yield return new ValidationResult("message too long, keep it below 500 characters");
            }

        }
    }
}

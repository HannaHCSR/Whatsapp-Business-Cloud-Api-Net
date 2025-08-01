namespace WhatsAppBusinessCloudAPI.Web.ViewModel
{

    /// <summary>
    /// DO NOT USE THIS 
    /// rather use SendTemplateMessageModel
    /// </summary>
    public class SendTextMessageViewModel
    {
        public string RecipientPhoneNumber { get; set; }
        public string Message { get; set; }
        public string MessageId { get; set; }         // This may be ignored when sending a Template
    }
}

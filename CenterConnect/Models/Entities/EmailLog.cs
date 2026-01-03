namespace CenterConnect.Models.Entities
{
    public class EmailLog : BaseEntity
    {
        public string RecipientEmail { get; set; }
        public string RecipientName { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public DateTime SentDate { get; set; } = DateTime.Now;
        public string Status { get; set; } // Sent, Failed, Pending
        public string ErrorMessage { get; set; }

        // Optional: Link to related entity
        public int? MeetingId { get; set; }
        public string EmailType { get; set; } // MeetingConfirmation, EmailVerification, PasswordReset
    }
}

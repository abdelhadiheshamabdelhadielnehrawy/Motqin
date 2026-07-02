namespace Motqin.Models.Auth
{
    public class PhoneOtpAttempt
    {
        public int Id { get; set; }
        public string PhoneNumber { get; set; }

        public DateTime? LastSentAt { get; set; }
        public int ResendCount { get; set; }
        public DateTime? WindowStartAt { get; set; }
        public DateTime? BlockedUntil { get; set; }
    }
}

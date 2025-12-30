namespace JuiFoundation.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public DateTime DonationDate { get; set; } = DateTime.Now;
        public string TransactionId { get; set; } = string.Empty;
        public string Status { get; set; } = "Success";
    }

    public class Contact
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SubmittedDate { get; set; } = DateTime.Now;
    }
}
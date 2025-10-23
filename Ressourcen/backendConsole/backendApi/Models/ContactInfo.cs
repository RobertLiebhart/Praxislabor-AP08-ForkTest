namespace StempelAppCore.Models
{
    public partial class ContactInfo : BaseEntity
    {
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
        public required Address Address { get; set; }
    }
}
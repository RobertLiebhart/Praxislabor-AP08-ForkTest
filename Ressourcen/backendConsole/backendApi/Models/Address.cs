namespace StempelAppCore.Models
{
    public partial class Address : BaseEntity
    {
        public required string StreetHouseNr { get; set; }
        public required string City { get; set; }
        public required Country Country { get; set; }
    }
}
namespace StempelAppCore.Models
{
    public partial class Country : BaseEntity
    {
        public required string CountryCode { get; set; }
        public required string CountryName { get; set; }
    }
}
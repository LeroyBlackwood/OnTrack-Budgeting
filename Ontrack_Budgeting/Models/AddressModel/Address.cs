using SQLite;

namespace OnTrack_Budgeting.Models.AddressModel
{
    public sealed class Address : BaseEntity
    {
        public string Street1 { get; set; } = string.Empty;
        public string Street2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        // State association for address details
        public string StateId { get; set; } = string.Empty;
        [Ignore]
        public State? State { get; set; }

    }
}

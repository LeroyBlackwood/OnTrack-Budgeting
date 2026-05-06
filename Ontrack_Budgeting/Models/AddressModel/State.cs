using OnTrack_Budgeting.Models.AddressModel;
using SQLite;

namespace OnTrack_Budgeting.Models.AddressModel
{
    public sealed class State : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Abbreviation { get; set; } = string.Empty;

        public string CountryId { get; set; } = string.Empty;

        [Ignore]
        public Country? Country { get; set; }

        [Ignore]
        public ICollection<Address> Addresses { get; set; } = new List<Address>();
    }
}

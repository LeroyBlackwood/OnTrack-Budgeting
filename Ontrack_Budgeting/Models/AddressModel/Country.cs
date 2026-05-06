using SQLite;

namespace OnTrack_Budgeting.Models.AddressModel
{
    public sealed class Country : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        [Ignore]
        public ICollection<State> States { get; set; } = new List<State>();
    }

}

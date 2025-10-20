namespace GiaPha.Api.Models.Persons
{
    public enum PersonNameType { birth, alias, clan, religious, other }

    public class PersonName
    {
        public long NameId { get; set; }
        public long PersonId { get; set; }

        public PersonNameType NameType { get; set; } = PersonNameType.other;
        public string FullName { get; set; } = default!;
        public string? Script { get; set; }    // vi, zh-Hant, en...
        public bool IsPrimary { get; set; }

        public Person? Person { get; set; }
    }
}

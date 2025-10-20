namespace GiaPha.Api.Models.Persons
{
    public enum PersonSex { male, female, unknown }
    public enum DatePrecision { exact, year, about, range }

    public class Person
    {
        public long PersonId { get; set; }
        public long TenantId { get; set; }

        public string? GivenName { get; set; }     // tên
        public string? MiddleName { get; set; }
        public string? Surname { get; set; }       // họ
        public string? NameLocal { get; set; }     // tên bản địa (Hán/Nôm/khác)
        public PersonSex Sex { get; set; } = PersonSex.unknown;

        public DateOnly? BirthDate { get; set; }
        public DatePrecision BirthDatePrecision { get; set; } = DatePrecision.exact;

        public DateOnly? DeathDate { get; set; }
        public DatePrecision DeathDatePrecision { get; set; } = DatePrecision.exact;

        public string PrivacyLevel { get; set; } = "family"; // public|family|private
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<PersonName> Names { get; set; } = new List<PersonName>();
    }
}

namespace GiaPha.Api.Models.Places
{
    public enum PlaceType { hamlet, commune, district, province, country, other }

    public class Place
    {
        public long PlaceId { get; set; }
        public long? TenantId { get; set; }     // null = địa danh dùng chung
        public string Name { get; set; } = default!;
        public PlaceType Type { get; set; } = PlaceType.other;
        public long? ParentId { get; set; }
        public decimal? Lat { get; set; }       // DECIMAL(9,6)
        public decimal? Lng { get; set; }       // DECIMAL(9,6)
        public DateTime CreatedAt { get; set; }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using GiaPha.Api.Models.Tenants;
using GiaPha.Api.Models.Persons;
using GiaPha.Api.Models.Unions;
using GiaPha.Api.Models.Relations;
using GiaPha.Api.Models.Places;
using GiaPha.Api.Models.Events;
using PersonDatePrecision = GiaPha.Api.Models.Persons.DatePrecision;
// using EventDatePrecision = GiaPha.Api.Models.Events.DatePrecision;
using GiaPha.Api.Models.Sources;
using GiaPha.Api.Models.Media;
using GiaPha.Api.Models.Users;

namespace GiaPha.Api.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Tenant> Tenants => Set<Tenant>();
        public DbSet<Person> Persons => Set<Person>();
        public DbSet<PersonName> PersonNames => Set<PersonName>();
        public DbSet<Union> Unions => Set<Union>();
        public DbSet<ParentChild> ParentChilds => Set<ParentChild>();
        public DbSet<Place> Places => Set<Place>();
        public DbSet<EventType> EventTypes => Set<EventType>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<EventLink> EventLinks => Set<EventLink>();
        public DbSet<Source> Sources => Set<Source>();
        public DbSet<Citation> Citations => Set<Citation>();
        public DbSet<Media> Medias => Set<Media>();
        public DbSet<MediaLink> MediaLinks => Set<MediaLink>();
        public DbSet<User> Users => Set<User>();
        public DbSet<UserMembership> UserMemberships => Set<UserMembership>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            b.HasCharSet("utf8mb4");
            b.UseCollation("utf8mb4_unicode_520_ci");

            // ===== tenants =====
            b.Entity<Tenant>(e =>
            {
                e.ToTable("tenants");
                e.HasKey(x => x.TenantId);

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.Name)
                    .HasColumnName("name")
                    .HasMaxLength(255)
                    .IsRequired();

                e.Property(x => x.Slug)
                    .HasColumnName("slug")
                    .HasMaxLength(100);

                e.HasIndex(x => x.Slug).IsUnique();

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // ===== converters (enum -> string) =====
            var sexConv = new EnumToStringConverter<PersonSex>();
            var precisionConv = new EnumToStringConverter<PersonDatePrecision>();
            var nameTypeConv = new EnumToStringConverter<PersonNameType>();

            // ===== persons =====
            b.Entity<Person>(e =>
            {
                e.ToTable("persons");
                e.HasKey(x => x.PersonId);

                e.Property(x => x.PersonId)
                    .HasColumnName("person_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id")
                    .IsRequired();

                e.Property(x => x.GivenName)
                    .HasColumnName("given_name")
                    .HasMaxLength(128);

                e.Property(x => x.MiddleName)
                    .HasColumnName("middle_name")
                    .HasMaxLength(128);

                e.Property(x => x.Surname)
                    .HasColumnName("surname")
                    .HasMaxLength(128);

                e.Property(x => x.NameLocal)
                    .HasColumnName("name_local")
                    .HasMaxLength(256);

                e.Property(x => x.Sex)
                    .HasColumnName("sex")
                    .HasConversion(sexConv)
                    .HasMaxLength(16)
                    .HasColumnType("varchar(16)");

                e.Property(x => x.BirthDate)
                    .HasColumnName("birth_date")
                    .HasColumnType("date");

                e.Property(x => x.BirthDatePrecision)
                    .HasColumnName("birth_date_precision")
                    .HasConversion(precisionConv)
                    .HasMaxLength(16)
                    .HasColumnType("varchar(16)");

                e.Property(x => x.DeathDate)
                    .HasColumnName("death_date")
                    .HasColumnType("date");

                e.Property(x => x.DeathDatePrecision)
                    .HasColumnName("death_date_precision")
                    .HasConversion(precisionConv)
                    .HasMaxLength(16)
                    .HasColumnType("varchar(16)");

                e.Property(x => x.PrivacyLevel)
                    .HasColumnName("privacy_level")
                    .HasMaxLength(16)
                    .HasColumnType("varchar(16)")
                    .HasDefaultValue("family");

                e.Property(x => x.Notes)
                    .HasColumnName("notes")
                    .HasColumnType("text");

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.Property(x => x.UpdatedAt)
                    .HasColumnName("updated_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP");

                e.HasIndex(x => new { x.Surname, x.GivenName });
                e.HasIndex(x => x.TenantId);

                e.HasMany(x => x.Names)
                    .WithOne(n => n.Person!)
                    .HasForeignKey(n => n.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== person_names =====
            b.Entity<PersonName>(e =>
            {
                e.ToTable("person_names");
                e.HasKey(x => x.NameId);

                e.Property(x => x.NameId)
                    .HasColumnName("name_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.PersonId)
                    .HasColumnName("person_id")
                    .IsRequired();

                e.Property(x => x.NameType)
                    .HasColumnName("name_type")
                    .HasConversion(nameTypeConv)
                    .HasMaxLength(16)
                    .HasColumnType("varchar(16)");

                e.Property(x => x.FullName)
                    .HasColumnName("full_name")
                    .HasMaxLength(512)
                    .IsRequired();

                e.Property(x => x.Script)
                    .HasColumnName("script")
                    .HasMaxLength(50);

                e.Property(x => x.IsPrimary)
                    .HasColumnName("is_primary")
                    .HasDefaultValue(false);

                e.HasIndex(x => x.PersonId);
                e.HasIndex(x => new { x.PersonId, x.IsPrimary });
            });
            // ===== unions =====
            var unionTypeConv = new EnumToStringConverter<UnionType>();

            b.Entity<Union>(e =>
            {
                e.ToTable("unions");
                e.HasKey(x => x.UnionId);

                e.Property(x => x.UnionId)
                    .HasColumnName("union_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id")
                    .IsRequired();

                e.Property(x => x.Partner1Id)
                    .HasColumnName("partner1_id")
                    .IsRequired();

                e.Property(x => x.Partner2Id)
                    .HasColumnName("partner2_id")
                    .IsRequired();

                e.Property(x => x.StartDate)
                    .HasColumnName("start_date")
                    .HasColumnType("date");

                e.Property(x => x.EndDate)
                    .HasColumnName("end_date")
                    .HasColumnType("date");

                e.Property(x => x.UnionType)
                    .HasColumnName("union_type")
                    .HasConversion(unionTypeConv)
                    .HasColumnType("varchar(16)")
                    .HasMaxLength(16);

                e.Property(x => x.Notes)
                    .HasColumnName("notes")
                    .HasColumnType("text");

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Chỉ mục & unique cặp trong cùng tenant + ngày bắt đầu (gợi ý)
                e.HasIndex(x => new { x.TenantId, x.Partner1Id, x.Partner2Id, x.StartDate })
                 .IsUnique();

                // FK logic: tham chiếu persons (không cascade xóa hôn phối khi xóa người để an toàn)
                e.HasOne<GiaPha.Api.Models.Persons.Person>()
                    .WithMany()
                    .HasForeignKey(x => x.Partner1Id)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<GiaPha.Api.Models.Persons.Person>()
                    .WithMany()
                    .HasForeignKey(x => x.Partner2Id)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            var pcTypeConv = new EnumToStringConverter<ParentChildType>();

            b.Entity<ParentChild>(e =>
            {
                e.ToTable("parent_child");
                e.HasKey(x => x.LinkId);

                e.Property(x => x.LinkId)
                    .HasColumnName("link_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id")
                    .IsRequired();

                e.Property(x => x.ParentId)
                    .HasColumnName("parent_id")
                    .IsRequired();

                e.Property(x => x.ChildId)
                    .HasColumnName("child_id")
                    .IsRequired();

                e.Property(x => x.RelationshipType)
                    .HasColumnName("relationship_type")
                    .HasConversion(pcTypeConv)
                    .HasColumnType("varchar(16)")
                    .HasMaxLength(16);

                e.Property(x => x.UnionId)
                    .HasColumnName("union_id");

                e.Property(x => x.Notes)
                    .HasColumnName("notes")
                    .HasColumnType("text");

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Index gợi ý
                e.HasIndex(x => x.ParentId);
                e.HasIndex(x => x.ChildId);
                e.HasIndex(x => new { x.TenantId, x.ParentId, x.ChildId, x.RelationshipType }).IsUnique();

                // FK: persons
                e.HasOne<GiaPha.Api.Models.Persons.Person>()
                    .WithMany()
                    .HasForeignKey(x => x.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<GiaPha.Api.Models.Persons.Person>()
                    .WithMany()
                    .HasForeignKey(x => x.ChildId)
                    .OnDelete(DeleteBehavior.Restrict);

                // FK: unions (nullable)
                e.HasOne<GiaPha.Api.Models.Unions.Union>()
                    .WithMany()
                    .HasForeignKey(x => x.UnionId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
            var placeTypeConv = new EnumToStringConverter<PlaceType>();

            b.Entity<Place>(e =>
            {
                e.ToTable("places");
                e.HasKey(x => x.PlaceId);

                e.Property(x => x.PlaceId)
                    .HasColumnName("place_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id");

                e.Property(x => x.Name)
                    .HasColumnName("name")
                    .HasMaxLength(255)
                    .IsRequired();

                e.Property(x => x.Type)
                    .HasColumnName("type")
                    .HasConversion(placeTypeConv)
                    .HasColumnType("varchar(16)")
                    .HasMaxLength(16);

                e.Property(x => x.ParentId)
                    .HasColumnName("parent_id");

                e.Property(x => x.Lat)
                    .HasColumnName("lat")
                    .HasColumnType("decimal(9,6)");

                e.Property(x => x.Lng)
                    .HasColumnName("lng")
                    .HasColumnType("decimal(9,6)");

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasIndex(x => x.ParentId);
                e.HasIndex(x => new { x.TenantId, x.Name });
                e.HasOne<Place>()
                    .WithMany()
                    .HasForeignKey(x => x.ParentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            b.Entity<EventType>(e =>
            {
                e.ToTable("event_types");
                e.HasKey(x => x.EventTypeId);

                e.Property(x => x.EventTypeId)
                    .HasColumnName("event_type_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.Code)
                    .HasColumnName("code")
                    .HasMaxLength(50)
                    .IsRequired();

                e.Property(x => x.Label)
                    .HasColumnName("label")
                    .HasMaxLength(100)
                    .IsRequired();

                e.HasIndex(x => x.Code).IsUnique();

                // Seed tối thiểu
                e.HasData(
                    new EventType { EventTypeId = 1, Code = "BIRTH", Label = "Birth" },
                    new EventType { EventTypeId = 2, Code = "DEATH", Label = "Death" },
                    new EventType { EventTypeId = 3, Code = "MARRIAGE", Label = "Marriage" },
                    new EventType { EventTypeId = 4, Code = "DIVORCE", Label = "Divorce" },
                    new EventType { EventTypeId = 5, Code = "MIGRATION", Label = "Migration" },
                    new EventType { EventTypeId = 6, Code = "OTHER", Label = "Other" }
                );
            });

            // ===== events =====
            var precisionConvEv = new EnumToStringConverter<GiaPha.Api.Models.Events.DatePrecision>();

            b.Entity<Event>(e =>
            {
                e.ToTable("events");
                e.HasKey(x => x.EventId);

                e.Property(x => x.EventId)
                    .HasColumnName("event_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id")
                    .IsRequired();

                e.Property(x => x.EventTypeId)
                    .HasColumnName("event_type_id")
                    .IsRequired();

                e.Property(x => x.DateFrom)
                    .HasColumnName("date_from")
                    .HasColumnType("date");

                e.Property(x => x.DateTo)
                    .HasColumnName("date_to")
                    .HasColumnType("date");

                e.Property(x => x.DatePrecision)
                    .HasColumnName("date_precision")
                    .HasConversion(precisionConvEv)
                    .HasColumnType("varchar(16)")
                    .HasMaxLength(16);

                e.Property(x => x.PlaceId)
                    .HasColumnName("place_id");

                e.Property(x => x.Notes)
                    .HasColumnName("notes")
                    .HasColumnType("text");

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasIndex(x => new { x.EventTypeId, x.DateFrom });
                e.HasIndex(x => x.TenantId);

                // FK event_type
                e.HasOne<EventType>()
                    .WithMany()
                    .HasForeignKey(x => x.EventTypeId)
                    .OnDelete(DeleteBehavior.Restrict);

                // FK place (nullable)
                e.HasOne<GiaPha.Api.Models.Places.Place>()
                    .WithMany()
                    .HasForeignKey(x => x.PlaceId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ===== event_links =====
            b.Entity<EventLink>(e =>
            {
                e.ToTable("event_links");
                e.HasKey(x => x.EventLinkId);

                e.Property(x => x.EventLinkId)
                    .HasColumnName("event_link_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.EventId)
                    .HasColumnName("event_id")
                    .IsRequired();

                e.Property(x => x.PersonId)
                    .HasColumnName("person_id");

                e.Property(x => x.UnionId)
                    .HasColumnName("union_id");

                e.Property(x => x.Role)
                    .HasColumnName("role")
                    .HasMaxLength(50);

                // at least one of person_id/union_id (CHECK không portable -> validate ở service)
                e.HasIndex(x => x.EventId);

                e.HasOne<Event>()
                    .WithMany()
                    .HasForeignKey(x => x.EventId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<GiaPha.Api.Models.Persons.Person>()
                    .WithMany()
                    .HasForeignKey(x => x.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<GiaPha.Api.Models.Unions.Union>()
                    .WithMany()
                    .HasForeignKey(x => x.UnionId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            var sourceTypeConv = new EnumToStringConverter<SourceType>();

            b.Entity<Source>(e =>
            {
                e.ToTable("sources");
                e.HasKey(x => x.SourceId);

                e.Property(x => x.SourceId)
                    .HasColumnName("source_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id")
                    .IsRequired();

                e.Property(x => x.Title)
                    .HasColumnName("title")
                    .HasMaxLength(255)
                    .IsRequired();

                e.Property(x => x.SourceType)
                    .HasColumnName("source_type")
                    .HasConversion(sourceTypeConv)
                    .HasColumnType("varchar(16)")
                    .HasMaxLength(16);

                e.Property(x => x.Url)
                    .HasColumnName("url")
                    .HasMaxLength(500);

                e.Property(x => x.Notes)
                    .HasColumnName("notes")
                    .HasColumnType("text");

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasIndex(x => new { x.TenantId, x.Title });
            });

            // ===== citations =====
            var citedTableConv = new EnumToStringConverter<CitedTable>();

            b.Entity<Citation>(e =>
            {
                e.ToTable("citations");
                e.HasKey(x => x.CitationId);

                e.Property(x => x.CitationId)
                    .HasColumnName("citation_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.SourceId)
                    .HasColumnName("source_id")
                    .IsRequired();

                e.Property(x => x.CitedTable)
                    .HasColumnName("cited_table")
                    .HasConversion(citedTableConv)
                    .HasColumnType("varchar(16)")
                    .HasMaxLength(16);

                e.Property(x => x.CitedId)
                    .HasColumnName("cited_id")
                    .IsRequired();

                e.Property(x => x.PageOrRef)
                    .HasColumnName("page_or_ref")
                    .HasMaxLength(255);

                e.Property(x => x.QuoteExcerpt)
                    .HasColumnName("quote_excerpt")
                    .HasColumnType("text");

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasIndex(x => new { x.CitedTable, x.CitedId });
                e.HasIndex(x => x.SourceId);

                // FK tới sources (cascade delete citations khi xóa source)
                e.HasOne<Source>()
                 .WithMany()
                 .HasForeignKey(x => x.SourceId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== media =====
            b.Entity<Media>(e =>
            {
                e.ToTable("media");
                e.HasKey(x => x.MediaId);

                e.Property(x => x.MediaId)
                    .HasColumnName("media_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id")
                    .IsRequired();

                e.Property(x => x.Title)
                    .HasColumnName("title")
                    .HasMaxLength(255)
                    .IsRequired();

                e.Property(x => x.MimeType)
                    .HasColumnName("mime_type")
                    .HasMaxLength(100)
                    .IsRequired();

                e.Property(x => x.Url)
                    .HasColumnName("url")
                    .HasMaxLength(500)
                    .IsRequired();

                e.Property(x => x.TakenDate)
                    .HasColumnName("taken_date")
                    .HasColumnType("date");

                e.Property(x => x.PlaceId)
                    .HasColumnName("place_id");

                e.Property(x => x.Notes)
                    .HasColumnName("notes")
                    .HasColumnType("text");

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasIndex(x => x.TenantId);
                e.HasOne<GiaPha.Api.Models.Places.Place>()
                    .WithMany()
                    .HasForeignKey(x => x.PlaceId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ===== media_links =====
            b.Entity<MediaLink>(e =>
            {
                e.ToTable("media_links");
                e.HasKey(x => x.MediaLinkId);

                e.Property(x => x.MediaLinkId)
                    .HasColumnName("media_link_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.MediaId)
                    .HasColumnName("media_id")
                    .IsRequired();

                e.Property(x => x.PersonId).HasColumnName("person_id");
                e.Property(x => x.UnionId).HasColumnName("union_id");
                e.Property(x => x.EventId).HasColumnName("event_id");

                e.Property(x => x.Role)
                    .HasColumnName("role")
                    .HasMaxLength(50);

                e.HasIndex(x => x.MediaId);
                e.HasOne<Media>()
                    .WithMany()
                    .HasForeignKey(x => x.MediaId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<GiaPha.Api.Models.Persons.Person>()
                    .WithMany()
                    .HasForeignKey(x => x.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<GiaPha.Api.Models.Unions.Union>()
                    .WithMany()
                    .HasForeignKey(x => x.UnionId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<GiaPha.Api.Models.Events.Event>()
                    .WithMany()
                    .HasForeignKey(x => x.EventId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            // ===== users =====
            b.Entity<User>(e =>
            {
                e.ToTable("users");
                e.HasKey(x => x.UserId);
                e.Property(x => x.TenantId).HasColumnName("tenant_id");

                e.Property(x => x.UserId)
                    .HasColumnName("user_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.Email)
                    .HasColumnName("email")
                    .HasMaxLength(255)
                    .IsRequired();

                e.Property(x => x.FullName)
                    .HasColumnName("display_name")
                    .HasMaxLength(255)
                    .IsRequired();
                e.Property(x => x.Password).HasColumnName("password_hash");

                e.Property(x => x.IsActive)
                    .HasColumnName("is_active")
                    .HasDefaultValue(true);

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.HasOne<GiaPha.Api.Models.Tenants.Tenant>()
                    .WithMany()
                    .HasForeignKey(x => x.TenantId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("fk_user_tenant");

                e.HasIndex(x => x.Email).IsUnique();
            });

            // ===== user_memberships =====
            var roleConv = new EnumToStringConverter<TenantRole>();

            b.Entity<UserMembership>(e =>
            {
                e.ToTable("user_memberships");
                e.HasKey(x => x.MembershipId);

                e.Property(x => x.MembershipId)
                    .HasColumnName("membership_id")
                    .ValueGeneratedOnAdd();

                e.Property(x => x.UserId)
                    .HasColumnName("user_id")
                    .IsRequired();

                e.Property(x => x.TenantId)
                    .HasColumnName("tenant_id")
                    .IsRequired();

                e.Property(x => x.Role)
                    .HasColumnName("role")
                    .HasConversion(roleConv)
                    .HasColumnType("varchar(16)")
                    .HasMaxLength(16);

                e.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                e.HasIndex(x => new { x.UserId, x.TenantId }).IsUnique();

                e.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<GiaPha.Api.Models.Tenants.Tenant>()
                    .WithMany()
                    .HasForeignKey(x => x.TenantId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        }
    }
}

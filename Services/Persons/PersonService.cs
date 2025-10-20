using GiaPha.Api.Data;
using GiaPha.Api.Dtos.Persons;
using GiaPha.Api.Models.Persons;
using Microsoft.EntityFrameworkCore;

namespace GiaPha.Api.Services.Persons
{
    public class PersonService : IPersonService
    {
        private readonly AppDbContext _db;
        public PersonService(AppDbContext db) => _db = db;

        private static PersonDto Map(Person e) => new(
            e.PersonId, e.TenantId, e.GivenName, e.MiddleName, e.Surname, e.NameLocal,
            e.Sex.ToString(), e.BirthDate, e.BirthDatePrecision.ToString(),
            e.DeathDate, e.DeathDatePrecision.ToString(),
            e.PrivacyLevel, e.Notes, e.CreatedAt, e.UpdatedAt,
            e.Names
             .OrderByDescending(n => n.IsPrimary)
             .ThenBy(n => n.NameId)
             .Select(n => new PersonNameDto(n.NameId, n.FullName, n.Script, n.NameType.ToString(), n.IsPrimary))
             .ToList()
        );

        public async Task<PersonDto> CreateAsync(PersonCreateDto dto)
        {
            var entity = new Person
            {
                TenantId = dto.tenantId,
                GivenName = dto.givenName?.Trim(),
                MiddleName = dto.middleName?.Trim(),
                Surname = dto.surname?.Trim(),
                NameLocal = dto.nameLocal?.Trim(),
                Sex = Enum.TryParse<PersonSex>(dto.sex, true, out var sx) ? sx : PersonSex.unknown,
                BirthDate = dto.birthDate,
                BirthDatePrecision = Enum.TryParse<DatePrecision>(dto.birthDatePrecision, true, out var bp) ? bp : DatePrecision.exact,
                DeathDate = dto.deathDate,
                DeathDatePrecision = Enum.TryParse<DatePrecision>(dto.deathDatePrecision, true, out var dp) ? dp : DatePrecision.exact,
                PrivacyLevel = string.IsNullOrWhiteSpace(dto.privacyLevel) ? "family" : dto.privacyLevel.Trim(),
                Notes = dto.notes
            };

            if (dto.names != null && dto.names.Count > 0)
            {
                foreach (var n in dto.names)
                {
                    var t = Enum.TryParse<PersonNameType>(n.nameType, true, out var nt) ? nt : PersonNameType.other;
                    entity.Names.Add(new PersonName
                    {
                        FullName = n.fullName.Trim(),
                        Script = string.IsNullOrWhiteSpace(n.script) ? null : n.script!.Trim(),
                        NameType = t,
                        IsPrimary = n.isPrimary
                    });
                }
                // nếu chưa có primary, tự chọn cái đầu làm primary
                if (!entity.Names.Any(x => x.IsPrimary)) entity.Names.First().IsPrimary = true;
            }

            _db.Persons.Add(entity);
            await _db.SaveChangesAsync();
            // nạp lại cùng names
            var loaded = await _db.Persons.Include(x => x.Names).FirstAsync(x => x.PersonId == entity.PersonId);
            return Map(loaded);
        }

        public async Task<PersonDto?> GetByIdAsync(long id)
        {
            var e = await _db.Persons.Include(x => x.Names)
                                     .AsNoTracking()
                                     .FirstOrDefaultAsync(x => x.PersonId == id);
            return e is null ? null : Map(e);
        }

        public async Task<IReadOnlyList<PersonDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 50, string? q = null)
        {
            var query = _db.Persons.Include(x => x.Names)
                                   .AsNoTracking()
                                   .Where(x => x.TenantId == tenantId);

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                query = query.Where(x =>
                    (x.GivenName != null && x.GivenName.Contains(q)) ||
                    (x.MiddleName != null && x.MiddleName.Contains(q)) ||
                    (x.Surname != null && x.Surname.Contains(q)) ||
                    (x.NameLocal != null && x.NameLocal.Contains(q)) ||
                    x.Names.Any(n => n.FullName.Contains(q)));
            }

            var items = await query
                .OrderByDescending(x => x.PersonId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return items.Select(Map).ToList();
        }

        public async Task<PersonDto?> UpdateAsync(long id, PersonUpdateDto dto)
        {
            var e = await _db.Persons.Include(x => x.Names).FirstOrDefaultAsync(x => x.PersonId == id);
            if (e is null) return null;

            e.GivenName = dto.givenName?.Trim();
            e.MiddleName = dto.middleName?.Trim();
            e.Surname = dto.surname?.Trim();
            e.NameLocal = dto.nameLocal?.Trim();
            e.Sex = Enum.TryParse<PersonSex>(dto.sex, true, out var sx) ? sx : e.Sex;
            e.BirthDate = dto.birthDate;
            e.BirthDatePrecision = Enum.TryParse<DatePrecision>(dto.birthDatePrecision, true, out var bp) ? bp : e.BirthDatePrecision;
            e.DeathDate = dto.deathDate;
            e.DeathDatePrecision = Enum.TryParse<DatePrecision>(dto.deathDatePrecision, true, out var dp) ? dp : e.DeathDatePrecision;
            e.PrivacyLevel = string.IsNullOrWhiteSpace(dto.privacyLevel) ? e.PrivacyLevel : dto.privacyLevel.Trim();
            e.Notes = dto.notes;

            // cập nhật names (chiến lược đơn giản: xóa cũ, thêm mới)
            if (dto.names != null)
            {
                _db.PersonNames.RemoveRange(e.Names);
                e.Names.Clear();
                foreach (var n in dto.names)
                {
                    var t = Enum.TryParse<PersonNameType>(n.nameType, true, out var nt) ? nt : PersonNameType.other;
                    e.Names.Add(new PersonName
                    {
                        FullName = n.fullName.Trim(),
                        Script = string.IsNullOrWhiteSpace(n.script) ? null : n.script!.Trim(),
                        NameType = t,
                        IsPrimary = n.isPrimary
                    });
                }
                if (e.Names.Count > 0 && !e.Names.Any(x => x.IsPrimary)) e.Names.First().IsPrimary = true;
            }

            await _db.SaveChangesAsync();
            return Map(e);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var e = await _db.Persons.FirstOrDefaultAsync(x => x.PersonId == id);
            if (e is null) return false;
            _db.Persons.Remove(e); // cascade xóa person_names
            await _db.SaveChangesAsync();
            return true;
        }
    }
}

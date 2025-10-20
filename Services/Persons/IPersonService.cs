using GiaPha.Api.Dtos.Persons;

namespace GiaPha.Api.Services.Persons
{
    public interface IPersonService
    {
        Task<PersonDto> CreateAsync(PersonCreateDto dto);
        Task<PersonDto?> GetByIdAsync(long id);
        Task<IReadOnlyList<PersonDto>> GetAllAsync(long tenantId, int page = 1, int pageSize = 50, string? q = null);
        Task<PersonDto?> UpdateAsync(long id, PersonUpdateDto dto);
        Task<bool> DeleteAsync(long id);
    }
}

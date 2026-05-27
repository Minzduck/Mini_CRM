using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using backend.DTOs;

namespace backend.Services;

public interface ILeadService
{
    Task<IEnumerable<LeadDto>> GetAllAsync();
    Task<LeadDto?> GetByIdAsync(Guid id);
    Task<LeadDto> CreateAsync(LeadDto leadDto);
    Task UpdateAsync(LeadDto leadDto);
    Task DeleteAsync(Guid id);
}

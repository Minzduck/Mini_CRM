using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.Data;
using backend.DTOs;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class LeadService : ILeadService
{
    private readonly AppDbContext _context;

    public LeadService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LeadDto>> GetAllAsync()
    {
        var leads = await _context.Leads.ToListAsync();
        return leads.Select(ConvertToDto);
    }

    public async Task<LeadDto?> GetByIdAsync(Guid id)
    {
        var lead = await _context.Leads.FindAsync(id);
        return lead is null ? null : ConvertToDto(lead);
    }

    public async Task<LeadDto> CreateAsync(LeadDto leadDto)
    {
        var lead = new Lead
        {
            Id = leadDto.Id == Guid.Empty ? Guid.NewGuid() : leadDto.Id,
            CompanyName = leadDto.Name,
            ContactEmail = leadDto.Email,
            ContactPhone = leadDto.Phone,
            CreatedAt = leadDto.CreatedAt == default ? DateTime.UtcNow : leadDto.CreatedAt
        };

        _context.Leads.Add(lead);
        await _context.SaveChangesAsync();
        return ConvertToDto(lead);
    }

    public async Task UpdateAsync(LeadDto leadDto)
    {
        var lead = await _context.Leads.FindAsync(leadDto.Id);
        if (lead is null)
        {
            return;
        }

        lead.CompanyName = leadDto.Name;
        lead.ContactEmail = leadDto.Email;
        lead.ContactPhone = leadDto.Phone;
        lead.CreatedAt = leadDto.CreatedAt;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var lead = await _context.Leads.FindAsync(id);
        if (lead is null)
        {
            return;
        }

        _context.Leads.Remove(lead);
        await _context.SaveChangesAsync();
    }

    private static LeadDto ConvertToDto(Lead lead)
    {
        return new LeadDto
        {
            Id = lead.Id,
            Name = lead.CompanyName,
            Email = lead.ContactEmail,
            Phone = lead.ContactPhone,
            CreatedAt = lead.CreatedAt
        };
    }
}

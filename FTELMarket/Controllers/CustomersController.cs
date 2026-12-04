using FTELMarket.Data;
using FTELMarket.Models;
using FTELMarket.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FTELMarket.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(AppDbContext context, FlakyService flakyService, ILogger<CustomersController> logger) : ControllerBase
{
    private readonly AppDbContext _context = context;
    private readonly FlakyService _flakyService = flakyService;
    private readonly ILogger<CustomersController> _logger = logger;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers()
    {
        return await _context.Customers.ToListAsync();
    }

    [HttpPost("sync")]
    public async Task<IActionResult> SyncCustomers()
    {
        _logger.LogInformation("Début de la synchronisation des clients...");

        var externalCustomers = await _flakyService.GetCustomersAsync();
        var existingCustomers = await _context.Customers.ToDictionaryAsync(c => c.ExternalId);
        var externalIds = externalCustomers.Select(c => c.Id).ToHashSet();

        int added = 0;
        int updated = 0;
        int deleted = 0;

        // 1. Création ou Mise à jour
        foreach (var ext in externalCustomers)
        {
            var fullName = $"{ext.FirstName} {ext.LastName}";

            if (existingCustomers.TryGetValue(ext.Id, out var existing))
            {
                if (existing.Name != fullName || existing.Email != ext.Email)
                {
                    existing.Name = fullName;
                    existing.Email = ext.Email;
                    updated++;
                }
            }
            else
            {
                _context.Customers.Add(new Customer
                {
                    ExternalId = ext.Id,
                    Name = fullName,
                    Email = ext.Email
                });
                added++;
            }
        }

        // 2. Suppression des clients absents de l'API externe
        foreach (var existing in existingCustomers.Values)
        {
            if (!externalIds.Contains(existing.ExternalId))
            {
                _context.Customers.Remove(existing);
                deleted++;
            }
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Synchronisation clients terminée : {Added} ajoutés, {Updated} mis à jour, {Deleted} supprimés.",
            added, updated, deleted);

        return Ok(new
        {
            message = "Synchronisation réussie",
            added,
            updated,
            deleted,
            total = await _context.Customers.CountAsync()
        });
    }
}
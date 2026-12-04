using System.Diagnostics;
using FTELMarket.Data;
using FTELMarket.Models;
using FTELMarket.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FTELMarket.Controllers;

[ApiController]
[Route("api/orders-sync")]
public class OrdersSyncController(AppDbContext context, FlakyService flakyService, ILogger<OrdersSyncController> logger) : ControllerBase
{
    private readonly AppDbContext _context = context;
    private readonly FlakyService _flakyService = flakyService;
    private readonly ILogger<OrdersSyncController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> SyncOrders()
    {
        _logger.LogInformation("Début de la synchronisation des commandes...");

        // 1. Appel réseau (hors mesure de traitement base de données)
        var externalOrders = await _flakyService.GetOrdersAsync();

        // 2. Mesure du temps de synchronisation en base (hors appel API)
        var sw = Stopwatch.StartNew();

        // Chargement optimisé en dictionnaires (AsNoTracking + uniquement les clés Id / ExternalId)
        var customerIdMap = await _context.Customers
            .AsNoTracking()
            .ToDictionaryAsync(c => c.ExternalId, c => c.Id);

        var productIdMap = await _context.Products
            .AsNoTracking()
            .Where(p => p.ExternalId != null)
            .ToDictionaryAsync(p => p.ExternalId!, p => p.Id);

        var existingOrderIds = (await _context.Orders
            .AsNoTracking()
            .Select(o => o.ExternalId)
            .ToListAsync())
            .ToHashSet();

        var newOrders = new List<Order>();

        foreach (var ext in externalOrders)
        {
            if (existingOrderIds.Contains(ext.Id))
                continue;

            if (!customerIdMap.TryGetValue(ext.CustomerId, out var customerId))
                continue;

            var order = new Order
            {
                ExternalId = ext.Id,
                OrderNumber = ext.OrderNumber,
                CreatedAt = ext.CreatedAt.ToUniversalTime(),
                Status = ext.Status,
                Total = ext.Total,
                CustomerId = customerId,
                Lines = ext.Lines
                    .Where(l => productIdMap.ContainsKey(l.ProductId))
                    .Select(l => new OrderLine
                    {
                        ProductId = productIdMap[l.ProductId],
                        Quantity = l.Quantity,
                        UnitPrice = l.UnitPrice
                    })
                    .ToList()
            };

            newOrders.Add(order);
        }

        // Insertion groupée en lot (évite les appels répétés au ChangeTracker)
        _context.ChangeTracker.AutoDetectChangesEnabled = false;
        await _context.Orders.AddRangeAsync(newOrders);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.AutoDetectChangesEnabled = true;

        sw.Stop();

        _logger.LogInformation(
            "Synchronisation commandes terminée : {Added} ajoutées en {ElapsedMs} ms (hors appel API).",
            newOrders.Count, sw.ElapsedMilliseconds);

        return Ok(new
        {
            message = "Synchronisation des commandes réussie",
            added = newOrders.Count,
            total = await _context.Orders.CountAsync(),
            dbSyncDurationMs = sw.ElapsedMilliseconds
        });
    }
}
using FTELMarket.Data;
using FTELMarket.Models;
using FTELMarket.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FTELMarket.Controllers;

[ApiController]
[Route("api/products-sync")]
public class ProductsSyncController(AppDbContext context, FlakyService flakyService, ILogger<ProductsSyncController> logger) : ControllerBase
{
    private readonly AppDbContext _context = context;
    private readonly FlakyService _flakyService = flakyService;
    private readonly ILogger<ProductsSyncController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> SyncProducts()
    {
        _logger.LogInformation("Début de la synchronisation des produits...");

        var externalProducts = await _flakyService.GetProductsAsync();

        // 1. Synchroniser d'abord les catégories manquantes
        var categoriesByName = await _context.Categories
            .ToDictionaryAsync(c => c.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var catName in externalProducts.Select(p => p.Category).Distinct())
        {
            if (!string.IsNullOrWhiteSpace(catName) && !categoriesByName.ContainsKey(catName))
            {
                var newCat = new Category { Name = catName };
                _context.Categories.Add(newCat);
                categoriesByName[catName] = newCat;
            }
        }
        await _context.SaveChangesAsync();

        // 2. Synchroniser les produits (Création / Mise à jour / Suppression)
        var existingProducts = await _context.Products
            .Where(p => p.ExternalId != null)
            .ToDictionaryAsync(p => p.ExternalId!);

        var externalIds = externalProducts.Select(p => p.Id).ToHashSet();

        int added = 0;
        int updated = 0;
        int deleted = 0;

        foreach (var ext in externalProducts)
        {
            var categoryId = categoriesByName[ext.Category].Id;

            if (existingProducts.TryGetValue(ext.Id, out var existing))
            {
                if (existing.Name != ext.Name ||
                    existing.Reference != ext.Reference ||
                    existing.Price != ext.Price ||
                    existing.Stock != ext.Stock ||
                    existing.CategoryId != categoryId)
                {
                    existing.Name = ext.Name;
                    existing.Reference = ext.Reference;
                    existing.Price = ext.Price;
                    existing.Stock = ext.Stock;
                    existing.CategoryId = categoryId;
                    updated++;
                }
            }
            else
            {
                _context.Products.Add(new Product
                {
                    ExternalId = ext.Id,
                    Reference = ext.Reference,
                    Name = ext.Name,
                    Price = ext.Price,
                    Stock = ext.Stock,
                    CategoryId = categoryId
                });
                added++;
            }
        }

        foreach (var existing in existingProducts.Values)
        {
            if (!externalIds.Contains(existing.ExternalId!))
            {
                _context.Products.Remove(existing);
                deleted++;
            }
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Synchronisation produits terminée : {Added} ajoutés, {Updated} mis à jour, {Deleted} supprimés.",
            added, updated, deleted);

        return Ok(new
        {
            message = "Synchronisation des produits réussie",
            added,
            updated,
            deleted,
            total = await _context.Products.CountAsync()
        });
    }
}
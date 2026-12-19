using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ProjectGasStation.Data;
using ProjectGasStation.Entities;
using ProjectGasStation.Repositories.Interfaces;

namespace ProjectGasStation.Repositories.Implementations;

internal class FuelPurchaseRepository : IFuelPurchaseRepository
{
    private readonly DataContext _context;

    private readonly ILogger<FuelPurchaseRepository> _logger;

    public FuelPurchaseRepository(DataContext context, ILogger<FuelPurchaseRepository> logger)
    {
        _context = context ??
            throw new ArgumentNullException(nameof(context));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public void CreateFuelPurchase(int purchaseId, FuelPurchase fuelPurchase)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}, закупка: {purchaseId}", JsonConvert.SerializeObject(fuelPurchase), purchaseId);
        try
        {
            _context.FuelPurchases.Add(fuelPurchase);
            _context.Entry(fuelPurchase).Property("PurchaseId").CurrentValue = purchaseId;
            _context.SaveChanges();
            _logger.LogDebug("Объект добавлен, Id: {id}", fuelPurchase.Id);
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void DeleteFuelPurchase(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            var fuelPurchase = _context.FuelPurchases.FirstOrDefault(x => x.Id == id) ??
                throw new InvalidDataException($"Не найден объект с Id={id}");
            _context.FuelPurchases.Remove(fuelPurchase);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _context.ChangeTracker.Clear();
            _logger.LogError(ex, "Ошибка при удалении объекта");
            throw;
        }
    }

    public IEnumerable<FuelPurchase> ReadFuelPurchases(int? purchaseId = null, int? fuelId = null)
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            var query = _context.FuelPurchases.AsNoTracking();
            if (purchaseId.HasValue)
            {
                query = query.Where(x => EF.Property<int>(x, "PurchaseId") == purchaseId.Value);
            }

            if (fuelId.HasValue)
            {
                query = query.Where(x => x.FuelId == fuelId.Value);
            }

            var fuelPurchases = query.OrderBy(x => x.Id).ToList();
            _logger.LogDebug("Полученные объекты: {json}", JsonConvert.SerializeObject(fuelPurchases));
            return fuelPurchases;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении объектов");
            throw;
        }
    }
}

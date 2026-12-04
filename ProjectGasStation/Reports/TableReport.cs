using Microsoft.Extensions.Logging;
using ProjectGasStation.Repositories.Interfaces;

namespace ProjectGasStation.Reports;

internal class TableReport
{
    private readonly IPurchaseRepository _purchaseRepository;

    private readonly ISaleRepository _saleRepository;

    private readonly ISupplierRepository _supplierRepository;

    private readonly ISellerRepository _sellerRepository;

    private readonly ILogger<TableReport> _logger;

    internal static readonly string[] item = ["Дата", "Поставщик / продавец", "Пришло, л", "Ушло, л"];

    public TableReport(IPurchaseRepository purchaseRepository, ISaleRepository saleRepository,
        ISupplierRepository supplierRepository, ISellerRepository sellerRepository, ILogger<TableReport> logger)
    {
        _purchaseRepository = purchaseRepository ??
            throw new ArgumentNullException(nameof(purchaseRepository));
        _saleRepository = saleRepository ??
            throw new ArgumentNullException(nameof(saleRepository));
        _supplierRepository = supplierRepository ??
            throw new ArgumentNullException(nameof(supplierRepository));
        _sellerRepository = sellerRepository ??
            throw new ArgumentNullException(nameof(sellerRepository));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateTable(string filePath, int fuelId, string fuelName, DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation("Формирование отчета по движению топлива. Файл: {file}, топливо: {fuelId} ({fuelName}), период: {start} - {end}",
            filePath, fuelId, fuelName, startDate.ToShortDateString(), endDate.ToShortDateString());
        try
        {
            new ExcelBuilder(filePath)
                .AddHeader($"Сводка по движению топлива «{fuelName}»", 0, 4)
                .AddParagraph($"за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                .AddTable([12, 20, 10, 10], GetData(fuelId, startDate, endDate))
                .Build();
            _logger.LogInformation("Отчет по движению топлива сформирован: {file}", filePath);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании документа");
            return false;
        }
    }

    private List<string[]> GetData(int fuelId, DateTime startDate, DateTime endDate)
    {
        // Берем период целыми днями: с 00:00 первого дня до конца последнего дня
        var dateFrom = startDate.Date;
        var dateTo = endDate.Date.AddDays(1).AddMilliseconds(-1);

        var suppliers = _supplierRepository.ReadSuppliers();
        var sellers = _sellerRepository.ReadSellers();

        var data = _purchaseRepository
            .ReadPurchases(dateFrom, dateTo, fuelId: fuelId)
            .Where(x => x.FuelPurchases.Any(y => y.FuelId == fuelId))
            .Select(x => new
            {
                Date = x.PurchaseDate,
                Name = suppliers.FirstOrDefault(y => y.Id == x.SupplierId)?.Name ?? string.Empty,
                CountIn = (double?)x.FuelPurchases.Where(y => y.FuelId == fuelId).Sum(y => y.Quantity),
                CountOut = (double?)null
            })
            .Union(
                _saleRepository
                    .ReadSales(dateFrom, dateTo, fuelId: fuelId)
                    .Select(x => new
                    {
                        Date = x.SaleDate,
                        Name = sellers.Where(y => y.Id == x.SellerId).Select(y => $"{y.LastName} {y.FirstName}").FirstOrDefault() ?? string.Empty,
                        CountIn = (double?)null,
                        CountOut = (double?)x.Quantity
                    }))
            .OrderBy(x => x.Date)
            .ToList();

        return
            new List<string[]>() { item }
            .Union(
                data
                    .Select(x => new string[] { x.Date.ToString("dd.MM.yyyy HH:mm"), x.Name,
                        x.CountIn?.ToString("0.##") ?? string.Empty, x.CountOut?.ToString("0.##") ?? string.Empty }))
            .Union(
                [["Всего", "", data.Sum(x => x.CountIn ?? 0).ToString("0.##"), data.Sum(x => x.CountOut ?? 0).ToString("0.##")]])
            .ToList();
    }
}

using Microsoft.Extensions.Logging;
using ProjectGasStation.Repositories.Interfaces;

namespace ProjectGasStation.Reports;

internal class DocReport
{
    private readonly IFuelRepository _fuelRepository;

    private readonly ISellerRepository _sellerRepository;

    private readonly ISupplierRepository _supplierRepository;

    private readonly ILogger<DocReport> _logger;

    public DocReport(IFuelRepository fuelRepository, ISellerRepository sellerRepository,
        ISupplierRepository supplierRepository, ILogger<DocReport> logger)
    {
        _fuelRepository = fuelRepository ??
            throw new ArgumentNullException(nameof(fuelRepository));
        _sellerRepository = sellerRepository ??
            throw new ArgumentNullException(nameof(sellerRepository));
        _supplierRepository = supplierRepository ??
            throw new ArgumentNullException(nameof(supplierRepository));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateDoc(string filePath, bool includeFuels, bool includeSellers, bool includeSuppliers)
    {
        _logger.LogInformation("Формирование документа со справочниками. Файл: {file}, ГСМ: {fuels}, продавцы: {sellers}, поставщики: {suppliers}",
            filePath, includeFuels, includeSellers, includeSuppliers);
        try
        {
            var builder = new WordBuilder(filePath)
                .AddHeader("Документ со справочниками")
                .AddParagraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");

            if (includeFuels)
            {
                builder.AddHeader("ГСМ")
                    .AddTable([3600, 3200, 1800], GetFuels());
            }

            if (includeSellers)
            {
                builder.AddHeader("Продавцы")
                    .AddTable([2200, 2200, 2000, 2800], GetSellers());
            }

            if (includeSuppliers)
            {
                builder.AddHeader("Поставщики")
                    .AddTable([3000, 2200, 3800], GetSuppliers());
            }

            builder.Build();
            _logger.LogInformation("Документ со справочниками сформирован: {file}", filePath);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании документа");
            return false;
        }
    }

    private List<string[]> GetFuels()
    {
        return [
            ["Название", "Вид ГСМ", "Цена за литр"],
            .. _fuelRepository
                .ReadFuels()
                .OrderBy(x => x.Name)
                .Select(x => new string[] { x.Name, x.FuelType.ToString(), x.Price.ToString("F2") }),
        ];
    }

    private List<string[]> GetSellers()
    {
        return [
            ["Фамилия", "Имя", "Должность", "Допущен к видам ГСМ"],
            .. _sellerRepository
                .ReadSellers()
                .OrderBy(x => x.LastName)
                .Select(x => new string[] { x.LastName, x.FirstName, x.SellerPost.ToString(), x.AllowedFuelTypes.ToString() }),
        ];
    }

    private List<string[]> GetSuppliers()
    {
        return [
            ["Название", "Телефон", "Адрес"],
            .. _supplierRepository
                .ReadSuppliers()
                .OrderBy(x => x.Name)
                .Select(x => new string[] { x.Name, x.Phone, x.Address }),
        ];
    }
}

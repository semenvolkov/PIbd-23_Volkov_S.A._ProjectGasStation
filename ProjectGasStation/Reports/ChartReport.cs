using Microsoft.Extensions.Logging;
using ProjectGasStation.Repositories.Interfaces;

namespace ProjectGasStation.Reports;

internal class ChartReport
{
    private readonly ISaleRepository _saleRepository;

    private readonly IFuelRepository _fuelRepository;

    private readonly ILogger<ChartReport> _logger;

    public ChartReport(ISaleRepository saleRepository, IFuelRepository fuelRepository, ILogger<ChartReport> logger)
    {
        _saleRepository = saleRepository ??
            throw new ArgumentNullException(nameof(saleRepository));
        _fuelRepository = fuelRepository ??
            throw new ArgumentNullException(nameof(fuelRepository));
        _logger = logger ??
            throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateChart(string filePath, DateTime dateTime)
    {
        _logger.LogInformation("Формирование отчета с диаграммой продаж. Файл: {file}, дата: {date}",
            filePath, dateTime.ToShortDateString());
        try
        {
            var data = GetData(dateTime);
            var builder = new PdfBuilder(filePath)
                .AddHeader("Продажи топлива на АЗС")
                .AddParagraph($"Дата: {dateTime:dd.MM.yyyy}");

            if (data.Count == 0)
            {
                builder.AddParagraph("За выбранную дату продаж не было");
            }

            builder
                .AddPieChart($"Распределение проданного топлива (л) на {dateTime:dd.MM.yyyy}", data)
                .Build();
            _logger.LogInformation("Отчет с диаграммой продаж сформирован: {file}", filePath);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании документа");
            return false;
        }
    }

    private List<(string Caption, double Value)> GetData(DateTime dateTime)
    {
        var fuels = _fuelRepository.ReadFuels();

        return _saleRepository
            .ReadSales(dateTime.Date, dateTime.Date.AddDays(1).AddMilliseconds(-1))
            .Where(x => x.SaleDate.Date == dateTime.Date)
            .GroupBy(x => x.FuelId, (key, group) => new { Id = key, Count = group.Sum(x => x.Quantity) })
            .Select(x => (fuels.FirstOrDefault(y => y.Id == x.Id)?.Name ?? x.Id.ToString(), x.Count))
            .ToList();
    }
}

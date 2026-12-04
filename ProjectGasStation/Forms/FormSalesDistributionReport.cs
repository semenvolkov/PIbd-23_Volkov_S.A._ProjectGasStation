using ProjectGasStation.Reports;
using Unity;

namespace ProjectGasStation.Forms;

public partial class FormSalesDistributionReport : Form
{
    private string _fileName = string.Empty;

    private readonly IUnityContainer _container;

    public FormSalesDistributionReport(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ??
            throw new ArgumentNullException(nameof(container));
    }

    private void ButtonSelectFileName_Click(object sender, EventArgs e)
    {
        var sfd = new SaveFileDialog()
        {
            Filter = "Pdf Files | *.pdf"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            _fileName = sfd.FileName;
            labelFileName.Text = Path.GetFileName(_fileName);
        }
    }

    private void ButtonCreate_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_fileName))
            {
                throw new Exception("Отсутствует имя файла для отчета");
            }

            if (_container.Resolve<ChartReport>().CreateChart(_fileName, dateTimePicker.Value))
            {
                MessageBox.Show("Документ сформирован", "Формирование документа",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Возникли ошибки при формировании документа. Подробности в логах",
                    "Формирование документа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при создании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

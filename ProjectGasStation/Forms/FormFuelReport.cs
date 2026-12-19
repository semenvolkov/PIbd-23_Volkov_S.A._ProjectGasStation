using ProjectGasStation.Reports;
using ProjectGasStation.Repositories.Interfaces;
using Unity;

namespace ProjectGasStation.Forms;

public partial class FormFuelReport : Form
{
    private readonly IUnityContainer _container;

    public FormFuelReport(IUnityContainer container, IFuelRepository fuelRepository)
    {
        InitializeComponent();
        _container = container ??
            throw new ArgumentNullException(nameof(container));

        comboBoxFuel.DataSource = fuelRepository.ReadFuels();
        comboBoxFuel.DisplayMember = "Name";
        comboBoxFuel.ValueMember = "Id";
    }

    private void ButtonSelectFilePath_Click(object sender, EventArgs e)
    {
        var sfd = new SaveFileDialog()
        {
            Filter = "Excel Files | *.xlsx"
        };

        if (sfd.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        textBoxFilePath.Text = sfd.FileName;
    }

    private void ButtonMakeReport_Click(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(textBoxFilePath.Text))
            {
                throw new Exception("Отсутствует имя файла для отчета");
            }

            if (comboBoxFuel.SelectedIndex < 0)
            {
                throw new Exception("Не выбрано топливо");
            }

            if (dateTimePickerDateEnd.Value.Date < dateTimePickerDateBegin.Value.Date)
            {
                throw new Exception("Дата начала должна быть не позже даты окончания");
            }

            if (_container.Resolve<TableReport>().CreateTable(textBoxFilePath.Text,
                (int)comboBoxFuel.SelectedValue!, comboBoxFuel.Text,
                dateTimePickerDateBegin.Value, dateTimePickerDateEnd.Value))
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

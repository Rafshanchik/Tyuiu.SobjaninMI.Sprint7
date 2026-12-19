using Microsoft.VisualBasic.FileIO;
using Tyuiu.SobjaninMI.Sprint7.Project.V8.Lib;

namespace Tyuiu.SobjaninMI.Sprint7.Project.V8;

public partial class FormMain_SMI : Form
{
    private readonly DataService service = new DataService();
    private List<Vehicle> vehicles = new List<Vehicle>();
    private Vehicle? editingCar;
    private bool hasChanges;
    private FleetStatistics stats = new FleetStatistics();

    public FormMain_SMI()
    {
        InitializeComponent();
        RefreshTable();
    }

    private void buttonSaveVehicle_SMI_Click(object? sender, EventArgs e)
    {
        Vehicle car = new Vehicle();
        car.Plate = textBoxPlate_SMI.Text.Trim();
        car.Brand = textBoxBrand_SMI.Text.Trim();
        car.IsReady = checkBoxReady_SMI.Checked;
        car.Capacity = numericUpDownCapacity_SMI.Value;

        string? error = service.GetError(vehicles, car, editingCar);
        if (error != null)
        {
            MessageBox.Show(this, error, "Проверь данные");
            return;
        }

        if (editingCar == null)
        {
            vehicles.Add(car);
        }
        else
        {
            int index = vehicles.IndexOf(editingCar);
            vehicles[index] = car;
        }

        hasChanges = true;
        ClearEditor();
        RefreshTable();
    }

    private void buttonEditVehicle_SMI_Click(object? sender, EventArgs e)
    {
        if (dataGridViewFleet_SMI.CurrentRow?.Tag is Vehicle car)
        {
            editingCar = car;
            textBoxPlate_SMI.Text = car.Plate;
            textBoxBrand_SMI.Text = car.Brand;
            checkBoxReady_SMI.Checked = car.IsReady;
            numericUpDownCapacity_SMI.Value = car.Capacity;
            buttonSaveVehicle_SMI.Text = "Сохранить правку";
            textBoxPlate_SMI.Focus();
        }
    }

    private void buttonClearEditor_SMI_Click(object? sender, EventArgs e)
    {
        ClearEditor();
    }

    private void ClearEditor()
    {
        editingCar = null;
        textBoxPlate_SMI.Clear();
        textBoxBrand_SMI.Clear();
        checkBoxReady_SMI.Checked = true;
        numericUpDownCapacity_SMI.Value = 1;
        buttonSaveVehicle_SMI.Text = "Добавить";
    }

    private void filter_SMI_Changed(object? sender, EventArgs e)
    {
        RefreshTable();
    }

    private void RefreshTable()
    {
        List<Vehicle> found = service.FindVehicles(vehicles, textBoxSearch_SMI.Text.Trim(),
            checkBoxOnlyReady_SMI.Checked, checkBoxSortCapacity_SMI.Checked);

        dataGridViewFleet_SMI.Rows.Clear();
        foreach (Vehicle car in found)
        {
            string condition = "На ремонте";
            if (car.IsReady)
            {
                condition = "Исправен";
            }

            int row = dataGridViewFleet_SMI.Rows.Add(car.Plate, car.Brand, condition, car.Capacity);
            dataGridViewFleet_SMI.Rows[row].Tag = car;
        }

        stats = service.GetStatistics(found);
        labelStatistics_SMI.Text = $"Машин: {stats.Count}/{vehicles.Count}     Сумма: {stats.Sum:F2} т     " +
            $"Средняя: {stats.Average:F2} т     Мин.: {stats.Min:F2} т     Макс.: {stats.Max:F2} т";
        panelChart_SMI.Invalidate();
    }

    private void openCsv_SMI_Click(object? sender, EventArgs e)
    {
        if (ConfirmDiscard() == false || openFileDialogFleet_SMI.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            vehicles = service.OpenCsv(openFileDialogFleet_SMI.FileName);
            hasChanges = false;
            ClearEditor();
            RefreshTable();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
            or FormatException or MalformedLineException)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения CSV");
        }
    }

    private void saveCsv_SMI_Click(object? sender, EventArgs e)
    {
        if (saveFileDialogFleet_SMI.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            service.SaveCsv(saveFileDialogFleet_SMI.FileName, vehicles);
            hasChanges = false;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, error.Message, "Ошибка сохранения CSV");
        }
    }

    private bool ConfirmDiscard()
    {
        if (hasChanges == false)
        {
            return true;
        }

        DialogResult answer = MessageBox.Show(this, "Есть несохранённые изменения. Продолжить?",
            "Автопарк", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        return answer == DialogResult.Yes;
    }

    private void menuItemExit_SMI_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void formMain_SMI_FormClosing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = ConfirmDiscard() == false;
    }

    private void guide_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Заполни поля и нажми «Добавить».\n" +
            "Для правки выбери строку и нажми «Редактировать».\n" +
            "Чтобы сохранить весь список, выбери «Сохранить CSV».",
            "Руководство", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void about_SMI_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Автотранспортное предприятие\nСпринт 7, вариант 8\n" +
            "Собянин Михаил Игоревич, СМАРТб-26-1",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void panelChart_SMI_Paint(object? sender, PaintEventArgs e)
    {
        int repair = stats.Count - stats.Ready;
        int available = Math.Max(0, panelChart_SMI.ClientSize.Width - 155);
        int total = Math.Max(1, stats.Count);

        e.Graphics.DrawString($"Исправен ({stats.Ready})", Font, Brushes.Black, 5, 6);
        e.Graphics.DrawString($"На ремонте ({repair})", Font, Brushes.Black, 5, 28);
        e.Graphics.FillRectangle(Brushes.SeaGreen, 130, 6, available * stats.Ready / total, 15);
        e.Graphics.FillRectangle(Brushes.SteelBlue, 130, 28, available * repair / total, 15);
    }

    private void panelChart_SMI_Resize(object? sender, EventArgs e)
    {
        panelChart_SMI.Invalidate();
    }
}

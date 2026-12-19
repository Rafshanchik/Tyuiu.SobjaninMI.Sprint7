namespace Tyuiu.SobjaninMI.Sprint7.Project.V8;

partial class FormMain_SMI
{
    private System.ComponentModel.IContainer components = null;
    private ToolTip toolTipFleet_SMI;

    private MenuStrip menuMain_SMI;
    private ToolStripMenuItem menuItemFile_SMI;
    private ToolStripMenuItem menuItemHelp_SMI;
    private ToolStripMenuItem menuItemOpen_SMI;
    private ToolStripMenuItem menuItemSave_SMI;
    private ToolStripMenuItem menuItemExit_SMI;
    private ToolStripMenuItem menuItemGuide_SMI;
    private ToolStripMenuItem menuItemAbout_SMI;
    private ToolStrip toolStripMain_SMI;
    private ToolStripButton toolButtonOpen_SMI;
    private ToolStripButton toolButtonSave_SMI;
    private ToolStripButton toolButtonGuide_SMI;
    private ToolStripButton toolButtonAbout_SMI;
    private TableLayoutPanel layoutMain_SMI;
    private FlowLayoutPanel flowEditor_SMI;
    private FlowLayoutPanel flowActions_SMI;
    private FlowLayoutPanel flowFilters_SMI;
    private NumericUpDown numericUpDownCapacity_SMI;
    private Label labelPlate_SMI;
    private TextBox textBoxPlate_SMI;
    private Label labelBrand_SMI;
    private TextBox textBoxBrand_SMI;
    private Label labelCapacity_SMI;
    private CheckBox checkBoxReady_SMI;
    private Button buttonSaveVehicle_SMI;
    private Button buttonEditVehicle_SMI;
    private Button buttonClearEditor_SMI;
    private Label labelSearch_SMI;
    private TextBox textBoxSearch_SMI;
    private CheckBox checkBoxOnlyReady_SMI;
    private CheckBox checkBoxSortCapacity_SMI;
    private DataGridView dataGridViewFleet_SMI;
    private DataGridViewTextBoxColumn columnPlate_SMI;
    private DataGridViewTextBoxColumn columnBrand_SMI;
    private DataGridViewTextBoxColumn columnCondition_SMI;
    private DataGridViewTextBoxColumn columnCapacity_SMI;
    private Label labelStatistics_SMI;
    private Panel panelChart_SMI;
    private OpenFileDialog openFileDialogFleet_SMI;
    private SaveFileDialog saveFileDialogFleet_SMI;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
            openFileDialogFleet_SMI.Dispose();
            saveFileDialogFleet_SMI.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        toolTipFleet_SMI = new ToolTip(components);
        menuMain_SMI = new MenuStrip();
        menuItemFile_SMI = new ToolStripMenuItem();
        menuItemHelp_SMI = new ToolStripMenuItem();
        menuItemOpen_SMI = new ToolStripMenuItem();
        menuItemSave_SMI = new ToolStripMenuItem();
        menuItemExit_SMI = new ToolStripMenuItem();
        menuItemGuide_SMI = new ToolStripMenuItem();
        menuItemAbout_SMI = new ToolStripMenuItem();
        toolStripMain_SMI = new ToolStrip();
        toolButtonOpen_SMI = new ToolStripButton();
        toolButtonSave_SMI = new ToolStripButton();
        toolButtonGuide_SMI = new ToolStripButton();
        toolButtonAbout_SMI = new ToolStripButton();
        layoutMain_SMI = new TableLayoutPanel();
        flowEditor_SMI = new FlowLayoutPanel();
        flowActions_SMI = new FlowLayoutPanel();
        flowFilters_SMI = new FlowLayoutPanel();
        numericUpDownCapacity_SMI = new NumericUpDown();
        labelPlate_SMI = new Label();
        textBoxPlate_SMI = new TextBox();
        labelBrand_SMI = new Label();
        textBoxBrand_SMI = new TextBox();
        labelCapacity_SMI = new Label();
        checkBoxReady_SMI = new CheckBox();
        buttonSaveVehicle_SMI = new Button();
        buttonEditVehicle_SMI = new Button();
        buttonClearEditor_SMI = new Button();
        labelSearch_SMI = new Label();
        textBoxSearch_SMI = new TextBox();
        checkBoxOnlyReady_SMI = new CheckBox();
        checkBoxSortCapacity_SMI = new CheckBox();
        dataGridViewFleet_SMI = new DataGridView();
        columnPlate_SMI = new DataGridViewTextBoxColumn();
        columnBrand_SMI = new DataGridViewTextBoxColumn();
        columnCondition_SMI = new DataGridViewTextBoxColumn();
        columnCapacity_SMI = new DataGridViewTextBoxColumn();
        labelStatistics_SMI = new Label();
        panelChart_SMI = new Panel();
        openFileDialogFleet_SMI = new OpenFileDialog();
        saveFileDialogFleet_SMI = new SaveFileDialog();

        SuspendLayout();
        layoutMain_SMI.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewFleet_SMI).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericUpDownCapacity_SMI).BeginInit();

        // menuMain_SMI
        menuMain_SMI.Name = "menuMain_SMI";

        // menuItemFile_SMI
        menuItemFile_SMI.Name = "menuItemFile_SMI";
        menuItemFile_SMI.Text = "Файл";

        // menuItemHelp_SMI
        menuItemHelp_SMI.Name = "menuItemHelp_SMI";
        menuItemHelp_SMI.Text = "Справка";

        // menuItemOpen_SMI
        menuItemOpen_SMI.Name = "menuItemOpen_SMI";
        menuItemOpen_SMI.Text = "Открыть CSV…";
        menuItemOpen_SMI.Click += openCsv_SMI_Click;

        // menuItemSave_SMI
        menuItemSave_SMI.Name = "menuItemSave_SMI";
        menuItemSave_SMI.Text = "Сохранить CSV…";
        menuItemSave_SMI.Click += saveCsv_SMI_Click;

        // menuItemExit_SMI
        menuItemExit_SMI.Name = "menuItemExit_SMI";
        menuItemExit_SMI.Text = "Выход";
        menuItemExit_SMI.Click += menuItemExit_SMI_Click;

        // menuItemGuide_SMI
        menuItemGuide_SMI.Name = "menuItemGuide_SMI";
        menuItemGuide_SMI.Text = "Руководство";
        menuItemGuide_SMI.Click += guide_SMI_Click;

        // menuItemAbout_SMI
        menuItemAbout_SMI.Name = "menuItemAbout_SMI";
        menuItemAbout_SMI.Text = "О программе";
        menuItemAbout_SMI.Click += about_SMI_Click;

        // toolStripMain_SMI
        toolStripMain_SMI.Name = "toolStripMain_SMI";
        toolStripMain_SMI.GripStyle = ToolStripGripStyle.Hidden;

        // toolButtonOpen_SMI
        toolButtonOpen_SMI.Name = "toolButtonOpen_SMI";
        toolButtonOpen_SMI.Text = "Открыть CSV…";
        toolButtonOpen_SMI.DisplayStyle = ToolStripItemDisplayStyle.Text;
        toolButtonOpen_SMI.ToolTipText = "Загрузить список машин из CSV";
        toolButtonOpen_SMI.Click += openCsv_SMI_Click;

        // toolButtonSave_SMI
        toolButtonSave_SMI.Name = "toolButtonSave_SMI";
        toolButtonSave_SMI.Text = "Сохранить CSV…";
        toolButtonSave_SMI.DisplayStyle = ToolStripItemDisplayStyle.Text;
        toolButtonSave_SMI.ToolTipText = "Записать весь автопарк в CSV";
        toolButtonSave_SMI.Click += saveCsv_SMI_Click;

        // toolButtonGuide_SMI
        toolButtonGuide_SMI.Name = "toolButtonGuide_SMI";
        toolButtonGuide_SMI.Text = "Руководство";
        toolButtonGuide_SMI.DisplayStyle = ToolStripItemDisplayStyle.Text;
        toolButtonGuide_SMI.ToolTipText = "Показать порядок работы";
        toolButtonGuide_SMI.Click += guide_SMI_Click;

        // toolButtonAbout_SMI
        toolButtonAbout_SMI.Name = "toolButtonAbout_SMI";
        toolButtonAbout_SMI.Text = "?";
        toolButtonAbout_SMI.DisplayStyle = ToolStripItemDisplayStyle.Text;
        toolButtonAbout_SMI.ToolTipText = "О программе";
        toolButtonAbout_SMI.Click += about_SMI_Click;

        // layoutMain_SMI
        layoutMain_SMI.Name = "layoutMain_SMI";
        layoutMain_SMI.ColumnCount = 1;
        layoutMain_SMI.RowCount = 6;
        layoutMain_SMI.Dock = DockStyle.Fill;
        layoutMain_SMI.Padding = new Padding(8);

        // flowEditor_SMI
        flowEditor_SMI.Name = "flowEditor_SMI";
        flowEditor_SMI.Dock = DockStyle.Fill;
        flowEditor_SMI.WrapContents = false;

        // flowActions_SMI
        flowActions_SMI.Name = "flowActions_SMI";
        flowActions_SMI.Dock = DockStyle.Fill;
        flowActions_SMI.WrapContents = false;

        // flowFilters_SMI
        flowFilters_SMI.Name = "flowFilters_SMI";
        flowFilters_SMI.Dock = DockStyle.Fill;
        flowFilters_SMI.WrapContents = false;

        // numericUpDownCapacity_SMI
        numericUpDownCapacity_SMI.Name = "numericUpDownCapacity_SMI";
        numericUpDownCapacity_SMI.AccessibleName = "Грузоподъёмность";
        numericUpDownCapacity_SMI.Width = 84;
        numericUpDownCapacity_SMI.DecimalPlaces = 2;
        numericUpDownCapacity_SMI.Minimum = 0.01m;
        numericUpDownCapacity_SMI.Maximum = 10000m;
        numericUpDownCapacity_SMI.Value = 1m;
        numericUpDownCapacity_SMI.Increment = 0.1m;

        // labelPlate_SMI
        labelPlate_SMI.Name = "labelPlate_SMI";
        labelPlate_SMI.Text = "Госномер";
        labelPlate_SMI.AutoSize = true;
        labelPlate_SMI.Margin = new Padding(5, 8, 3, 0);

        // textBoxPlate_SMI
        textBoxPlate_SMI.Name = "textBoxPlate_SMI";
        textBoxPlate_SMI.Width = 104;
        textBoxPlate_SMI.AccessibleName = "Госномер";
        textBoxPlate_SMI.MaxLength = 20;

        // labelBrand_SMI
        labelBrand_SMI.Name = "labelBrand_SMI";
        labelBrand_SMI.Text = "Марка";
        labelBrand_SMI.AutoSize = true;
        labelBrand_SMI.Margin = new Padding(5, 8, 3, 0);

        // textBoxBrand_SMI
        textBoxBrand_SMI.Name = "textBoxBrand_SMI";
        textBoxBrand_SMI.Width = 144;
        textBoxBrand_SMI.AccessibleName = "Марка";
        textBoxBrand_SMI.MaxLength = 60;

        // labelCapacity_SMI
        labelCapacity_SMI.Name = "labelCapacity_SMI";
        labelCapacity_SMI.Text = "Грузоподъёмность, т";
        labelCapacity_SMI.AutoSize = true;
        labelCapacity_SMI.Margin = new Padding(5, 8, 3, 0);

        // checkBoxReady_SMI
        checkBoxReady_SMI.Name = "checkBoxReady_SMI";
        checkBoxReady_SMI.Text = "Исправен";
        checkBoxReady_SMI.AutoSize = true;
        checkBoxReady_SMI.Margin = new Padding(6, 6, 3, 0);
        checkBoxReady_SMI.Checked = true;

        // buttonSaveVehicle_SMI
        buttonSaveVehicle_SMI.Name = "buttonSaveVehicle_SMI";
        buttonSaveVehicle_SMI.Text = "Добавить";
        buttonSaveVehicle_SMI.Size = new Size(140, 27);
        buttonSaveVehicle_SMI.UseVisualStyleBackColor = true;
        buttonSaveVehicle_SMI.Click += buttonSaveVehicle_SMI_Click;

        // buttonEditVehicle_SMI
        buttonEditVehicle_SMI.Name = "buttonEditVehicle_SMI";
        buttonEditVehicle_SMI.Text = "Редактировать";
        buttonEditVehicle_SMI.Size = new Size(120, 27);
        buttonEditVehicle_SMI.UseVisualStyleBackColor = true;
        buttonEditVehicle_SMI.Click += buttonEditVehicle_SMI_Click;

        // buttonClearEditor_SMI
        buttonClearEditor_SMI.Name = "buttonClearEditor_SMI";
        buttonClearEditor_SMI.Text = "Очистить поля";
        buttonClearEditor_SMI.Size = new Size(118, 27);
        buttonClearEditor_SMI.UseVisualStyleBackColor = true;
        buttonClearEditor_SMI.Click += buttonClearEditor_SMI_Click;

        // labelSearch_SMI
        labelSearch_SMI.Name = "labelSearch_SMI";
        labelSearch_SMI.Text = "Номер или марка";
        labelSearch_SMI.AutoSize = true;
        labelSearch_SMI.Margin = new Padding(5, 8, 3, 0);

        // textBoxSearch_SMI
        textBoxSearch_SMI.Name = "textBoxSearch_SMI";
        textBoxSearch_SMI.Width = 160;
        textBoxSearch_SMI.AccessibleName = "Поиск";
        textBoxSearch_SMI.TextChanged += filter_SMI_Changed;

        // checkBoxOnlyReady_SMI
        checkBoxOnlyReady_SMI.Name = "checkBoxOnlyReady_SMI";
        checkBoxOnlyReady_SMI.Text = "Только исправные";
        checkBoxOnlyReady_SMI.AutoSize = true;
        checkBoxOnlyReady_SMI.Margin = new Padding(6, 6, 3, 0);
        checkBoxOnlyReady_SMI.CheckedChanged += filter_SMI_Changed;

        // checkBoxSortCapacity_SMI
        checkBoxSortCapacity_SMI.Name = "checkBoxSortCapacity_SMI";
        checkBoxSortCapacity_SMI.Text = "По грузоподъёмности ↑";
        checkBoxSortCapacity_SMI.AutoSize = true;
        checkBoxSortCapacity_SMI.Margin = new Padding(6, 6, 3, 0);
        checkBoxSortCapacity_SMI.CheckedChanged += filter_SMI_Changed;

        // dataGridViewFleet_SMI
        dataGridViewFleet_SMI.Name = "dataGridViewFleet_SMI";
        dataGridViewFleet_SMI.AccessibleName = "Таблица автомобилей";
        dataGridViewFleet_SMI.Dock = DockStyle.Fill;
        dataGridViewFleet_SMI.ReadOnly = true;
        dataGridViewFleet_SMI.AllowUserToAddRows = false;
        dataGridViewFleet_SMI.AllowUserToDeleteRows = false;
        dataGridViewFleet_SMI.MultiSelect = false;
        dataGridViewFleet_SMI.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewFleet_SMI.RowHeadersVisible = false;
        dataGridViewFleet_SMI.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewFleet_SMI.BackgroundColor = SystemColors.Window;

        // columnPlate_SMI
        columnPlate_SMI.Name = "columnPlate_SMI";
        columnPlate_SMI.HeaderText = "Госномер";
        columnPlate_SMI.FillWeight = 85F;
        columnPlate_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // columnBrand_SMI
        columnBrand_SMI.Name = "columnBrand_SMI";
        columnBrand_SMI.HeaderText = "Марка";
        columnBrand_SMI.FillWeight = 118F;
        columnBrand_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // columnCondition_SMI
        columnCondition_SMI.Name = "columnCondition_SMI";
        columnCondition_SMI.HeaderText = "Состояние";
        columnCondition_SMI.FillWeight = 88F;
        columnCondition_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // columnCapacity_SMI
        columnCapacity_SMI.Name = "columnCapacity_SMI";
        columnCapacity_SMI.HeaderText = "Грузоподъёмность, т";
        columnCapacity_SMI.FillWeight = 106F;
        columnCapacity_SMI.SortMode = DataGridViewColumnSortMode.NotSortable;

        // labelStatistics_SMI
        labelStatistics_SMI.Name = "labelStatistics_SMI";
        labelStatistics_SMI.Dock = DockStyle.Fill;
        labelStatistics_SMI.TextAlign = ContentAlignment.MiddleLeft;

        // panelChart_SMI
        panelChart_SMI.Name = "panelChart_SMI";
        panelChart_SMI.AccessibleName = "Диаграмма по состоянию";
        panelChart_SMI.Dock = DockStyle.Fill;
        panelChart_SMI.BackColor = SystemColors.Window;
        panelChart_SMI.BorderStyle = BorderStyle.FixedSingle;
        panelChart_SMI.Paint += panelChart_SMI_Paint;
        panelChart_SMI.Resize += panelChart_SMI_Resize;

        // openFileDialogFleet_SMI
        openFileDialogFleet_SMI.Title = "Открыть автопарк";
        openFileDialogFleet_SMI.Filter = "Файлы CSV (*.csv)|*.csv";

        // saveFileDialogFleet_SMI
        saveFileDialogFleet_SMI.Title = "Сохранить автопарк";
        saveFileDialogFleet_SMI.Filter = "Файлы CSV (*.csv)|*.csv";
        saveFileDialogFleet_SMI.DefaultExt = "csv";
        saveFileDialogFleet_SMI.FileName = "Автопарк.csv";

        menuMain_SMI.Items.AddRange(new ToolStripItem[] { menuItemFile_SMI, menuItemHelp_SMI });
        menuItemFile_SMI.DropDownItems.AddRange(new ToolStripItem[] { menuItemOpen_SMI, menuItemSave_SMI, menuItemExit_SMI });
        menuItemHelp_SMI.DropDownItems.AddRange(new ToolStripItem[] { menuItemGuide_SMI, menuItemAbout_SMI });
        toolStripMain_SMI.Items.AddRange(new ToolStripItem[] { toolButtonOpen_SMI, toolButtonSave_SMI, toolButtonGuide_SMI, toolButtonAbout_SMI });
        layoutMain_SMI.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutMain_SMI.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layoutMain_SMI.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        layoutMain_SMI.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
        layoutMain_SMI.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutMain_SMI.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        layoutMain_SMI.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        flowEditor_SMI.Controls.Add(labelPlate_SMI);
        flowEditor_SMI.Controls.Add(textBoxPlate_SMI);
        flowEditor_SMI.Controls.Add(labelBrand_SMI);
        flowEditor_SMI.Controls.Add(textBoxBrand_SMI);
        flowEditor_SMI.Controls.Add(labelCapacity_SMI);
        flowEditor_SMI.Controls.Add(numericUpDownCapacity_SMI);
        flowEditor_SMI.Controls.Add(checkBoxReady_SMI);
        flowActions_SMI.Controls.Add(buttonSaveVehicle_SMI);
        flowActions_SMI.Controls.Add(buttonEditVehicle_SMI);
        flowActions_SMI.Controls.Add(buttonClearEditor_SMI);
        flowFilters_SMI.Controls.Add(labelSearch_SMI);
        flowFilters_SMI.Controls.Add(textBoxSearch_SMI);
        flowFilters_SMI.Controls.Add(checkBoxOnlyReady_SMI);
        flowFilters_SMI.Controls.Add(checkBoxSortCapacity_SMI);
        dataGridViewFleet_SMI.Columns.AddRange(new DataGridViewColumn[] { columnPlate_SMI, columnBrand_SMI, columnCondition_SMI, columnCapacity_SMI });
        columnCapacity_SMI.DefaultCellStyle.Format = "F2";
        layoutMain_SMI.Controls.Add(flowEditor_SMI, 0, 0);
        layoutMain_SMI.Controls.Add(flowActions_SMI, 0, 1);
        layoutMain_SMI.Controls.Add(flowFilters_SMI, 0, 2);
        layoutMain_SMI.Controls.Add(dataGridViewFleet_SMI, 0, 3);
        layoutMain_SMI.Controls.Add(labelStatistics_SMI, 0, 4);
        layoutMain_SMI.Controls.Add(panelChart_SMI, 0, 5);
        toolTipFleet_SMI.SetToolTip(numericUpDownCapacity_SMI, "Грузоподъёмность в тоннах");
        toolTipFleet_SMI.SetToolTip(textBoxPlate_SMI, "Уникальный номер машины");
        toolTipFleet_SMI.SetToolTip(textBoxBrand_SMI, "Марка машины");
        toolTipFleet_SMI.SetToolTip(checkBoxReady_SMI, "Сними галочку, если машина на ремонте");
        toolTipFleet_SMI.SetToolTip(buttonSaveVehicle_SMI, "Добавить запись или сохранить правку");
        toolTipFleet_SMI.SetToolTip(buttonEditVehicle_SMI, "Перенести выбранную машину из таблицы в поля");
        toolTipFleet_SMI.SetToolTip(buttonClearEditor_SMI, "Очистить поля и выйти из режима правки");
        toolTipFleet_SMI.SetToolTip(textBoxSearch_SMI, "Найти машину по части госномера или марки");
        toolTipFleet_SMI.SetToolTip(checkBoxOnlyReady_SMI, "Скрыть машины на ремонте");
        toolTipFleet_SMI.SetToolTip(checkBoxSortCapacity_SMI, "Показать машины от меньшей грузоподъёмности к большей");
        toolTipFleet_SMI.SetToolTip(dataGridViewFleet_SMI, "Выбери строку и нажми «Редактировать»");
        toolTipFleet_SMI.SetToolTip(labelStatistics_SMI, "Статистика по машинам, которые видны в таблице");
        toolTipFleet_SMI.SetToolTip(panelChart_SMI, "Соотношение исправных машин и машин на ремонте среди видимых строк");

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 490);
        MinimumSize = new Size(760, 425);
        MainMenuStrip = menuMain_SMI;
        Name = "FormMain_SMI";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Автопарк | Спринт 7 | Вариант 8";
        Controls.Add(layoutMain_SMI);
        Controls.Add(toolStripMain_SMI);
        Controls.Add(menuMain_SMI);
        FormClosing += formMain_SMI_FormClosing;
        ((System.ComponentModel.ISupportInitialize)numericUpDownCapacity_SMI).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewFleet_SMI).EndInit();
        layoutMain_SMI.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}

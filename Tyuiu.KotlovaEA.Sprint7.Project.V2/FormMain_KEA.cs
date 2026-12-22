using System.Text;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.KotlovaEA.Sprint7.Project.V2.Lib;

namespace Tyuiu.KotlovaEA.Sprint7.Project.V2;

public partial class FormMain_KEA : Form
{
    DataService ds = new DataService();
    private List<Delivery> rows = [];
    private string? filePath;
    private bool modified;
    private Dictionary<string, decimal> totals = [];

    public FormMain_KEA()
    {
        InitializeComponent();
        dataGridViewDeliveries_KEA.AutoGenerateColumns = false;

        // Шапка таблицы — тёмно-розовая, включая выделенную колонку
        dataGridViewDeliveries_KEA.EnableHeadersVisualStyles = false;
        dataGridViewDeliveries_KEA.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(180, 40, 90);
        dataGridViewDeliveries_KEA.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dataGridViewDeliveries_KEA.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 40, 90);
        dataGridViewDeliveries_KEA.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

        // Выделение строки — ярко-розовое
        dataGridViewDeliveries_KEA.DefaultCellStyle.SelectionBackColor = Color.HotPink;
        dataGridViewDeliveries_KEA.DefaultCellStyle.SelectionForeColor = Color.White;

        foreach (var column in new[] { columnCapital_KEA, columnCost_KEA })
        {
            column.DefaultCellStyle.Format = "N2";
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        dataGridViewDeliveries_KEA.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Edit(false); };
        textBoxSearch_KEA.TextChanged += (_, _) => RefreshRows();
        comboBoxStore_KEA.SelectedIndexChanged += (_, _) => RefreshRows();
        comboBoxSort_KEA.SelectedIndexChanged += (_, _) => RefreshRows();
        FormClosing += (_, e) => e.Cancel = !ConfirmChanges();
        Load += (_, _) => LoadFile(Path.Combine(AppContext.BaseDirectory, "Stores.csv"), true);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.O:
                toolStripButtonOpen_KEA.PerformClick();
                return true;
            case Keys.Control | Keys.S:
                toolStripButtonSave_KEA.PerformClick();
                return true;
            case Keys.Insert:
                toolStripButtonAdd_KEA.PerformClick();
                return true;
            case Keys.F2:
                toolStripButtonEdit_KEA.PerformClick();
                return true;
            case Keys.Control | Keys.R:
                toolStripButtonReset_KEA.PerformClick();
                return true;
            case Keys.F1:
                menuItemGuide_KEA.PerformClick();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    private void menuItemNew_KEA_Click(object? sender, EventArgs e)
    { if (ConfirmChanges()) SetRows([], null); }

    private void buttonOpen_KEA_Click(object? sender, EventArgs e) => Open();
    private void buttonSave_KEA_Click(object? sender, EventArgs e) => Save(false);
    private void menuItemSaveAs_KEA_Click(object? sender, EventArgs e) => Save(true);
    private void menuItemExit_KEA_Click(object? sender, EventArgs e) => Close();
    private void buttonAdd_KEA_Click(object? sender, EventArgs e) => Edit(true);
    private void buttonEdit_KEA_Click(object? sender, EventArgs e) => Edit(false);
    private void buttonReset_KEA_Click(object? sender, EventArgs e) => ResetFilters();

    private void buttonGuide_KEA_Click(object? sender, EventArgs e)
    {
        using var form = new FormGuide_KEA();
        form.ShowDialog(this);
    }

    private void menuItemAbout_KEA_Click(object? sender, EventArgs e)
    {
        using var form = new FormAbout_KEA();
        form.ShowDialog(this);
    }

    private void ResetFilters()
    {
        textBoxSearch_KEA.Clear();
        comboBoxSort_KEA.SelectedIndex = 0;
        comboBoxStore_KEA.Items.Clear();
        comboBoxStore_KEA.Items.Add("Все магазины");
        foreach (var row in rows.DistinctBy(r => r.StoreId).OrderBy(r => r.Store))
            comboBoxStore_KEA.Items.Add(new StoreChoice(row.StoreId, row.Store));
        comboBoxStore_KEA.SelectedIndex = 0;
        RefreshRows();
    }

    private record StoreChoice(int Id, string Title)
    {
        public override string ToString() => $"{Title} №{Id}";
    }

    private void RefreshRows()
    {
        Text = $"Сеть магазинов — {Path.GetFileName(filePath) ?? "Новый журнал"}{(modified ? " *" : "")}";
        var selected = comboBoxStore_KEA.SelectedItem as StoreChoice;
        var visible = ds.SelectRows(rows, textBoxSearch_KEA.Text, selected?.Id, comboBoxSort_KEA.SelectedIndex);
        dataGridViewDeliveries_KEA.DataSource = visible;
        var s = ds.Calculate(visible);
        labelStatistics_KEA.Text = $"Поставок  {s.Count} из {rows.Count}    •    Сумма  {s.Total:N2} ₽    •    Среднее  {s.Average:N2} ₽    •    Мин.  {s.Min:N2} ₽    •    Макс.  {s.Max:N2} ₽";
        totals = ds.ByStore(visible);
        DrawChart();
    }

    private void DrawChart()
    {
        var series = chartStores_KEA.Series[0];
        var points = series.Points;
        points.Clear();

        series.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        series.LabelForeColor = Color.Black;

        foreach (var store in totals)
        {
            int i = points.AddXY(store.Key, store.Value);
            points[i].Label = store.Value.ToString("N2");
            points[i].Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            points[i].LabelForeColor = Color.Black;
        }

        var area = chartStores_KEA.ChartAreas[0];
        var axis = area.AxisX;

        axis.Maximum = Math.Max(1, points.Count) + 0.5;
        axis.IsMarginVisible = true;

        var view = axis.ScaleView;
        view.Position = 0.5;
        view.Size = points.Count > 9 ? 9 : double.NaN;

        chartStores_KEA.Titles[0].Visible = points.Count == 0;
    }

    private void Edit(bool add)
    {
        var current = add ? null : dataGridViewDeliveries_KEA.CurrentRow?.DataBoundItem as Delivery;
        if (!add && current == null)
        {
            MessageBox.Show(this, "Выберите поставку в таблице.", "Изменение поставки");
            return;
        }
        using var form = new FormDelivery_KEA(current);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        int index = add ? rows.Count : rows.FindIndex(r => ReferenceEquals(r, current));
        if (add) rows.Add(form.Result!);
        else rows[index] = form.Result!;
        modified = true;
        ResetFilters();
        dataGridViewDeliveries_KEA.CurrentCell = dataGridViewDeliveries_KEA.Rows[index].Cells[0];
    }

    private void SetRows(List<Delivery> data, string? path)
    {
        rows = data;
        filePath = path;
        modified = false;
        ResetFilters();
    }

    private void LoadFile(string path, bool example)
    {
        try
        {
            using var input = File.OpenText(path);
            SetRows(ds.Read(input), example ? null : path);
            if (example) Text = "Сеть магазинов";
        }
        catch (Exception ex)
        {
            if (example) SetRows([], null);
            MessageBox.Show(this, ex.Message, "Не удалось открыть CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Open()
    {
        using var openFileDialogStores_KEA = new OpenFileDialog { Title = "Открыть журнал поставок", Filter = "CSV (*.csv)|*.csv" };
        if (openFileDialogStores_KEA.ShowDialog(this) == DialogResult.OK && ConfirmChanges())
            LoadFile(openFileDialogStores_KEA.FileName, false);
    }

    private bool Save(bool saveAs)
    {
        string? path = filePath;
        if (saveAs || path == null)
        {
            using var saveFileDialogStores_KEA = new SaveFileDialog
            {
                Title = "Сохранить журнал поставок",
                Filter = "CSV (*.csv)|*.csv",
                FileName = "Поставки.csv",
                DefaultExt = "csv"
            };
            if (saveFileDialogStores_KEA.ShowDialog(this) != DialogResult.OK) return false;
            path = saveFileDialogStores_KEA.FileName;
        }
        try
        {
            using var output = new StringWriter();
            ds.Write(output, rows);
            File.WriteAllText(path, output.ToString(), new UTF8Encoding(true));
            filePath = path;
            modified = false;
            RefreshRows();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Не удалось сохранить CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private bool ConfirmChanges() => !modified ||
        MessageBox.Show(this, "Сохранить изменения в журнале?", "Сеть магазинов",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question) switch
        {
            DialogResult.Yes => Save(false),
            DialogResult.No => true,
            _ => false
        };

    private void chartStores_KEA_Click(object sender, EventArgs e)
    {

    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.KotlovaEA.Sprint7.Project.V2.Lib;
namespace Tyuiu.KotlovaEA.Sprint7.Project.V2;

public partial class FormDelivery_KEA : Form
{
    private readonly TextBox[] boxes = new TextBox[14];
    private readonly DataService ds = new DataService();

    public Delivery? Result { get; private set; }

    public FormDelivery_KEA(Delivery? current)
    {
        InitializeComponent();

        Text = current == null ? "Новая поставка" : "Изменение поставки";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoScroll = false;

        // 14 строк по 40px + верх/низ + кнопки
        int rowHeight = 40;
        int rows = DataService.Headers.Length;

        Width = 760;
        Height = 60 + rows * rowHeight + 80;

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(10, 10, 10, 10),
            RowCount = rows,
            AutoScroll = false
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260F));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        for (int i = 0; i < rows; i++)
        {
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));

            var label = new Label
            {
                Text = DataService.Headers[i],
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            };
            grid.Controls.Add(label, 0, i);

            var tb = new TextBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Width = 400,
                Margin = new Padding(3, 8, 3, 8)
            };
            boxes[i] = tb;
            grid.Controls.Add(tb, 1, i);
        }

        if (current != null)
        {
            var f = current.Fields();
            for (int i = 0; i < boxes.Length; i++) boxes[i].Text = f[i];
        }

        var panel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 56
        };

        var ok = new Button
        {
            Text = "OK",
            Width = 100,
            Height = 34,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        ok.Location = new Point(panel.Width - 230, 12);
        ok.Click += (_, _) => OnOk();

        var cancel = new Button
        {
            Text = "Отмена",
            Width = 100,
            Height = 34,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        cancel.Location = new Point(panel.Width - 120, 12);
        cancel.DialogResult = DialogResult.Cancel;

        panel.Controls.Add(ok);
        panel.Controls.Add(cancel);

        Controls.Add(grid);
        Controls.Add(panel);

        AcceptButton = ok;
        CancelButton = cancel;

        // пересчёт позиции кнопок при изменении размеров
        panel.Resize += (_, _) =>
        {
            ok.Left = panel.Width - 230;
            cancel.Left = panel.Width - 120;
        };
    }

    private void OnOk()
    {
        try
        {
            var values = boxes.Select(b => b.Text).ToArray();
            Result = ds.Parse(values);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Проверка данных",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
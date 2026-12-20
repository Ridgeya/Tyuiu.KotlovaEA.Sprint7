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

namespace Tyuiu.KotlovaEA.Sprint7.Project.V2
{
    public partial class FormDelivery_KEA : Form
    {
        private readonly TextBox[] boxes = new TextBox[14];
        private readonly DataService ds = new DataService();

        public Delivery? Result { get; private set; }

        public FormDelivery_KEA(Delivery? current)
        {
            InitializeComponent();
            Text = current == null ? "Новая поставка" : "Изменение поставки";
            Width = 820;
            Height = 560;

            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10) };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            for (int i = 0; i < DataService.Headers.Length; i++)
            {
                grid.Controls.Add(new Label { Text = DataService.Headers[i], AutoSize = true, Anchor = AnchorStyles.Left });
                var tb = new TextBox { Dock = DockStyle.Fill };
                boxes[i] = tb;
                grid.Controls.Add(tb);
            }

            if (current != null)
            {
                var f = current.Fields();
                for (int i = 0; i < boxes.Length; i++) boxes[i].Text = f[i];
            }

            var panel = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft };
            var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 100 };
            var ok = new Button { Text = "OK", Width = 100 };
            ok.Click += (_, _) => OnOk();
            panel.Controls.Add(cancel);
            panel.Controls.Add(ok);

            Controls.Add(grid);
            Controls.Add(panel);
            AcceptButton = ok;
            CancelButton = cancel;
            StartPosition = FormStartPosition.CenterParent;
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
                MessageBox.Show(this, ex.Message, "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
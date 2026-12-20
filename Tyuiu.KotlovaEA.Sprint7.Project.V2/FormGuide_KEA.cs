using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.KotlovaEA.Sprint7.Project.V2
{
    public partial class FormGuide_KEA : Form
    {
        public FormGuide_KEA()
        {
            InitializeComponent();
            Text = "Руководство пользователя";
            Width = 640;
            Height = 420;

            var text = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                BackColor = SystemColors.Window,
                Font = new Font("Segoe UI", 10F),
                Text =
                    "1. Открыть CSV (Ctrl+O) — загрузить журнал поставок.\r\n" +
                    "2. Поиск — введите часть значения в поле «Поиск по всем полям».\r\n" +
                    "3. Фильтр по магазину — выберите магазин в списке.\r\n" +
                    "4. Сортировка — выберите порядок в списке сортировки.\r\n" +
                    "5. Добавить поставку (Insert) / Изменить (F2 или двойной щелчок).\r\n" +
                    "6. Сбросить фильтры (Ctrl+R).\r\n" +
                    "7. Сохранить (Ctrl+S) или «Сохранить как…» (Ctrl+Shift+S).\r\n" +
                    "8. F1 — это руководство; «О программе» — сведения о разработчике."
            };

            Controls.Add(text);
        }
    }
}
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.KotlovaEA.Sprint7.Project.V2
{
    partial class FormMain_KEA
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolTipMain_KEA = new ToolTip(components);
            textBoxSearch_KEA = new TextBox();
            comboBoxStore_KEA = new ComboBox();
            comboBoxSort_KEA = new ComboBox();
            chartStores_KEA = new Chart();
            chartArea1 = new ChartArea();
            series1 = new Series();
            title1 = new Title();
            ((System.ComponentModel.ISupportInitialize)chartStores_KEA).BeginInit();
            tableLayoutPanelCommands_KEA = new TableLayoutPanel();
            menuStripMain_KEA = new MenuStrip();
            menuItemFile_KEA = new ToolStripMenuItem();
            menuItemNew_KEA = new ToolStripMenuItem();
            menuItemSaveAs_KEA = new ToolStripMenuItem();
            menuItemExit_KEA = new ToolStripMenuItem();
            toolStripMain_KEA = new ToolStrip();
            toolStripButtonOpen_KEA = new ToolStripButton();
            toolStripButtonSave_KEA = new ToolStripButton();
            toolStripButtonAdd_KEA = new ToolStripButton();
            toolStripButtonEdit_KEA = new ToolStripButton();
            toolStripButtonReset_KEA = new ToolStripButton();
            menuItemHelp_KEA = new ToolStripMenuItem();
            menuItemGuide_KEA = new ToolStripMenuItem();
            menuItemAbout_KEA = new ToolStripMenuItem();
            flowLayoutPanelFilters_KEA = new FlowLayoutPanel();
            labelStatistics_KEA = new Label();
            splitContainerReport_KEA = new SplitContainer();
            dataGridViewDeliveries_KEA = new DataGridView();
            columnStore_KEA = new DataGridViewTextBoxColumn();
            columnCost_KEA = new DataGridViewTextBoxColumn();
            columnSupplier_KEA = new DataGridViewTextBoxColumn();
            columnOwner_KEA = new DataGridViewTextBoxColumn();
            columnStoreId_KEA = new DataGridViewTextBoxColumn();
            columnAddress_KEA = new DataGridViewTextBoxColumn();
            columnPhone_KEA = new DataGridViewTextBoxColumn();
            columnOwnerId_KEA = new DataGridViewTextBoxColumn();
            columnOwnerAddress_KEA = new DataGridViewTextBoxColumn();
            columnOwnerPhone_KEA = new DataGridViewTextBoxColumn();
            columnCapital_KEA = new DataGridViewTextBoxColumn();
            columnSupplierId_KEA = new DataGridViewTextBoxColumn();
            columnSupplierAddress_KEA = new DataGridViewTextBoxColumn();
            columnSupplierPhone_KEA = new DataGridViewTextBoxColumn();
            labelChartTitle_KEA = new Label();

            tableLayoutPanelCommands_KEA.SuspendLayout();
            menuStripMain_KEA.SuspendLayout();
            toolStripMain_KEA.SuspendLayout();
            flowLayoutPanelFilters_KEA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerReport_KEA).BeginInit();
            splitContainerReport_KEA.Panel1.SuspendLayout();
            splitContainerReport_KEA.Panel2.SuspendLayout();
            splitContainerReport_KEA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDeliveries_KEA).BeginInit();
            SuspendLayout();

            // textBoxSearch_KEA
            textBoxSearch_KEA.Location = new Point(11, 11);
            textBoxSearch_KEA.Name = "textBoxSearch_KEA";
            textBoxSearch_KEA.PlaceholderText = "Поиск по всем полям";
            textBoxSearch_KEA.Size = new Size(220, 34);
            textBoxSearch_KEA.TabIndex = 0;
            toolTipMain_KEA.SetToolTip(textBoxSearch_KEA, "Введите часть значения для поиска");

            // comboBoxStore_KEA
            comboBoxStore_KEA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStore_KEA.Location = new Point(237, 11);
            comboBoxStore_KEA.Name = "comboBoxStore_KEA";
            comboBoxStore_KEA.Size = new Size(200, 36);
            comboBoxStore_KEA.TabIndex = 1;
            toolTipMain_KEA.SetToolTip(comboBoxStore_KEA, "Выберите магазин");

            // comboBoxSort_KEA
            comboBoxSort_KEA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort_KEA.Items.AddRange(new object[] { "Порядок в файле", "Магазин А–Я", "Сначала дешевле", "Сначала дороже", "Поставщик А–Я" });
            comboBoxSort_KEA.Location = new Point(443, 11);
            comboBoxSort_KEA.Name = "comboBoxSort_KEA";
            comboBoxSort_KEA.Size = new Size(200, 36);
            comboBoxSort_KEA.TabIndex = 2;
            toolTipMain_KEA.SetToolTip(comboBoxSort_KEA, "Порядок строк");

            // chartArea1
            chartArea1.Name = "areaStores_KEA";
            chartArea1.AxisX.IsReversed = true;
            chartArea1.AxisX.IsMarginVisible = false;
            chartArea1.AxisX.Minimum = 0.5;
            chartArea1.AxisX.Interval = 1;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.ScaleView.SmallScrollSize = 1;
            chartArea1.AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll;
            chartArea1.AxisX.LabelStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chartArea1.AxisY.Minimum = 0;
            chartArea1.AxisY.Enabled = AxisEnabled.False;
            chartStores_KEA.ChartAreas.Add(chartArea1);

            // series1
            series1.Name = "seriesStores_KEA";
            series1.ChartArea = "areaStores_KEA";
            series1.ChartType = SeriesChartType.Bar;
            series1.Color = Color.HotPink;
            series1.IsXValueIndexed = true;
            series1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            series1.LabelForeColor = Color.Black;
            series1.SmartLabelStyle.Enabled = true;
            series1.SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.Yes;
            series1.SmartLabelStyle.IsMarkerOverlappingAllowed = false;
            series1.SmartLabelStyle.CalloutStyle = LabelCalloutStyle.None;
            chartStores_KEA.Series.Add(series1);

            // title1
            title1.Name = "titleEmpty_KEA";
            title1.Text = "Нет поставок для отображения";
            title1.Visible = false;
            chartStores_KEA.Titles.Add(title1);

            chartStores_KEA.BackColor = Color.White;
            chartStores_KEA.Dock = DockStyle.Fill;
            chartStores_KEA.Location = new Point(0, 32);
            chartStores_KEA.Name = "chartStores_KEA";
            chartStores_KEA.Size = new Size(1140, 223);
            chartStores_KEA.TabIndex = 0;
            toolTipMain_KEA.SetToolTip(chartStores_KEA, "Сумма видимых поставок по каждому магазину");

            // tableLayoutPanelCommands_KEA
            tableLayoutPanelCommands_KEA.AutoSize = true;
            tableLayoutPanelCommands_KEA.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanelCommands_KEA.BackColor = Color.MistyRose;
            tableLayoutPanelCommands_KEA.ColumnCount = 2;
            tableLayoutPanelCommands_KEA.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanelCommands_KEA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelCommands_KEA.Controls.Add(menuStripMain_KEA, 0, 0);
            tableLayoutPanelCommands_KEA.Controls.Add(toolStripMain_KEA, 1, 0);
            tableLayoutPanelCommands_KEA.Dock = DockStyle.Top;
            tableLayoutPanelCommands_KEA.Location = new Point(0, 0);
            tableLayoutPanelCommands_KEA.Name = "tableLayoutPanelCommands_KEA";
            tableLayoutPanelCommands_KEA.RowCount = 1;
            tableLayoutPanelCommands_KEA.RowStyles.Add(new RowStyle());
            tableLayoutPanelCommands_KEA.Size = new Size(1140, 48);
            tableLayoutPanelCommands_KEA.TabIndex = 3;

            // menuStripMain_KEA
            menuStripMain_KEA.BackColor = Color.MistyRose;
            menuStripMain_KEA.Dock = DockStyle.Fill;
            menuStripMain_KEA.ImageScalingSize = new Size(20, 20);
            menuStripMain_KEA.Items.AddRange(new ToolStripItem[] { menuItemFile_KEA });
            menuStripMain_KEA.Location = new Point(0, 0);
            menuStripMain_KEA.Name = "menuStripMain_KEA";
            menuStripMain_KEA.Size = new Size(77, 48);
            menuStripMain_KEA.TabIndex = 4;

            // menuItemFile_KEA
            menuItemFile_KEA.DropDownItems.AddRange(new ToolStripItem[] { menuItemNew_KEA, menuItemSaveAs_KEA, menuItemExit_KEA });
            menuItemFile_KEA.Name = "menuItemFile_KEA";
            menuItemFile_KEA.Size = new Size(69, 44);
            menuItemFile_KEA.Text = "Файл";

            // menuItemNew_KEA
            menuItemNew_KEA.Name = "menuItemNew_KEA";
            menuItemNew_KEA.ShortcutKeys = Keys.Control | Keys.N;
            menuItemNew_KEA.Size = new Size(354, 34);
            menuItemNew_KEA.Text = "Создать";
            menuItemNew_KEA.ToolTipText = "Начать пустой журнал";
            menuItemNew_KEA.Click += menuItemNew_KEA_Click;

            // menuItemSaveAs_KEA
            menuItemSaveAs_KEA.Name = "menuItemSaveAs_KEA";
            menuItemSaveAs_KEA.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            menuItemSaveAs_KEA.Size = new Size(354, 34);
            menuItemSaveAs_KEA.Text = "Сохранить как…";
            menuItemSaveAs_KEA.ToolTipText = "Выбрать новый файл";
            menuItemSaveAs_KEA.Click += menuItemSaveAs_KEA_Click;

            // menuItemExit_KEA
            menuItemExit_KEA.Name = "menuItemExit_KEA";
            menuItemExit_KEA.Size = new Size(354, 34);
            menuItemExit_KEA.Text = "Выход";
            menuItemExit_KEA.ToolTipText = "Закрыть программу";
            menuItemExit_KEA.Click += menuItemExit_KEA_Click;

            // toolStripMain_KEA
            toolStripMain_KEA.BackColor = Color.MistyRose;
            toolStripMain_KEA.Dock = DockStyle.Fill;
            toolStripMain_KEA.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain_KEA.ImageScalingSize = new Size(20, 20);
            toolStripMain_KEA.Items.AddRange(new ToolStripItem[]
            {
                toolStripButtonOpen_KEA, toolStripButtonSave_KEA, toolStripButtonAdd_KEA,
                toolStripButtonEdit_KEA, toolStripButtonReset_KEA, menuItemHelp_KEA
            });
            toolStripMain_KEA.Location = new Point(77, 0);
            toolStripMain_KEA.Name = "toolStripMain_KEA";
            toolStripMain_KEA.Padding = new Padding(6, 4, 6, 4);
            toolStripMain_KEA.Size = new Size(1063, 48);
            toolStripMain_KEA.TabIndex = 3;

            // toolStripButtonOpen_KEA
            toolStripButtonOpen_KEA.AutoToolTip = false;
            toolStripButtonOpen_KEA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonOpen_KEA.Name = "toolStripButtonOpen_KEA";
            toolStripButtonOpen_KEA.Padding = new Padding(6, 3, 6, 3);
            toolStripButtonOpen_KEA.Size = new Size(98, 35);
            toolStripButtonOpen_KEA.Text = "Открыть";
            toolStripButtonOpen_KEA.ToolTipText = "Загрузить журнал CSV";
            toolStripButtonOpen_KEA.Click += buttonOpen_KEA_Click;

            // toolStripButtonSave_KEA
            toolStripButtonSave_KEA.AutoToolTip = false;
            toolStripButtonSave_KEA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonSave_KEA.Name = "toolStripButtonSave_KEA";
            toolStripButtonSave_KEA.Padding = new Padding(6, 3, 6, 3);
            toolStripButtonSave_KEA.Size = new Size(114, 35);
            toolStripButtonSave_KEA.Text = "Сохранить";
            toolStripButtonSave_KEA.ToolTipText = "Записать весь журнал в CSV";
            toolStripButtonSave_KEA.Click += buttonSave_KEA_Click;

            // toolStripButtonAdd_KEA
            toolStripButtonAdd_KEA.AutoToolTip = false;
            toolStripButtonAdd_KEA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonAdd_KEA.Name = "toolStripButtonAdd_KEA";
            toolStripButtonAdd_KEA.Padding = new Padding(6, 3, 6, 3);
            toolStripButtonAdd_KEA.Size = new Size(106, 35);
            toolStripButtonAdd_KEA.Text = "Добавить";
            toolStripButtonAdd_KEA.ToolTipText = "Ввести новую поставку";
            toolStripButtonAdd_KEA.Click += buttonAdd_KEA_Click;

            // toolStripButtonEdit_KEA
            toolStripButtonEdit_KEA.AutoToolTip = false;
            toolStripButtonEdit_KEA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonEdit_KEA.Name = "toolStripButtonEdit_KEA";
            toolStripButtonEdit_KEA.Padding = new Padding(6, 3, 6, 3);
            toolStripButtonEdit_KEA.Size = new Size(107, 35);
            toolStripButtonEdit_KEA.Text = "Изменить";
            toolStripButtonEdit_KEA.ToolTipText = "Изменить выделенную поставку";
            toolStripButtonEdit_KEA.Click += buttonEdit_KEA_Click;

            // toolStripButtonReset_KEA
            toolStripButtonReset_KEA.AutoToolTip = false;
            toolStripButtonReset_KEA.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripButtonReset_KEA.Name = "toolStripButtonReset_KEA";
            toolStripButtonReset_KEA.Padding = new Padding(6, 3, 6, 3);
            toolStripButtonReset_KEA.Size = new Size(105, 35);
            toolStripButtonReset_KEA.Text = "Сбросить";
            toolStripButtonReset_KEA.ToolTipText = "Показать все поставки в исходном порядке";
            toolStripButtonReset_KEA.Click += buttonReset_KEA_Click;

            // menuItemHelp_KEA
            menuItemHelp_KEA.Alignment = ToolStripItemAlignment.Right;
            menuItemHelp_KEA.DropDownItems.AddRange(new ToolStripItem[] { menuItemGuide_KEA, menuItemAbout_KEA });
            menuItemHelp_KEA.Name = "menuItemHelp_KEA";
            menuItemHelp_KEA.Size = new Size(97, 40);
            menuItemHelp_KEA.Text = "Справка";
            menuItemHelp_KEA.ToolTipText = "Руководство и сведения о программе";

            // menuItemGuide_KEA
            menuItemGuide_KEA.Name = "menuItemGuide_KEA";
            menuItemGuide_KEA.ShortcutKeys = Keys.F1;
            menuItemGuide_KEA.Size = new Size(251, 34);
            menuItemGuide_KEA.Text = "Руководство";
            menuItemGuide_KEA.ToolTipText = "Как работать с журналом";
            menuItemGuide_KEA.Click += buttonGuide_KEA_Click;

            // menuItemAbout_KEA
            menuItemAbout_KEA.Name = "menuItemAbout_KEA";
            menuItemAbout_KEA.Size = new Size(251, 34);
            menuItemAbout_KEA.Text = "О программе";
            menuItemAbout_KEA.ToolTipText = "Сведения о разработчике";
            menuItemAbout_KEA.Click += menuItemAbout_KEA_Click;

            // flowLayoutPanelFilters_KEA
            flowLayoutPanelFilters_KEA.AutoSize = true;
            flowLayoutPanelFilters_KEA.Controls.Add(textBoxSearch_KEA);
            flowLayoutPanelFilters_KEA.Controls.Add(comboBoxStore_KEA);
            flowLayoutPanelFilters_KEA.Controls.Add(comboBoxSort_KEA);
            flowLayoutPanelFilters_KEA.Dock = DockStyle.Top;
            flowLayoutPanelFilters_KEA.Location = new Point(0, 48);
            flowLayoutPanelFilters_KEA.Name = "flowLayoutPanelFilters_KEA";
            flowLayoutPanelFilters_KEA.Padding = new Padding(8);
            flowLayoutPanelFilters_KEA.Size = new Size(1140, 58);
            flowLayoutPanelFilters_KEA.TabIndex = 2;

            // labelStatistics_KEA
            labelStatistics_KEA.BackColor = Color.FromArgb(255, 228, 235);
            labelStatistics_KEA.Dock = DockStyle.Top;
            labelStatistics_KEA.Location = new Point(0, 106);
            labelStatistics_KEA.Name = "labelStatistics_KEA";
            labelStatistics_KEA.Size = new Size(1140, 44);
            labelStatistics_KEA.TabIndex = 1;
            labelStatistics_KEA.Text = "Поставок  0    •    Сумма  0 ₽    •    Среднее  0 ₽    •    Мин.  0 ₽    •    Макс.  0 ₽";
            labelStatistics_KEA.TextAlign = ContentAlignment.MiddleCenter;

            // splitContainerReport_KEA
            splitContainerReport_KEA.BackColor = Color.Gainsboro;
            splitContainerReport_KEA.Dock = DockStyle.Fill;
            splitContainerReport_KEA.Location = new Point(0, 150);
            splitContainerReport_KEA.Name = "splitContainerReport_KEA";
            splitContainerReport_KEA.Orientation = Orientation.Horizontal;
            splitContainerReport_KEA.Panel1.Controls.Add(dataGridViewDeliveries_KEA);
            splitContainerReport_KEA.Panel1MinSize = 105;
            splitContainerReport_KEA.Panel2.Controls.Add(chartStores_KEA);
            splitContainerReport_KEA.Panel2.Controls.Add(labelChartTitle_KEA);
            splitContainerReport_KEA.Panel2MinSize = 95;
            splitContainerReport_KEA.Size = new Size(1140, 570);
            splitContainerReport_KEA.SplitterDistance = 250;
            splitContainerReport_KEA.SplitterWidth = 6;
            splitContainerReport_KEA.IsSplitterFixed = true;
            splitContainerReport_KEA.FixedPanel = FixedPanel.Panel1;
            splitContainerReport_KEA.TabIndex = 0;

            // dataGridViewDeliveries_KEA
            dataGridViewDeliveries_KEA.AllowUserToAddRows = false;
            dataGridViewDeliveries_KEA.AllowUserToDeleteRows = false;
            dataGridViewDeliveries_KEA.BackgroundColor = Color.White;
            dataGridViewDeliveries_KEA.BorderStyle = BorderStyle.None;
            dataGridViewDeliveries_KEA.ColumnHeadersHeight = 38;
            dataGridViewDeliveries_KEA.Columns.AddRange(new DataGridViewColumn[] {
                columnStore_KEA, columnCost_KEA, columnSupplier_KEA, columnOwner_KEA,
                columnStoreId_KEA, columnAddress_KEA, columnPhone_KEA, columnOwnerId_KEA,
                columnOwnerAddress_KEA, columnOwnerPhone_KEA, columnCapital_KEA,
                columnSupplierId_KEA, columnSupplierAddress_KEA, columnSupplierPhone_KEA });
            dataGridViewDeliveries_KEA.Dock = DockStyle.Fill;
            dataGridViewDeliveries_KEA.EnableHeadersVisualStyles = false;
            dataGridViewDeliveries_KEA.Location = new Point(0, 0);
            dataGridViewDeliveries_KEA.MultiSelect = false;
            dataGridViewDeliveries_KEA.Name = "dataGridViewDeliveries_KEA";
            dataGridViewDeliveries_KEA.ReadOnly = true;
            dataGridViewDeliveries_KEA.RowHeadersVisible = false;
            dataGridViewDeliveries_KEA.RowHeadersWidth = 51;
            dataGridViewDeliveries_KEA.RowTemplate.Height = 32;
            dataGridViewDeliveries_KEA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDeliveries_KEA.Size = new Size(1140, 250);
            dataGridViewDeliveries_KEA.TabIndex = 0;

            // columnStore_KEA
            columnStore_KEA.DataPropertyName = "Store";
            columnStore_KEA.HeaderText = "Магазин";
            columnStore_KEA.MinimumWidth = 6;
            columnStore_KEA.Name = "columnStore_KEA";
            columnStore_KEA.ReadOnly = true;
            columnStore_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnStore_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnStore_KEA.Width = 165;

            // columnCost_KEA
            columnCost_KEA.DataPropertyName = "Cost";
            columnCost_KEA.HeaderText = "Стоимость, ₽";
            columnCost_KEA.MinimumWidth = 6;
            columnCost_KEA.Name = "columnCost_KEA";
            columnCost_KEA.ReadOnly = true;
            columnCost_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnCost_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnCost_KEA.Width = 165;

            // columnSupplier_KEA
            columnSupplier_KEA.DataPropertyName = "Supplier";
            columnSupplier_KEA.HeaderText = "ФИО поставщика";
            columnSupplier_KEA.MinimumWidth = 6;
            columnSupplier_KEA.Name = "columnSupplier_KEA";
            columnSupplier_KEA.ReadOnly = true;
            columnSupplier_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnSupplier_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnSupplier_KEA.Width = 245;

            // columnOwner_KEA
            columnOwner_KEA.DataPropertyName = "Owner";
            columnOwner_KEA.HeaderText = "ФИО владельца";
            columnOwner_KEA.MinimumWidth = 6;
            columnOwner_KEA.Name = "columnOwner_KEA";
            columnOwner_KEA.ReadOnly = true;
            columnOwner_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnOwner_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnOwner_KEA.Width = 245;

            // columnStoreId_KEA
            columnStoreId_KEA.DataPropertyName = "StoreId";
            columnStoreId_KEA.HeaderText = "№ магазина";
            columnStoreId_KEA.MinimumWidth = 6;
            columnStoreId_KEA.Name = "columnStoreId_KEA";
            columnStoreId_KEA.ReadOnly = true;
            columnStoreId_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnStoreId_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnStoreId_KEA.Width = 165;

            // columnAddress_KEA
            columnAddress_KEA.DataPropertyName = "Address";
            columnAddress_KEA.HeaderText = "Адрес магазина";
            columnAddress_KEA.MinimumWidth = 6;
            columnAddress_KEA.Name = "columnAddress_KEA";
            columnAddress_KEA.ReadOnly = true;
            columnAddress_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnAddress_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnAddress_KEA.Width = 165;

            // columnPhone_KEA
            columnPhone_KEA.DataPropertyName = "Phone";
            columnPhone_KEA.HeaderText = "Телефон магазина";
            columnPhone_KEA.MinimumWidth = 6;
            columnPhone_KEA.Name = "columnPhone_KEA";
            columnPhone_KEA.ReadOnly = true;
            columnPhone_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnPhone_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnPhone_KEA.Width = 165;

            // columnOwnerId_KEA
            columnOwnerId_KEA.DataPropertyName = "OwnerId";
            columnOwnerId_KEA.HeaderText = "№ владельца";
            columnOwnerId_KEA.MinimumWidth = 6;
            columnOwnerId_KEA.Name = "columnOwnerId_KEA";
            columnOwnerId_KEA.ReadOnly = true;
            columnOwnerId_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnOwnerId_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnOwnerId_KEA.Width = 165;

            // columnOwnerAddress_KEA
            columnOwnerAddress_KEA.DataPropertyName = "OwnerAddress";
            columnOwnerAddress_KEA.HeaderText = "Адрес владельца";
            columnOwnerAddress_KEA.MinimumWidth = 6;
            columnOwnerAddress_KEA.Name = "columnOwnerAddress_KEA";
            columnOwnerAddress_KEA.ReadOnly = true;
            columnOwnerAddress_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnOwnerAddress_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnOwnerAddress_KEA.Width = 165;

            // columnOwnerPhone_KEA
            columnOwnerPhone_KEA.DataPropertyName = "OwnerPhone";
            columnOwnerPhone_KEA.HeaderText = "Телефон владельца";
            columnOwnerPhone_KEA.MinimumWidth = 6;
            columnOwnerPhone_KEA.Name = "columnOwnerPhone_KEA";
            columnOwnerPhone_KEA.ReadOnly = true;
            columnOwnerPhone_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnOwnerPhone_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnOwnerPhone_KEA.Width = 165;

            // columnCapital_KEA
            columnCapital_KEA.DataPropertyName = "Capital";
            columnCapital_KEA.HeaderText = "Капитал, ₽";
            columnCapital_KEA.MinimumWidth = 6;
            columnCapital_KEA.Name = "columnCapital_KEA";
            columnCapital_KEA.ReadOnly = true;
            columnCapital_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnCapital_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnCapital_KEA.Width = 165;

            // columnSupplierId_KEA
            columnSupplierId_KEA.DataPropertyName = "SupplierId";
            columnSupplierId_KEA.HeaderText = "№ поставщика";
            columnSupplierId_KEA.MinimumWidth = 6;
            columnSupplierId_KEA.Name = "columnSupplierId_KEA";
            columnSupplierId_KEA.ReadOnly = true;
            columnSupplierId_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnSupplierId_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnSupplierId_KEA.Width = 165;

            // columnSupplierAddress_KEA
            columnSupplierAddress_KEA.DataPropertyName = "SupplierAddress";
            columnSupplierAddress_KEA.HeaderText = "Адрес поставщика";
            columnSupplierAddress_KEA.MinimumWidth = 6;
            columnSupplierAddress_KEA.Name = "columnSupplierAddress_KEA";
            columnSupplierAddress_KEA.ReadOnly = true;
            columnSupplierAddress_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnSupplierAddress_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnSupplierAddress_KEA.Width = 165;

            // columnSupplierPhone_KEA
            columnSupplierPhone_KEA.DataPropertyName = "SupplierPhone";
            columnSupplierPhone_KEA.HeaderText = "Телефон поставщика";
            columnSupplierPhone_KEA.MinimumWidth = 6;
            columnSupplierPhone_KEA.Name = "columnSupplierPhone_KEA";
            columnSupplierPhone_KEA.ReadOnly = true;
            columnSupplierPhone_KEA.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnSupplierPhone_KEA.ToolTipText = "Двойной щелчок для изменения поставки";
            columnSupplierPhone_KEA.Width = 165;

            // labelChartTitle_KEA
            labelChartTitle_KEA.BackColor = Color.White;
            labelChartTitle_KEA.Dock = DockStyle.Top;
            labelChartTitle_KEA.Location = new Point(0, 0);
            labelChartTitle_KEA.Name = "labelChartTitle_KEA";
            labelChartTitle_KEA.Size = new Size(1140, 32);
            labelChartTitle_KEA.TabIndex = 1;
            labelChartTitle_KEA.Text = "   Стоимость поставок по магазинам, ₽";
            labelChartTitle_KEA.TextAlign = ContentAlignment.MiddleLeft;

            // FormMain_KEA
            BackColor = Color.White;
            ClientSize = new Size(1140, 720);
            Controls.Add(splitContainerReport_KEA);
            Controls.Add(labelStatistics_KEA);
            Controls.Add(flowLayoutPanelFilters_KEA);
            Controls.Add(tableLayoutPanelCommands_KEA);
            Font = new Font("Segoe UI", 10F);
            MainMenuStrip = menuStripMain_KEA;
            MinimumSize = new Size(850, 560);
            Name = "FormMain_KEA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Сеть магазинов";
            ((System.ComponentModel.ISupportInitialize)chartStores_KEA).EndInit();
            tableLayoutPanelCommands_KEA.ResumeLayout(false);
            tableLayoutPanelCommands_KEA.PerformLayout();
            menuStripMain_KEA.ResumeLayout(false);
            menuStripMain_KEA.PerformLayout();
            toolStripMain_KEA.ResumeLayout(false);
            toolStripMain_KEA.PerformLayout();
            flowLayoutPanelFilters_KEA.ResumeLayout(false);
            flowLayoutPanelFilters_KEA.PerformLayout();
            splitContainerReport_KEA.Panel1.ResumeLayout(false);
            splitContainerReport_KEA.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerReport_KEA).EndInit();
            splitContainerReport_KEA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewDeliveries_KEA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private ToolTip toolTipMain_KEA;
        private TableLayoutPanel tableLayoutPanelCommands_KEA;
        private MenuStrip menuStripMain_KEA;
        private ToolStrip toolStripMain_KEA;
        private ToolStripMenuItem menuItemFile_KEA;
        private ToolStripMenuItem menuItemNew_KEA;
        private ToolStripButton toolStripButtonOpen_KEA;
        private ToolStripButton toolStripButtonSave_KEA;
        private ToolStripMenuItem menuItemSaveAs_KEA;
        private ToolStripMenuItem menuItemExit_KEA;
        private ToolStripButton toolStripButtonAdd_KEA;
        private ToolStripButton toolStripButtonEdit_KEA;
        private ToolStripButton toolStripButtonReset_KEA;
        private ToolStripMenuItem menuItemHelp_KEA;
        private ToolStripMenuItem menuItemGuide_KEA;
        private ToolStripMenuItem menuItemAbout_KEA;
        private FlowLayoutPanel flowLayoutPanelFilters_KEA;
        private TextBox textBoxSearch_KEA;
        private ComboBox comboBoxStore_KEA;
        private ComboBox comboBoxSort_KEA;
        private Label labelStatistics_KEA;
        private SplitContainer splitContainerReport_KEA;
        private DataGridView dataGridViewDeliveries_KEA;

        private DataGridViewTextBoxColumn columnStore_KEA;
        private DataGridViewTextBoxColumn columnCost_KEA;
        private DataGridViewTextBoxColumn columnSupplier_KEA;
        private DataGridViewTextBoxColumn columnOwner_KEA;
        private DataGridViewTextBoxColumn columnStoreId_KEA;
        private DataGridViewTextBoxColumn columnAddress_KEA;
        private DataGridViewTextBoxColumn columnPhone_KEA;
        private DataGridViewTextBoxColumn columnOwnerId_KEA;
        private DataGridViewTextBoxColumn columnOwnerAddress_KEA;
        private DataGridViewTextBoxColumn columnOwnerPhone_KEA;
        private DataGridViewTextBoxColumn columnCapital_KEA;
        private DataGridViewTextBoxColumn columnSupplierId_KEA;
        private DataGridViewTextBoxColumn columnSupplierAddress_KEA;
        private DataGridViewTextBoxColumn columnSupplierPhone_KEA;

        private Chart chartStores_KEA;
        private Label labelChartTitle_KEA;
        private ChartArea chartArea1;
        private Series series1;
        private Title title1;
    }
}
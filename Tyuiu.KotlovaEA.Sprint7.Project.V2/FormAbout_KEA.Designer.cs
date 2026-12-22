namespace Tyuiu.KotlovaEA.Sprint7.Project.V2
{
    partial class FormAbout_KEA
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBoxPhoto_KEA;
        private System.Windows.Forms.Label labelInfo_KEA;
        private System.Windows.Forms.Button buttonOk_KEA;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout_KEA));
            pictureBoxPhoto_KEA = new PictureBox();
            labelInfo_KEA = new Label();
            buttonOk_KEA = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxPhoto_KEA).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxPhoto_KEA
            // 
            pictureBoxPhoto_KEA.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxPhoto_KEA.Image = Properties.Resources.mm;
            pictureBoxPhoto_KEA.Location = new Point(27, 21);
            pictureBoxPhoto_KEA.Margin = new Padding(4);
            pictureBoxPhoto_KEA.Name = "pictureBoxPhoto_KEA";
            pictureBoxPhoto_KEA.Size = new Size(326, 245);
            pictureBoxPhoto_KEA.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxPhoto_KEA.TabIndex = 0;
            pictureBoxPhoto_KEA.TabStop = false;
            // 
            // labelInfo_KEA
            // 
            labelInfo_KEA.AutoSize = true;
            labelInfo_KEA.Location = new Point(378, 21);
            labelInfo_KEA.Margin = new Padding(4, 0, 4, 0);
            labelInfo_KEA.Name = "labelInfo_KEA";
            labelInfo_KEA.Size = new Size(395, 200);
            labelInfo_KEA.TabIndex = 1;
            labelInfo_KEA.Text = resources.GetString("labelInfo_KEA.Text");
            // 
            // buttonOk_KEA
            // 
            buttonOk_KEA.DialogResult = DialogResult.OK;
            buttonOk_KEA.Location = new Point(867, 321);
            buttonOk_KEA.Margin = new Padding(4);
            buttonOk_KEA.Name = "buttonOk_KEA";
            buttonOk_KEA.Size = new Size(160, 51);
            buttonOk_KEA.TabIndex = 2;
            buttonOk_KEA.Text = "OK";
            buttonOk_KEA.UseVisualStyleBackColor = true;
            // 
            // FormAbout_KEA
            // 
            AcceptButton = buttonOk_KEA;
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            CancelButton = buttonOk_KEA;
            ClientSize = new Size(1050, 390);
            Controls.Add(pictureBoxPhoto_KEA);
            Controls.Add(labelInfo_KEA);
            Controls.Add(buttonOk_KEA);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout_KEA";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "О программе";
            ((System.ComponentModel.ISupportInitialize)pictureBoxPhoto_KEA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
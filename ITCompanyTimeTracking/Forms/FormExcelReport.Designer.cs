namespace ITCompanyTimeTracking.Forms
{
    partial class FormExcelReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnGenerate = new Button();
            SuspendLayout();
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(20, 20);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(50, 15);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "С даты:";
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(80, 18);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 23);
            dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Location = new Point(20, 60);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(53, 15);
            lblTo.TabIndex = 2;
            lblTo.Text = "По дату:";
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(80, 58);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 23);
            dtpTo.TabIndex = 3;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(20, 100);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(190, 30);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Сформировать Excel";
            btnGenerate.UseVisualStyleBackColor = true;
            // 
            // FormExcelReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(250, 160);
            Controls.Add(btnGenerate);
            Controls.Add(dtpTo);
            Controls.Add(lblTo);
            Controls.Add(dtpFrom);
            Controls.Add(lblFrom);
            Name = "FormExcelReport";
            Text = "Экспорт в Excel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnGenerate;
    }
}
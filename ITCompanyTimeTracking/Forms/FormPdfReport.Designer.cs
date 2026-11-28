namespace ITCompanyTimeTracking.Forms
{
    partial class FormPdfReport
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

            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(20, 20);
            lblFrom.Text = "С даты:";

            dtpFrom.Location = new Point(80, 18);
            dtpFrom.Size = new Size(130, 23);

            lblTo.AutoSize = true;
            lblTo.Location = new Point(20, 60);
            lblTo.Text = "По дату:";

            dtpTo.Location = new Point(80, 58);
            dtpTo.Size = new Size(130, 23);

            btnGenerate.Location = new Point(20, 100);
            btnGenerate.Size = new Size(190, 30);
            btnGenerate.Text = "Сформировать PDF";
            btnGenerate.UseVisualStyleBackColor = true;

            ClientSize = new Size(250, 160);
            Controls.Add(btnGenerate);
            Controls.Add(dtpTo);
            Controls.Add(lblTo);
            Controls.Add(dtpFrom);
            Controls.Add(lblFrom);
            Name = "FormPdfReport";
            Text = "Экспорт в PDF";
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
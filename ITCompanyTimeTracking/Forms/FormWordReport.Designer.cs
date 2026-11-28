namespace ITCompanyTimeTracking.Forms
{
    partial class FormWordReport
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
            btnGenerate = new Button();
            chkEmployees = new CheckBox();
            chkProjects = new CheckBox();
            chkPositions = new CheckBox();
            SuspendLayout();
            // 
            // chkEmployees
            // 
            chkEmployees.AutoSize = true;
            chkEmployees.Location = new Point(20, 20);
            chkEmployees.Name = "chkEmployees";
            chkEmployees.Size = new Size(85, 19);
            chkEmployees.TabIndex = 0;
            chkEmployees.Text = "Сотрудники";
            chkEmployees.UseVisualStyleBackColor = true;
            // 
            // chkProjects
            // 
            chkProjects.AutoSize = true;
            chkProjects.Location = new Point(20, 50);
            chkProjects.Name = "chkProjects";
            chkProjects.Size = new Size(73, 19);
            chkProjects.TabIndex = 1;
            chkProjects.Text = "Проекты";
            chkProjects.UseVisualStyleBackColor = true;
            // 
            // chkPositions
            // 
            chkPositions.AutoSize = true;
            chkPositions.Location = new Point(20, 80);
            chkPositions.Name = "chkPositions";
            chkPositions.Size = new Size(86, 19);
            chkPositions.TabIndex = 2;
            chkPositions.Text = "Должности";
            chkPositions.UseVisualStyleBackColor = true;
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(20, 120);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(150, 30);
            btnGenerate.TabIndex = 3;
            btnGenerate.Text = "Сформировать Word";
            btnGenerate.UseVisualStyleBackColor = true;
            // 
            // FormWordReport
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(250, 180);
            Controls.Add(btnGenerate);
            Controls.Add(chkPositions);
            Controls.Add(chkProjects);
            Controls.Add(chkEmployees);
            Name = "FormWordReport";
            Text = "Экспорт в Word";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGenerate;
        private CheckBox chkEmployees;
        private CheckBox chkProjects;
        private CheckBox chkPositions;
    }
}
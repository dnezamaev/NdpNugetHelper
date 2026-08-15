namespace NdpNugetHelper.WinForms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboBoxRepositoryType = new ComboBox();
            label1 = new Label();
            textBoxRepositoryPath = new TextBox();
            label2 = new Label();
            textBoxPackageId = new TextBox();
            buttonFind = new Button();
            textBoxFoundVersion = new TextBox();
            label3 = new Label();
            comboBoxDesiredFramework = new ComboBox();
            SuspendLayout();
            // 
            // comboBoxRepositoryType
            // 
            comboBoxRepositoryType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxRepositoryType.FormattingEnabled = true;
            comboBoxRepositoryType.Location = new Point(118, 6);
            comboBoxRepositoryType.Name = "comboBoxRepositoryType";
            comboBoxRepositoryType.Size = new Size(121, 23);
            comboBoxRepositoryType.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(63, 15);
            label1.TabIndex = 1;
            label1.Text = "Repository";
            // 
            // textBoxRepositoryPath
            // 
            textBoxRepositoryPath.Location = new Point(267, 6);
            textBoxRepositoryPath.Name = "textBoxRepositoryPath";
            textBoxRepositoryPath.Size = new Size(521, 23);
            textBoxRepositoryPath.TabIndex = 2;
            textBoxRepositoryPath.Text = "\"https://api.nuget.org/v3/index.json\"";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 65);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 3;
            label2.Text = "Package";
            // 
            // textBoxPackageId
            // 
            textBoxPackageId.Location = new Point(118, 62);
            textBoxPackageId.Name = "textBoxPackageId";
            textBoxPackageId.Size = new Size(388, 23);
            textBoxPackageId.TabIndex = 4;
            textBoxPackageId.Text = "NuGet.Protocol";
            // 
            // buttonFind
            // 
            buttonFind.Location = new Point(12, 143);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(75, 23);
            buttonFind.TabIndex = 5;
            buttonFind.Text = "Find";
            buttonFind.UseVisualStyleBackColor = true;
            buttonFind.Click += buttonFind_Click;
            // 
            // textBoxFoundVersion
            // 
            textBoxFoundVersion.Location = new Point(118, 144);
            textBoxFoundVersion.Name = "textBoxFoundVersion";
            textBoxFoundVersion.ReadOnly = true;
            textBoxFoundVersion.Size = new Size(100, 23);
            textBoxFoundVersion.TabIndex = 6;
            textBoxFoundVersion.TextAlign = HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(512, 65);
            label3.Name = "label3";
            label3.Size = new Size(106, 15);
            label3.TabIndex = 8;
            label3.Text = "Desired framework";
            // 
            // comboBoxDesiredFramework
            // 
            comboBoxDesiredFramework.FormattingEnabled = true;
            comboBoxDesiredFramework.Location = new Point(624, 62);
            comboBoxDesiredFramework.Name = "comboBoxDesiredFramework";
            comboBoxDesiredFramework.Size = new Size(164, 23);
            comboBoxDesiredFramework.TabIndex = 9;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 195);
            Controls.Add(comboBoxDesiredFramework);
            Controls.Add(label3);
            Controls.Add(textBoxFoundVersion);
            Controls.Add(buttonFind);
            Controls.Add(textBoxPackageId);
            Controls.Add(label2);
            Controls.Add(textBoxRepositoryPath);
            Controls.Add(label1);
            Controls.Add(comboBoxRepositoryType);
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBoxRepositoryType;
        private Label label1;
        private TextBox textBoxRepositoryPath;
        private Label label2;
        private TextBox textBoxPackageId;
        private Button buttonFind;
        private TextBox textBoxFoundVersion;
        private Label label3;
        private ComboBox comboBoxDesiredFramework;
    }
}

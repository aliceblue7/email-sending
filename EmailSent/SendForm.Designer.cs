namespace EmailSent
{
    partial class SendForm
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
            label1 = new Label();
            label2 = new Label();
            txtSubject = new TextBox();
            txtBody = new TextBox();
            label3 = new Label();
            txtPath = new TextBox();
            label4 = new Label();
            btnSelect = new Button();
            btnSend = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(180, 21);
            label1.Name = "label1";
            label1.Size = new Size(163, 25);
            label1.TabIndex = 0;
            label1.Text = "Відправка листа";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(12, 58);
            label2.Name = "label2";
            label2.Size = new Size(88, 21);
            label2.TabIndex = 0;
            label2.Text = "Тема листа";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(130, 60);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(392, 23);
            txtSubject.TabIndex = 1;
            // 
            // txtBody
            // 
            txtBody.Location = new Point(130, 100);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.Size = new Size(392, 102);
            txtBody.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(12, 97);
            label3.Name = "label3";
            label3.Size = new Size(39, 21);
            label3.TabIndex = 0;
            label3.Text = "Тіло";
            // 
            // txtPath
            // 
            txtPath.Location = new Point(130, 215);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(392, 23);
            txtPath.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(12, 213);
            label4.Name = "label4";
            label4.Size = new Size(112, 21);
            label4.TabIndex = 0;
            label4.Text = "Файл до листа";
            // 
            // btnSelect
            // 
            btnSelect.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnSelect.ForeColor = Color.ForestGreen;
            btnSelect.Location = new Point(12, 161);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(48, 41);
            btnSelect.TabIndex = 7;
            btnSelect.Text = "🗃️";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnSend
            // 
            btnSend.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSend.ForeColor = Color.DarkGreen;
            btnSend.Location = new Point(131, 251);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(80, 41);
            btnSend.TabIndex = 8;
            btnSend.Text = "Надіслати";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.Maroon;
            btnCancel.Location = new Point(263, 251);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 41);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // SendForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(534, 308);
            Controls.Add(btnCancel);
            Controls.Add(btnSend);
            Controls.Add(btnSelect);
            Controls.Add(txtPath);
            Controls.Add(label4);
            Controls.Add(txtBody);
            Controls.Add(label3);
            Controls.Add(txtSubject);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "SendForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtSubject;
        private TextBox txtBody;
        private Label label3;
        private TextBox txtPath;
        private Label label4;
        private Button btnSelect;
        private Button btnSend;
        private Button btnCancel;
    }
}

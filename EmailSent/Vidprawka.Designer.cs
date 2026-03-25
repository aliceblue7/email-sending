namespace EmailSent
{
    partial class Vidprawka
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            dgvName = new DataGridViewTextBoxColumn();
            dgvMail = new DataGridViewTextBoxColumn();
            label1 = new Label();
            button1 = new Button();
            btnSendToAll = new Button();
            label2 = new Label();
            label3 = new Label();
            txtEmail = new TextBox();
            txtName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.BackgroundColor = Color.GhostWhite;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { dgvName, dgvMail });
            dataGridView1.Location = new Point(26, 150);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.Size = new Size(588, 278);
            dataGridView1.TabIndex = 0;
            // 
            // dgvName
            // 
            dgvName.FillWeight = 200F;
            dgvName.HeaderText = "Ім'я";
            dgvName.Name = "dgvName";
            dgvName.ReadOnly = true;
            dgvName.Width = 200;
            // 
            // dgvMail
            // 
            dgvMail.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvMail.HeaderText = "пошта";
            dgvMail.Name = "dgvMail";
            dgvMail.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(26, 33);
            label1.Name = "label1";
            label1.Size = new Size(194, 25);
            label1.TabIndex = 1;
            label1.Text = "Список користувачів";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.MidnightBlue;
            button1.Location = new Point(648, 68);
            button1.Name = "button1";
            button1.Size = new Size(123, 62);
            button1.TabIndex = 2;
            button1.Text = "Додати";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnSendToAll
            // 
            btnSendToAll.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnSendToAll.ForeColor = Color.MidnightBlue;
            btnSendToAll.Location = new Point(648, 148);
            btnSendToAll.Name = "btnSendToAll";
            btnSendToAll.Size = new Size(123, 62);
            btnSendToAll.TabIndex = 3;
            btnSendToAll.Text = "Відправити всім";
            btnSendToAll.UseVisualStyleBackColor = true;
            btnSendToAll.Click += btnSendToAll_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(26, 70);
            label2.Name = "label2";
            label2.Size = new Size(44, 25);
            label2.TabIndex = 5;
            label2.Text = "Ім'я";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(26, 105);
            label3.Name = "label3";
            label3.Size = new Size(70, 25);
            label3.TabIndex = 7;
            label3.Text = "Пошта";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(102, 105);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(512, 23);
            txtEmail.TabIndex = 8;
            // 
            // txtName
            // 
            txtName.Location = new Point(102, 72);
            txtName.Name = "txtName";
            txtName.Size = new Size(512, 23);
            txtName.TabIndex = 9;
            // 
            // Vidprawka
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(800, 450);
            Controls.Add(txtName);
            Controls.Add(txtEmail);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnSendToAll);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Name = "Vidprawka";
            Text = "Vidprawka";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Button button1;
        private Button btnSendToAll;
        private DataGridViewTextBoxColumn dgvName;
        private DataGridViewTextBoxColumn dgvMail;
        private Label label2;
        private Label label3;
        private TextBox txtEmail;
        private TextBox txtName;
    }
}
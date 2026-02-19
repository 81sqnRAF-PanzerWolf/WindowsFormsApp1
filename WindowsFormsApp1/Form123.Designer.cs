namespace WindowsFormsApp1
{
    partial class Form123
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
            this.Сохранить = new System.Windows.Forms.Button();
            this.Назад = new System.Windows.Forms.Button();
            this.Имя = new System.Windows.Forms.Label();
            this.Группа = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Сохранить
            // 
            this.Сохранить.Location = new System.Drawing.Point(58, 208);
            this.Сохранить.Name = "Сохранить";
            this.Сохранить.Size = new System.Drawing.Size(75, 23);
            this.Сохранить.TabIndex = 0;
            this.Сохранить.Text = "Сохранить";
            this.Сохранить.UseVisualStyleBackColor = true;
            this.Сохранить.Click += new System.EventHandler(this.ButtonSaveData_Click);
            // 
            // Назад
            // 
            this.Назад.Location = new System.Drawing.Point(58, 50);
            this.Назад.Name = "Назад";
            this.Назад.Size = new System.Drawing.Size(75, 23);
            this.Назад.TabIndex = 1;
            this.Назад.Text = "Назад";
            this.Назад.UseVisualStyleBackColor = true;
            this.Назад.Click += new System.EventHandler(this.ButtonBack_Click);
            // 
            // Имя
            // 
            this.Имя.AutoSize = true;
            this.Имя.Location = new System.Drawing.Point(55, 106);
            this.Имя.Name = "Имя";
            this.Имя.Size = new System.Drawing.Size(29, 13);
            this.Имя.TabIndex = 2;
            this.Имя.Text = "Имя";
            this.Имя.Click += new System.EventHandler(this.label1_Click);
            // 
            // Группа
            // 
            this.Группа.AutoSize = true;
            this.Группа.Location = new System.Drawing.Point(55, 153);
            this.Группа.Name = "Группа";
            this.Группа.Size = new System.Drawing.Size(42, 13);
            this.Группа.TabIndex = 3;
            this.Группа.Text = "Группа";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(172, 99);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(136, 20);
            this.textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(172, 153);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(136, 20);
            this.textBox2.TabIndex = 5;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(381, 50);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(375, 340);
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Form123
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.Группа);
            this.Controls.Add(this.Имя);
            this.Controls.Add(this.Назад);
            this.Controls.Add(this.Сохранить);
            this.Name = "Form123";
            this.Text = "Form123";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Сохранить;
        private System.Windows.Forms.Button Назад;
        private System.Windows.Forms.Label Имя;
        private System.Windows.Forms.Label Группа;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}
namespace Lab_12
{
    partial class Form1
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
            this.In_Ne = new System.Windows.Forms.TextBox();
            this.In_Ngr = new System.Windows.Forms.TextBox();
            this.In_m = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.In_x_y = new System.Windows.Forms.DataGridView();
            this.X = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Y = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Build = new System.Windows.Forms.Button();
            this.Aprox = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.In_x_y)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // In_Ne
            // 
            this.In_Ne.Location = new System.Drawing.Point(87, 25);
            this.In_Ne.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.In_Ne.Name = "In_Ne";
            this.In_Ne.Size = new System.Drawing.Size(76, 20);
            this.In_Ne.TabIndex = 0;
            // 
            // In_Ngr
            // 
            this.In_Ngr.Location = new System.Drawing.Point(87, 61);
            this.In_Ngr.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.In_Ngr.Name = "In_Ngr";
            this.In_Ngr.Size = new System.Drawing.Size(76, 20);
            this.In_Ngr.TabIndex = 1;
            // 
            // In_m
            // 
            this.In_m.Location = new System.Drawing.Point(105, 102);
            this.In_m.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.In_m.Name = "In_m";
            this.In_m.Size = new System.Drawing.Size(76, 20);
            this.In_m.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Ne";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 66);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(24, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Ngr";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 104);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Степінь поліному";
            // 
            // In_x_y
            // 
            this.In_x_y.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.In_x_y.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.X,
            this.Y});
            this.In_x_y.Location = new System.Drawing.Point(47, 164);
            this.In_x_y.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.In_x_y.Name = "In_x_y";
            this.In_x_y.RowHeadersWidth = 5;
            this.In_x_y.RowTemplate.Height = 24;
            this.In_x_y.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.In_x_y.Size = new System.Drawing.Size(89, 157);
            this.In_x_y.TabIndex = 6;
            this.In_x_y.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // X
            // 
            this.X.HeaderText = "X";
            this.X.MinimumWidth = 6;
            this.X.Name = "X";
            this.X.Width = 40;
            // 
            // Y
            // 
            this.Y.HeaderText = "Y";
            this.Y.MinimumWidth = 6;
            this.Y.Name = "Y";
            this.Y.Width = 40;
            // 
            // Build
            // 
            this.Build.Location = new System.Drawing.Point(18, 337);
            this.Build.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Build.Name = "Build";
            this.Build.Size = new System.Drawing.Size(56, 19);
            this.Build.TabIndex = 7;
            this.Build.Text = "Введи";
            this.Build.UseVisualStyleBackColor = true;
            this.Build.Click += new System.EventHandler(this.Build_Click);
            // 
            // Aprox
            // 
            this.Aprox.Location = new System.Drawing.Point(116, 337);
            this.Aprox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Aprox.Name = "Aprox";
            this.Aprox.Size = new System.Drawing.Size(56, 19);
            this.Aprox.TabIndex = 8;
            this.Aprox.Text = "Aprox";
            this.Aprox.UseVisualStyleBackColor = true;
            this.Aprox.Click += new System.EventHandler(this.Aprox_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(204, -2);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(520, 429);
            this.pictureBox1.TabIndex = 9;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(45, 136);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(20, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Xe";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(85, 136);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(20, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "Ye";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(724, 425);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.Aprox);
            this.Controls.Add(this.Build);
            this.Controls.Add(this.In_x_y);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.In_m);
            this.Controls.Add(this.In_Ngr);
            this.Controls.Add(this.In_Ne);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.In_x_y)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox In_Ne;
        private System.Windows.Forms.TextBox In_Ngr;
        private System.Windows.Forms.TextBox In_m;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView In_x_y;
        private System.Windows.Forms.DataGridViewTextBoxColumn X;
        private System.Windows.Forms.DataGridViewTextBoxColumn Y;
        private System.Windows.Forms.Button Build;
        private System.Windows.Forms.Button Aprox;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}


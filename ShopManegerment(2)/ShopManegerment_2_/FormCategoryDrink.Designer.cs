namespace ShopManegerment_2_.ShopManegerment_2_
{
    partial class FormCategoryDrink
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
            Description = new DataGridViewTextBoxColumn();
            Price = new DataGridViewTextBoxColumn();
            Qty = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            ProductID = new DataGridViewTextBoxColumn();
            dataGridView1 = new DataGridView();
            ExpireDate = new DataGridViewTextBoxColumn();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel2 = new Panel();
            textBox5 = new TextBox();
            label6 = new Label();
            label5 = new Label();
            textBox4 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            dateTimePicker1 = new DateTimePicker();
            textBox1 = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            lblMenu = new Label();
            panel3 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Description
            // 
            Description.HeaderText = "Description";
            Description.MinimumWidth = 800;
            Description.Name = "Description";
            Description.ReadOnly = true;
            Description.Width = 800;
            // 
            // Price
            // 
            Price.Frozen = true;
            Price.HeaderText = "Price";
            Price.MinimumWidth = 200;
            Price.Name = "Price";
            Price.ReadOnly = true;
            Price.Width = 200;
            // 
            // Qty
            // 
            Qty.Frozen = true;
            Qty.HeaderText = "Qty";
            Qty.MinimumWidth = 100;
            Qty.Name = "Qty";
            Qty.ReadOnly = true;
            Qty.Width = 125;
            // 
            // ProductName
            // 
            ProductName.Frozen = true;
            ProductName.HeaderText = "Product Name";
            ProductName.MinimumWidth = 300;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            ProductName.Width = 300;
            // 
            // ProductID
            // 
            ProductID.Frozen = true;
            ProductID.HeaderText = "Product ID";
            ProductID.MinimumWidth = 150;
            ProductID.Name = "ProductID";
            ProductID.ReadOnly = true;
            ProductID.Width = 150;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ProductID, ProductName, Qty, Price, ExpireDate, Description });
            dataGridView1.GridColor = Color.Blue;
            dataGridView1.Location = new Point(-38, 567);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1924, 449);
            dataGridView1.TabIndex = 85;
            // 
            // ExpireDate
            // 
            ExpireDate.HeaderText = "Expire Date";
            ExpireDate.MinimumWidth = 500;
            ExpireDate.Name = "ExpireDate";
            ExpireDate.ReadOnly = true;
            ExpireDate.Width = 500;
            // 
            // button3
            // 
            button3.BackColor = Color.Yellow;
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(1389, 9);
            button3.Name = "button3";
            button3.Size = new Size(157, 56);
            button3.TabIndex = 71;
            button3.Text = "Update";
            button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(1004, 9);
            button2.Name = "button2";
            button2.Size = new Size(157, 56);
            button2.TabIndex = 70;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.LimeGreen;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(583, 10);
            button1.Name = "button1";
            button1.Size = new Size(157, 56);
            button1.TabIndex = 69;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(button3);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(button1);
            panel2.Location = new Point(-45, 493);
            panel2.Name = "panel2";
            panel2.Size = new Size(2015, 75);
            panel2.TabIndex = 84;
            // 
            // textBox5
            // 
            textBox5.BackColor = SystemColors.ControlLight;
            textBox5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox5.Location = new Point(538, 387);
            textBox5.Multiline = true;
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(963, 100);
            textBox5.TabIndex = 83;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(278, 393);
            label6.Name = "label6";
            label6.Size = new Size(196, 41);
            label6.TabIndex = 82;
            label6.Text = "Description :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(277, 338);
            label5.Name = "label5";
            label5.Size = new Size(197, 41);
            label5.TabIndex = 81;
            label5.Text = "Expire Date :";
            // 
            // textBox4
            // 
            textBox4.BackColor = SystemColors.ControlLight;
            textBox4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox4.Location = new Point(538, 282);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(963, 47);
            textBox4.TabIndex = 80;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(277, 288);
            label4.Name = "label4";
            label4.Size = new Size(103, 41);
            label4.TabIndex = 79;
            label4.Text = "Price :";
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.ControlLight;
            textBox3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(538, 223);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(963, 47);
            textBox3.TabIndex = 78;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(277, 229);
            label3.Name = "label3";
            label3.Size = new Size(85, 41);
            label3.TabIndex = 77;
            label3.Text = "Qty :";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ControlLight;
            textBox2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(538, 164);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(963, 47);
            textBox2.TabIndex = 76;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(277, 170);
            label2.Name = "label2";
            label2.Size = new Size(185, 41);
            label2.TabIndex = 75;
            label2.Text = "Product ID :";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarFont = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(538, 350);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(282, 27);
            dateTimePicker1.TabIndex = 74;
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ControlLight;
            textBox1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(538, 108);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(963, 47);
            textBox1.TabIndex = 73;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(277, 114);
            label1.Name = "label1";
            label1.Size = new Size(236, 41);
            label1.TabIndex = 72;
            label1.Text = "Product Name :";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Controls.Add(lblMenu);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1924, 91);
            panel1.TabIndex = 71;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenu.ForeColor = Color.White;
            lblMenu.Location = new Point(12, 9);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(450, 67);
            lblMenu.TabIndex = 40;
            lblMenu.Text = "Category of Drink";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.MenuHighlight;
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 1015);
            panel3.Name = "panel3";
            panel3.Size = new Size(1924, 40);
            panel3.TabIndex = 70;
            // 
            // FormCategoryDrink
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1055);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(textBox5);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBox4);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(panel3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormCategoryDrink";
            Text = "FormCategoryDrink";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn Price;
        private DataGridViewTextBoxColumn Qty;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ExpireDate;
        private Button button3;
        private Button button2;
        private Button button1;
        private Panel panel2;
        private TextBox textBox5;
        private Label label6;
        private Label label5;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox2;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox1;
        private Label label1;
        private Panel panel1;
        private Label lblMenu;
        private Panel panel3;
    }
}
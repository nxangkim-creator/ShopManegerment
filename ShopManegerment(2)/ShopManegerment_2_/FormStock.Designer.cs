namespace ShopManegerment_2_.ShopManegerment_2_
{
    partial class FormStock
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
            comboBox1 = new ComboBox();
            label6 = new Label();
            textBox6 = new TextBox();
            label5 = new Label();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            textBox4 = new TextBox();
            label4 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            panel3 = new Panel();
            lblMenu = new Label();
            textBox1 = new TextBox();
            panel1 = new Panel();
            panel4 = new Panel();
            label7 = new Label();
            textBox3 = new TextBox();
            label8 = new Label();
            textBox8 = new TextBox();
            label9 = new Label();
            dateTimePicker1 = new DateTimePicker();
            StockID = new DataGridViewTextBoxColumn();
            StockName = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            SupplierName = new DataGridViewTextBoxColumn();
            Quantity = new DataGridViewTextBoxColumn();
            CostPrice = new DataGridViewTextBoxColumn();
            SellPrice = new DataGridViewTextBoxColumn();
            StockInDate = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Food", "Drink" });
            comboBox1.Location = new Point(538, 204);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(151, 45);
            comboBox1.TabIndex = 130;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(538, 428);
            label6.Name = "label6";
            label6.Size = new Size(220, 41);
            label6.TabIndex = 125;
            label6.Text = "Stock in Date :";
            // 
            // textBox6
            // 
            textBox6.BackColor = SystemColors.ControlLight;
            textBox6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox6.Location = new Point(412, 358);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(300, 47);
            textBox6.TabIndex = 124;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(248, 364);
            label5.Name = "label5";
            label5.Size = new Size(158, 41);
            label5.TabIndex = 123;
            label5.Text = "Quantity :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(277, 208);
            label3.Name = "label3";
            label3.Size = new Size(163, 41);
            label3.TabIndex = 129;
            label3.Text = "Category :";
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { StockID, StockName, Category, SupplierName, Quantity, CostPrice, SellPrice, StockInDate });
            dataGridView1.GridColor = Color.Blue;
            dataGridView1.Location = new Point(0, 560);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1924, 449);
            dataGridView1.TabIndex = 122;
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
            panel2.TabIndex = 121;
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
            // textBox4
            // 
            textBox4.BackColor = SystemColors.ControlLight;
            textBox4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox4.Location = new Point(538, 255);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(963, 47);
            textBox4.TabIndex = 120;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(277, 261);
            label4.Name = "label4";
            label4.Size = new Size(244, 41);
            label4.TabIndex = 119;
            label4.Text = "Supplier Name :";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ControlLight;
            textBox2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(538, 147);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(963, 47);
            textBox2.TabIndex = 118;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(278, 101);
            label2.Name = "label2";
            label2.Size = new Size(151, 41);
            label2.TabIndex = 117;
            label2.Text = "Stock ID :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(277, 153);
            label1.Name = "label1";
            label1.Size = new Size(202, 41);
            label1.TabIndex = 115;
            label1.Text = "Stock Name :";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.MenuHighlight;
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 1015);
            panel3.Name = "panel3";
            panel3.Size = new Size(1924, 40);
            panel3.TabIndex = 113;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenu.ForeColor = Color.White;
            lblMenu.Location = new Point(12, 9);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(461, 67);
            lblMenu.TabIndex = 40;
            lblMenu.Text = "Manege  of Stocks";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ControlLight;
            textBox1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(538, 95);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(963, 47);
            textBox1.TabIndex = 116;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Controls.Add(lblMenu);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1924, 91);
            panel1.TabIndex = 114;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ActiveCaption;
            panel4.Controls.Add(label7);
            panel4.Location = new Point(0, 309);
            panel4.Name = "panel4";
            panel4.Size = new Size(1924, 43);
            panel4.TabIndex = 131;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(787, -4);
            label7.Name = "label7";
            label7.Size = new Size(350, 46);
            label7.TabIndex = 41;
            label7.Text = "Information of Stock";
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.ControlLight;
            textBox3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(959, 358);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(300, 47);
            textBox3.TabIndex = 133;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(784, 364);
            label8.Name = "label8";
            label8.Size = new Size(173, 41);
            label8.TabIndex = 132;
            label8.Text = "Cost Price :";
            // 
            // textBox8
            // 
            textBox8.BackColor = SystemColors.ControlLight;
            textBox8.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox8.Location = new Point(1502, 358);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(300, 47);
            textBox8.TabIndex = 135;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(1328, 364);
            label9.Name = "label9";
            label9.Size = new Size(162, 41);
            label9.TabIndex = 134;
            label9.Text = "Sell Price :";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateTimePicker1.Location = new Point(842, 422);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(659, 47);
            dateTimePicker1.TabIndex = 136;
            // 
            // StockID
            // 
            StockID.Frozen = true;
            StockID.HeaderText = "Stock ID";
            StockID.MinimumWidth = 100;
            StockID.Name = "StockID";
            StockID.Width = 125;
            // 
            // StockName
            // 
            StockName.HeaderText = "Stock Name";
            StockName.MinimumWidth = 400;
            StockName.Name = "StockName";
            StockName.Width = 400;
            // 
            // Category
            // 
            Category.HeaderText = "Category";
            Category.MinimumWidth = 250;
            Category.Name = "Category";
            Category.Width = 250;
            // 
            // SupplierName
            // 
            SupplierName.HeaderText = "Supplier Name";
            SupplierName.MinimumWidth = 300;
            SupplierName.Name = "SupplierName";
            SupplierName.Width = 300;
            // 
            // Quantity
            // 
            Quantity.HeaderText = "Quantity";
            Quantity.MinimumWidth = 150;
            Quantity.Name = "Quantity";
            Quantity.Width = 150;
            // 
            // CostPrice
            // 
            CostPrice.HeaderText = "Cost Price";
            CostPrice.MinimumWidth = 100;
            CostPrice.Name = "CostPrice";
            CostPrice.Width = 125;
            // 
            // SellPrice
            // 
            SellPrice.HeaderText = "Sell Price";
            SellPrice.MinimumWidth = 100;
            SellPrice.Name = "SellPrice";
            SellPrice.Width = 125;
            // 
            // StockInDate
            // 
            StockInDate.HeaderText = "Stock In Date";
            StockInDate.MinimumWidth = 400;
            StockInDate.Name = "StockInDate";
            StockInDate.Width = 400;
            // 
            // FormStock
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 1055);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox8);
            Controls.Add(label9);
            Controls.Add(textBox3);
            Controls.Add(label8);
            Controls.Add(panel4);
            Controls.Add(comboBox1);
            Controls.Add(label6);
            Controls.Add(textBox6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(textBox4);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel3);
            Controls.Add(textBox1);
            Controls.Add(panel1);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormStock";
            Text = "FormStock";
            WindowState = FormWindowState.Maximized;
            Load += FormStock_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private Label label6;
        private TextBox textBox6;
        private Label label5;
        private Label label3;
        private DataGridView dataGridView1;
        private Panel panel2;
        private Button button3;
        private Button button2;
        private Button button1;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox2;
        private Label label2;
        private Label label1;
        private Panel panel3;
        private Label lblMenu;
        private TextBox textBox1;
        private Panel panel1;
        private Panel panel4;
        private TextBox textBox3;
        private Label label8;
        private TextBox textBox8;
        private Label label9;
        private Label label7;
        private DateTimePicker dateTimePicker1;
        private DataGridViewTextBoxColumn StockID;
        private DataGridViewTextBoxColumn StockName;
        private DataGridViewTextBoxColumn Category;
        private DataGridViewTextBoxColumn SupplierName;
        private DataGridViewTextBoxColumn Quantity;
        private DataGridViewTextBoxColumn CostPrice;
        private DataGridViewTextBoxColumn SellPrice;
        private DataGridViewTextBoxColumn StockInDate;
    }
}
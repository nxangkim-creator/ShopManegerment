using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShopManegerment_2_.ShopManegerment_2_
{
    public partial class FormSupplier : Form
    {
        public FormSupplier()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            SupplierName = new DataGridViewTextBoxColumn();
            SupplierID = new DataGridViewTextBoxColumn();
            ContactPerson = new DataGridViewTextBoxColumn();
            Phone = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            CompanyName = new DataGridViewTextBoxColumn();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel2 = new Panel();
            textBox4 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            textBox2 = new TextBox();
            label2 = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            panel1 = new Panel();
            lblMenu = new Label();
            panel3 = new Panel();
            textBox3 = new TextBox();
            textBox6 = new TextBox();
            label5 = new Label();
            textBox5 = new TextBox();
            label6 = new Label();
            textBox7 = new TextBox();
            label7 = new Label();
            ((ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.Info;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { SupplierName, SupplierID, ContactPerson, Phone, Email, Address, CompanyName });
            dataGridView1.GridColor = Color.Blue;
            dataGridView1.Location = new Point(3, 606);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1924, 449);
            dataGridView1.TabIndex = 85;
            // 
            // SupplierName
            // 
            SupplierName.Frozen = true;
            SupplierName.HeaderText = "Supplier Name";
            SupplierName.MinimumWidth = 250;
            SupplierName.Name = "SupplierName";
            SupplierName.Width = 250;
            // 
            // SupplierID
            // 
            SupplierID.HeaderText = "Supplier ID";
            SupplierID.MinimumWidth = 150;
            SupplierID.Name = "SupplierID";
            SupplierID.Width = 150;
            // 
            // ContactPerson
            // 
            ContactPerson.HeaderText = "Contact Person";
            ContactPerson.MinimumWidth = 200;
            ContactPerson.Name = "ContactPerson";
            ContactPerson.Width = 200;
            // 
            // Phone
            // 
            Phone.HeaderText = "Phone";
            Phone.MinimumWidth = 200;
            Phone.Name = "Phone";
            Phone.Width = 200;
            // 
            // Email
            // 
            Email.HeaderText = "Email";
            Email.MinimumWidth = 300;
            Email.Name = "Email";
            Email.Width = 300;
            // 
            // Address
            // 
            Address.HeaderText = "Address";
            Address.MinimumWidth = 500;
            Address.Name = "Address";
            Address.Width = 500;
            // 
            // CompanyName
            // 
            CompanyName.HeaderText = "Company Name";
            CompanyName.MinimumWidth = 300;
            CompanyName.Name = "CompanyName";
            CompanyName.Width = 300;
            // 
            // button3
            // 
            button3.BackColor = Color.Yellow;
            button3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.Location = new Point(1389, 9);
            button3.Name = "button3";
            button3.Size = new Size(232, 76);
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
            button2.Size = new Size(157, 76);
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
            button1.Size = new Size(157, 75);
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
            panel2.Location = new Point(-45, 515);
            panel2.Name = "panel2";
            panel2.Size = new Size(2015, 104);
            panel2.TabIndex = 84;
            // 
            // textBox4
            // 
            textBox4.BackColor = SystemColors.ControlLight;
            textBox4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox4.Location = new Point(538, 269);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(963, 71);
            textBox4.TabIndex = 80;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(277, 275);
            label4.Name = "label4";
            label4.Size = new Size(196, 65);
            label4.TabIndex = 79;
            label4.Text = "Phone :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(277, 221);
            label3.Name = "label3";
            label3.Size = new Size(394, 65);
            label3.TabIndex = 77;
            label3.Text = "Contact Person :";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ControlLight;
            textBox2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(538, 155);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(963, 71);
            textBox2.TabIndex = 76;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(277, 161);
            label2.Name = "label2";
            label2.Size = new Size(325, 65);
            label2.TabIndex = 75;
            label2.Text = "Supplirer ID :";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ControlLight;
            textBox1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(538, 103);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(963, 71);
            textBox1.TabIndex = 73;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(142, 109);
            label1.Name = "label1";
            label1.Size = new Size(390, 65);
            label1.TabIndex = 72;
            label1.Text = "Supplier Name :";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Highlight;
            panel1.Controls.Add(lblMenu);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1924, 138);
            panel1.TabIndex = 71;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMenu.ForeColor = Color.White;
            lblMenu.Location = new Point(12, 9);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(707, 106);
            lblMenu.TabIndex = 40;
            lblMenu.Text = "Manege  Supplier";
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
            // textBox3
            // 
            textBox3.BackColor = SystemColors.ControlLight;
            textBox3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(538, 215);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(963, 71);
            textBox3.TabIndex = 78;
            // 
            // textBox6
            // 
            textBox6.BackColor = SystemColors.ControlLight;
            textBox6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox6.Location = new Point(538, 329);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(963, 71);
            textBox6.TabIndex = 87;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(277, 335);
            label5.Name = "label5";
            label5.Size = new Size(178, 65);
            label5.TabIndex = 86;
            label5.Text = "Email :";
            // 
            // textBox5
            // 
            textBox5.BackColor = SystemColors.ControlLight;
            textBox5.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox5.Location = new Point(538, 444);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(963, 71);
            textBox5.TabIndex = 89;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(277, 450);
            label6.Name = "label6";
            label6.Size = new Size(415, 65);
            label6.TabIndex = 88;
            label6.Text = "Company Name :";
            // 
            // textBox7
            // 
            textBox7.BackColor = SystemColors.ControlLight;
            textBox7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox7.Location = new Point(538, 376);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(963, 71);
            textBox7.TabIndex = 91;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(277, 395);
            label7.Name = "label7";
            label7.Size = new Size(235, 65);
            label7.TabIndex = 90;
            label7.Text = "Address :";
            // 
            // FormSupplier
            // 
            ClientSize = new Size(1924, 1055);
            Controls.Add(textBox7);
            Controls.Add(label7);
            Controls.Add(textBox5);
            Controls.Add(label6);
            Controls.Add(textBox6);
            Controls.Add(label5);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(textBox4);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Controls.Add(textBox3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormSupplier";
            Text = "FormSupplier";
            WindowState = FormWindowState.Maximized;
            ((ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dataGridView1;
        private Button button3;
        private Button button2;
        private Button button1;
        private Panel panel2;
        private TextBox textBox4;
        private Label label4;
        private Label label3;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox1;
        private Label label1;
        private Panel panel1;
        private Label lblMenu;
        private Panel panel3;
        private TextBox textBox3;
        private TextBox textBox6;
        private TextBox textBox5;
        private Label label6;
        private TextBox textBox7;
        private Label label7;
        private DataGridViewTextBoxColumn SupplierName;
        private DataGridViewTextBoxColumn SupplierID;
        private DataGridViewTextBoxColumn ContactPerson;
        private DataGridViewTextBoxColumn Phone;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn Address;
        private DataGridViewTextBoxColumn CompanyName;
        private Label label5;
    }
}

namespace TestWinFormsApp
{
    partial class Form1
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
            Names = new TextBox();
            Address = new TextBox();
            Telephone = new MaskedTextBox();
            Mobile = new MaskedTextBox();
            Email = new TextBox();
            Country = new ComboBox();
            New = new Button();
            Save = new Button();
            Update = new Button();
            Delete = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            dataGridView1 = new DataGridView();
            ContactID = new DataGridViewTextBoxColumn();
            NameIn = new DataGridViewTextBoxColumn();
            AddressIn = new DataGridViewTextBoxColumn();
            TelephoneIn = new DataGridViewTextBoxColumn();
            MobileIn = new DataGridViewTextBoxColumn();
            EmailIn = new DataGridViewTextBoxColumn();
            CountryIn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Names
            // 
            Names.Location = new Point(150, 55);
            Names.Name = "Names";
            Names.Size = new Size(300, 23);
            Names.TabIndex = 0;
            // 
            // Address
            // 
            Address.Location = new Point(150, 95);
            Address.Name = "Address";
            Address.Size = new Size(300, 23);
            Address.TabIndex = 1;
            // 
            // Telephone
            // 
            Telephone.Location = new Point(150, 135);
            Telephone.Mask = "0000000000";
            Telephone.Name = "Telephone";
            Telephone.Size = new Size(140, 23);
            Telephone.TabIndex = 2;
            // 
            // Mobile
            // 
            Mobile.Location = new Point(370, 135);
            Mobile.Mask = "0000000000";
            Mobile.Name = "Mobile";
            Mobile.Size = new Size(140, 23);
            Mobile.TabIndex = 3;
            // 
            // Email
            // 
            Email.Location = new Point(150, 175);
            Email.Name = "Email";
            Email.Size = new Size(140, 23);
            Email.TabIndex = 4;
            // 
            // Country
            // 
            Country.DropDownStyle = ComboBoxStyle.DropDownList;
            Country.Location = new Point(370, 175);
            Country.Name = "Country";
            Country.Size = new Size(140, 23);
            Country.TabIndex = 5;
            // 
            // New
            // 
            New.Location = new Point(150, 230);
            New.Name = "New";
            New.Size = new Size(90, 30);
            New.TabIndex = 6;
            New.Text = "New";
            New.Click += New_Click;
            // 
            // Save
            // 
            Save.Location = new Point(250, 230);
            Save.Name = "Save";
            Save.Size = new Size(90, 30);
            Save.TabIndex = 7;
            Save.Text = "Save";
            Save.Click += Save_Click;
            // 
            // Update
            // 
            Update.Location = new Point(350, 230);
            Update.Name = "Update";
            Update.Size = new Size(90, 30);
            Update.TabIndex = 8;
            Update.Text = "Update";
            Update.Click += Update_Click;
            // 
            // Delete
            // 
            Delete.Location = new Point(450, 230);
            Delete.Name = "Delete";
            Delete.Size = new Size(90, 30);
            Delete.TabIndex = 9;
            Delete.Text = "Delete";
            Delete.Click += Delete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 60);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 16;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 100);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 15;
            label2.Text = "Address";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 140);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 14;
            label3.Text = "Telephone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(310, 140);
            label4.Name = "label4";
            label4.Size = new Size(44, 15);
            label4.TabIndex = 13;
            label4.Text = "Mobile";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 180);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 12;
            label5.Text = "Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(310, 180);
            label6.Name = "label6";
            label6.Size = new Size(50, 15);
            label6.TabIndex = 11;
            label6.Text = "Country";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label7.Location = new Point(30, 20);
            label7.Name = "label7";
            label7.Size = new Size(165, 21);
            label7.TabIndex = 0;
            label7.Text = "Contact Information";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Window;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ContactID, NameIn, AddressIn, TelephoneIn, MobileIn, EmailIn, CountryIn });
            dataGridView1.Location = new Point(30, 280);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(800, 300);
            dataGridView1.TabIndex = 10;
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            // 
            // ContactID
            // 
            ContactID.HeaderText = "ID";
            ContactID.Name = "ContactID";
            ContactID.ReadOnly = true;
            ContactID.Visible = false;
            // 
            // NameIn
            // 
            NameIn.HeaderText = "Name";
            NameIn.Name = "NameIn";
            NameIn.ReadOnly = true;
            // 
            // AddressIn
            // 
            AddressIn.HeaderText = "Address";
            AddressIn.Name = "AddressIn";
            AddressIn.ReadOnly = true;
            // 
            // TelephoneIn
            // 
            TelephoneIn.HeaderText = "Telephone";
            TelephoneIn.Name = "TelephoneIn";
            TelephoneIn.ReadOnly = true;
            // 
            // MobileIn
            // 
            MobileIn.HeaderText = "Mobile";
            MobileIn.Name = "MobileIn";
            MobileIn.ReadOnly = true;
            // 
            // EmailIn
            // 
            EmailIn.HeaderText = "Email";
            EmailIn.Name = "EmailIn";
            EmailIn.ReadOnly = true;
            // 
            // CountryIn
            // 
            CountryIn.HeaderText = "Country";
            CountryIn.Name = "CountryIn";
            CountryIn.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 620);
            Controls.Add(label7);
            Controls.Add(dataGridView1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(Save);
            Controls.Add(New);
            Controls.Add(Country);
            Controls.Add(Email);
            Controls.Add(Mobile);
            Controls.Add(Telephone);
            Controls.Add(Address);
            Controls.Add(Names);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Contact Information";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Names;
        private TextBox Address;
        private MaskedTextBox Telephone;
        private MaskedTextBox Mobile;
        private TextBox Email;
        private ComboBox Country;
        private Button New;
        private Button Save;
        private Button Update;
        private Button Delete;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ContactID;
        private DataGridViewTextBoxColumn NameIn;
        private DataGridViewTextBoxColumn AddressIn;
        private DataGridViewTextBoxColumn TelephoneIn;
        private DataGridViewTextBoxColumn MobileIn;
        private DataGridViewTextBoxColumn EmailIn;
        private DataGridViewTextBoxColumn CountryIn;
    }
}

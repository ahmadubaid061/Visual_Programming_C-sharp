namespace PatientRegistrationForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.GroupBox = new System.Windows.Forms.GroupBox();
            this.SubmitButton = new System.Windows.Forms.Button();
            this.PhoneField = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.WeightField = new System.Windows.Forms.TextBox();
            this.BodyWeight = new System.Windows.Forms.Label();
            this.BloodGroupField = new System.Windows.Forms.ComboBox();
            this.label15 = new System.Windows.Forms.Label();
            this.KinAddressField = new System.Windows.Forms.TextBox();
            this.KinNameField = new System.Windows.Forms.TextBox();
            this.WorkAddressField = new System.Windows.Forms.TextBox();
            this.HomeAdressField = new System.Windows.Forms.TextBox();
            this.Namefield2 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.DisablilityField = new System.Windows.Forms.ComboBox();
            this.RelationField = new System.Windows.Forms.ComboBox();
            this.GenderField = new System.Windows.Forms.ComboBox();
            this.AgeField = new System.Windows.Forms.TextBox();
            this.NameField1 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ID_column = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Surname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sex = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Age = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Marital_Status = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Blood_Group = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Disability = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Weight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Home_Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Work_Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kin_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kin_Phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kin_Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.GroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.GroupBox);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel1.Location = new System.Drawing.Point(1, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(773, 504);
            this.panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID_column,
            this.FirstName,
            this.Surname,
            this.Sex,
            this.Age,
            this.Marital_Status,
            this.Blood_Group,
            this.Disability,
            this.Weight,
            this.Home_Address,
            this.Work_Address,
            this.Kin_Name,
            this.Kin_Phone,
            this.Kin_Address});
            this.dataGridView1.Location = new System.Drawing.Point(15, 344);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(749, 140);
            this.dataGridView1.TabIndex = 9;
            // 
            // GroupBox
            // 
            this.GroupBox.BackColor = System.Drawing.SystemColors.ControlLight;
            this.GroupBox.Controls.Add(this.SubmitButton);
            this.GroupBox.Controls.Add(this.PhoneField);
            this.GroupBox.Controls.Add(this.label16);
            this.GroupBox.Controls.Add(this.WeightField);
            this.GroupBox.Controls.Add(this.BodyWeight);
            this.GroupBox.Controls.Add(this.BloodGroupField);
            this.GroupBox.Controls.Add(this.label15);
            this.GroupBox.Controls.Add(this.KinAddressField);
            this.GroupBox.Controls.Add(this.KinNameField);
            this.GroupBox.Controls.Add(this.WorkAddressField);
            this.GroupBox.Controls.Add(this.HomeAdressField);
            this.GroupBox.Controls.Add(this.Namefield2);
            this.GroupBox.Controls.Add(this.label14);
            this.GroupBox.Controls.Add(this.label13);
            this.GroupBox.Controls.Add(this.label12);
            this.GroupBox.Controls.Add(this.label11);
            this.GroupBox.Controls.Add(this.label10);
            this.GroupBox.Controls.Add(this.DisablilityField);
            this.GroupBox.Controls.Add(this.RelationField);
            this.GroupBox.Controls.Add(this.GenderField);
            this.GroupBox.Controls.Add(this.AgeField);
            this.GroupBox.Controls.Add(this.NameField1);
            this.GroupBox.Controls.Add(this.label9);
            this.GroupBox.Controls.Add(this.label8);
            this.GroupBox.Controls.Add(this.label7);
            this.GroupBox.Controls.Add(this.label6);
            this.GroupBox.Controls.Add(this.label5);
            this.GroupBox.Font = new System.Drawing.Font("Rockwell Extra Bold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupBox.Location = new System.Drawing.Point(15, 104);
            this.GroupBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GroupBox.Name = "GroupBox";
            this.GroupBox.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GroupBox.Size = new System.Drawing.Size(749, 231);
            this.GroupBox.TabIndex = 8;
            this.GroupBox.TabStop = false;
            this.GroupBox.Text = "Bio Data";
            // 
            // SubmitButton
            // 
            this.SubmitButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.SubmitButton.Location = new System.Drawing.Point(273, 202);
            this.SubmitButton.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.SubmitButton.Name = "SubmitButton";
            this.SubmitButton.Size = new System.Drawing.Size(191, 25);
            this.SubmitButton.TabIndex = 26;
            this.SubmitButton.Text = "SubmitButton";
            this.SubmitButton.UseVisualStyleBackColor = false;
            this.SubmitButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // PhoneField
            // 
            this.PhoneField.Location = new System.Drawing.Point(583, 134);
            this.PhoneField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.PhoneField.Name = "PhoneField";
            this.PhoneField.Size = new System.Drawing.Size(163, 23);
            this.PhoneField.TabIndex = 25;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(463, 138);
            this.label16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(107, 13);
            this.label16.TabIndex = 24;
            this.label16.Text = "Next of Kin Phone";
            // 
            // WeightField
            // 
            this.WeightField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WeightField.Location = new System.Drawing.Point(683, 34);
            this.WeightField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.WeightField.Name = "WeightField";
            this.WeightField.Size = new System.Drawing.Size(59, 23);
            this.WeightField.TabIndex = 23;
            // 
            // BodyWeight
            // 
            this.BodyWeight.AutoSize = true;
            this.BodyWeight.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BodyWeight.Location = new System.Drawing.Point(604, 37);
            this.BodyWeight.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.BodyWeight.Name = "BodyWeight";
            this.BodyWeight.Size = new System.Drawing.Size(78, 13);
            this.BodyWeight.TabIndex = 22;
            this.BodyWeight.Text = "Body Weight";
            // 
            // BloodGroupField
            // 
            this.BloodGroupField.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.BloodGroupField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BloodGroupField.FormattingEnabled = true;
            this.BloodGroupField.Items.AddRange(new object[] {
            "A+",
            "B+",
            "AB+",
            "O+",
            "A-",
            "B-",
            "AB-",
            "O-"});
            this.BloodGroupField.Location = new System.Drawing.Point(517, 34);
            this.BloodGroupField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.BloodGroupField.Name = "BloodGroupField";
            this.BloodGroupField.Size = new System.Drawing.Size(70, 24);
            this.BloodGroupField.TabIndex = 21;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(440, 37);
            this.label15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(76, 13);
            this.label15.TabIndex = 20;
            this.label15.Text = "Blood Group";
            // 
            // KinAddressField
            // 
            this.KinAddressField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KinAddressField.Location = new System.Drawing.Point(393, 167);
            this.KinAddressField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.KinAddressField.Name = "KinAddressField";
            this.KinAddressField.Size = new System.Drawing.Size(353, 23);
            this.KinAddressField.TabIndex = 19;
            // 
            // KinNameField
            // 
            this.KinNameField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KinNameField.Location = new System.Drawing.Point(359, 134);
            this.KinNameField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.KinNameField.Name = "KinNameField";
            this.KinNameField.Size = new System.Drawing.Size(87, 23);
            this.KinNameField.TabIndex = 18;
            // 
            // WorkAddressField
            // 
            this.WorkAddressField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WorkAddressField.Location = new System.Drawing.Point(359, 102);
            this.WorkAddressField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.WorkAddressField.Name = "WorkAddressField";
            this.WorkAddressField.Size = new System.Drawing.Size(388, 23);
            this.WorkAddressField.TabIndex = 17;
            // 
            // HomeAdressField
            // 
            this.HomeAdressField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HomeAdressField.Location = new System.Drawing.Point(359, 71);
            this.HomeAdressField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.HomeAdressField.Name = "HomeAdressField";
            this.HomeAdressField.Size = new System.Drawing.Size(388, 23);
            this.HomeAdressField.TabIndex = 16;
            // 
            // Namefield2
            // 
            this.Namefield2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Namefield2.Location = new System.Drawing.Point(327, 34);
            this.Namefield2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Namefield2.Name = "Namefield2";
            this.Namefield2.Size = new System.Drawing.Size(87, 23);
            this.Namefield2.TabIndex = 15;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(271, 138);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(70, 13);
            this.label14.TabIndex = 14;
            this.label14.Text = "Next of Kin";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(271, 167);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(116, 13);
            this.label13.TabIndex = 13;
            this.label13.Text = "Next of Kin Address";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(271, 102);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(84, 13);
            this.label12.TabIndex = 12;
            this.label12.Text = "Work Address";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(271, 71);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(85, 13);
            this.label11.TabIndex = 11;
            this.label11.Text = "Home Address";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(271, 37);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(54, 13);
            this.label10.TabIndex = 10;
            this.label10.Text = "Surname";
            // 
            // DisablilityField
            // 
            this.DisablilityField.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.DisablilityField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DisablilityField.FormattingEnabled = true;
            this.DisablilityField.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.DisablilityField.Location = new System.Drawing.Point(129, 167);
            this.DisablilityField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.DisablilityField.Name = "DisablilityField";
            this.DisablilityField.Size = new System.Drawing.Size(103, 24);
            this.DisablilityField.TabIndex = 9;
            // 
            // RelationField
            // 
            this.RelationField.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.RelationField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RelationField.FormattingEnabled = true;
            this.RelationField.Items.AddRange(new object[] {
            "Married",
            "Single",
            "Engaged",
            "Promised"});
            this.RelationField.Location = new System.Drawing.Point(129, 131);
            this.RelationField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.RelationField.Name = "RelationField";
            this.RelationField.Size = new System.Drawing.Size(103, 24);
            this.RelationField.TabIndex = 8;
            // 
            // GenderField
            // 
            this.GenderField.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.GenderField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GenderField.FormattingEnabled = true;
            this.GenderField.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.GenderField.Location = new System.Drawing.Point(129, 98);
            this.GenderField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GenderField.Name = "GenderField";
            this.GenderField.Size = new System.Drawing.Size(72, 24);
            this.GenderField.TabIndex = 7;
            // 
            // AgeField
            // 
            this.AgeField.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AgeField.Location = new System.Drawing.Point(129, 66);
            this.AgeField.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.AgeField.Name = "AgeField";
            this.AgeField.Size = new System.Drawing.Size(45, 23);
            this.AgeField.TabIndex = 6;
            // 
            // NameField1
            // 
            this.NameField1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameField1.Location = new System.Drawing.Point(129, 32);
            this.NameField1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.NameField1.Name = "NameField1";
            this.NameField1.Size = new System.Drawing.Size(103, 23);
            this.NameField1.TabIndex = 5;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(19, 174);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(56, 13);
            this.label9.TabIndex = 4;
            this.label9.Text = "Disability";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(19, 138);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(83, 13);
            this.label8.TabIndex = 3;
            this.label8.Text = "Marital Status";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(19, 102);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 13);
            this.label7.TabIndex = 2;
            this.label7.Text = "Sex";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(19, 71);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(28, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "Age";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Black", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(19, 37);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "First Name";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(636, 83);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(58, 20);
            this.button1.TabIndex = 7;
            this.button1.Text = "search";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(546, 83);
            this.textBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(87, 20);
            this.textBox1.TabIndex = 6;
            // 
            // comboBox1
            // 
            this.comboBox1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(458, 82);
            this.comboBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(85, 21);
            this.comboBox1.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.AllowDrop = true;
            this.dateTimePicker1.Location = new System.Drawing.Point(114, 83);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(118, 20);
            this.dateTimePicker1.TabIndex = 4;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(123, 5);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(24, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Exit";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(85, 5);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(29, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Help";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 5);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Administrator";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Wide Latin", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(133, 33);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(531, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Patient Registration Form";
            // 
            // ID_column
            // 
            this.ID_column.HeaderText = "ID";
            this.ID_column.Name = "ID_column";
            // 
            // FirstName
            // 
            this.FirstName.HeaderText = "First Name";
            this.FirstName.MinimumWidth = 8;
            this.FirstName.Name = "FirstName";
            this.FirstName.Width = 75;
            // 
            // Surname
            // 
            this.Surname.HeaderText = "Surname";
            this.Surname.MinimumWidth = 8;
            this.Surname.Name = "Surname";
            this.Surname.Width = 76;
            // 
            // Sex
            // 
            this.Sex.HeaderText = "Sex";
            this.Sex.Items.AddRange(new object[] {
            "Male",
            "Female"});
            this.Sex.MinimumWidth = 8;
            this.Sex.Name = "Sex";
            this.Sex.Width = 76;
            // 
            // Age
            // 
            this.Age.HeaderText = "Age";
            this.Age.MinimumWidth = 8;
            this.Age.Name = "Age";
            this.Age.Width = 76;
            // 
            // Marital_Status
            // 
            this.Marital_Status.HeaderText = "Marital Status";
            this.Marital_Status.Items.AddRange(new object[] {
            "Married",
            "Single",
            "Engaged",
            "Promised"});
            this.Marital_Status.MinimumWidth = 8;
            this.Marital_Status.Name = "Marital_Status";
            this.Marital_Status.Width = 75;
            // 
            // Blood_Group
            // 
            this.Blood_Group.HeaderText = "Blood Group";
            this.Blood_Group.Items.AddRange(new object[] {
            "A+",
            "B+",
            "AB+",
            "O+",
            "A-",
            "B-",
            "AB-",
            "O-"});
            this.Blood_Group.MinimumWidth = 8;
            this.Blood_Group.Name = "Blood_Group";
            this.Blood_Group.Width = 76;
            // 
            // Disability
            // 
            this.Disability.HeaderText = "Disablity";
            this.Disability.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.Disability.MinimumWidth = 8;
            this.Disability.Name = "Disability";
            this.Disability.Width = 76;
            // 
            // Weight
            // 
            this.Weight.HeaderText = "Body Weight";
            this.Weight.MinimumWidth = 8;
            this.Weight.Name = "Weight";
            this.Weight.Width = 75;
            // 
            // Home_Address
            // 
            this.Home_Address.HeaderText = "Home Address";
            this.Home_Address.MinimumWidth = 8;
            this.Home_Address.Name = "Home_Address";
            this.Home_Address.Width = 76;
            // 
            // Work_Address
            // 
            this.Work_Address.HeaderText = "Work Address";
            this.Work_Address.MinimumWidth = 8;
            this.Work_Address.Name = "Work_Address";
            this.Work_Address.Width = 76;
            // 
            // Kin_Name
            // 
            this.Kin_Name.HeaderText = "Next of Kin";
            this.Kin_Name.MinimumWidth = 8;
            this.Kin_Name.Name = "Kin_Name";
            this.Kin_Name.Width = 76;
            // 
            // Kin_Phone
            // 
            this.Kin_Phone.HeaderText = "Next of Kin Phone";
            this.Kin_Phone.MinimumWidth = 8;
            this.Kin_Phone.Name = "Kin_Phone";
            this.Kin_Phone.Width = 75;
            // 
            // Kin_Address
            // 
            this.Kin_Address.HeaderText = "Next of Kin Address";
            this.Kin_Address.MinimumWidth = 8;
            this.Kin_Address.Name = "Kin_Address";
            this.Kin_Address.Width = 76;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(774, 456);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.GroupBox.ResumeLayout(false);
            this.GroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.GroupBox GroupBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox GenderField;
        private System.Windows.Forms.TextBox AgeField;
        private System.Windows.Forms.TextBox NameField1;
        private System.Windows.Forms.ComboBox DisablilityField;
        private System.Windows.Forms.ComboBox RelationField;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox BloodGroupField;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox KinAddressField;
        private System.Windows.Forms.TextBox KinNameField;
        private System.Windows.Forms.TextBox WorkAddressField;
        private System.Windows.Forms.TextBox HomeAdressField;
        private System.Windows.Forms.TextBox Namefield2;
        private System.Windows.Forms.TextBox WeightField;
        private System.Windows.Forms.Label BodyWeight;
        private System.Windows.Forms.TextBox PhoneField;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button SubmitButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID_column;
        private System.Windows.Forms.DataGridViewTextBoxColumn FirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Surname;
        private System.Windows.Forms.DataGridViewComboBoxColumn Sex;
        private System.Windows.Forms.DataGridViewTextBoxColumn Age;
        private System.Windows.Forms.DataGridViewComboBoxColumn Marital_Status;
        private System.Windows.Forms.DataGridViewComboBoxColumn Blood_Group;
        private System.Windows.Forms.DataGridViewComboBoxColumn Disability;
        private System.Windows.Forms.DataGridViewTextBoxColumn Weight;
        private System.Windows.Forms.DataGridViewTextBoxColumn Home_Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn Work_Address;
        private System.Windows.Forms.DataGridViewTextBoxColumn Kin_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Kin_Phone;
        private System.Windows.Forms.DataGridViewTextBoxColumn Kin_Address;
    }
}


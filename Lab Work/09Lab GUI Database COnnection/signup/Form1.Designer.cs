namespace signup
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.fnamefield = new System.Windows.Forms.TextBox();
            this.lnamefield = new System.Windows.Forms.TextBox();
            this.emailfield = new System.Windows.Forms.TextBox();
            this.passwordfield = new System.Windows.Forms.TextBox();
            this.confirmfield = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.btnsubmit = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.Controls.Add(this.btnsubmit);
            this.panel1.Controls.Add(this.checkBox1);
            this.panel1.Controls.Add(this.confirmfield);
            this.panel1.Controls.Add(this.passwordfield);
            this.panel1.Controls.Add(this.emailfield);
            this.panel1.Controls.Add(this.lnamefield);
            this.panel1.Controls.Add(this.fnamefield);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(27, 23);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(344, 430);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Wide Latin", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(96, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(156, 52);
            this.label1.TabIndex = 0;
            this.label1.Text = "Sign up";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "FirstName:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(187, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "LastName:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(44, 155);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "Email";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(44, 213);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 23);
            this.label5.TabIndex = 4;
            this.label5.Text = "Password";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(44, 278);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 23);
            this.label6.TabIndex = 5;
            this.label6.Text = "Confirm Password";
            this.label6.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // fnamefield
            // 
            this.fnamefield.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fnamefield.Location = new System.Drawing.Point(48, 111);
            this.fnamefield.Name = "fnamefield";
            this.fnamefield.Size = new System.Drawing.Size(117, 20);
            this.fnamefield.TabIndex = 6;
            // 
            // lnamefield
            // 
            this.lnamefield.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lnamefield.Location = new System.Drawing.Point(191, 111);
            this.lnamefield.Name = "lnamefield";
            this.lnamefield.Size = new System.Drawing.Size(117, 20);
            this.lnamefield.TabIndex = 7;
            this.lnamefield.TextChanged += new System.EventHandler(this.lnamefield_TextChanged);
            // 
            // emailfield
            // 
            this.emailfield.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.emailfield.Location = new System.Drawing.Point(48, 181);
            this.emailfield.Name = "emailfield";
            this.emailfield.Size = new System.Drawing.Size(260, 20);
            this.emailfield.TabIndex = 8;
            // 
            // passwordfield
            // 
            this.passwordfield.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passwordfield.Location = new System.Drawing.Point(48, 239);
            this.passwordfield.Name = "passwordfield";
            this.passwordfield.Size = new System.Drawing.Size(260, 20);
            this.passwordfield.TabIndex = 9;
            // 
            // confirmfield
            // 
            this.confirmfield.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.confirmfield.Location = new System.Drawing.Point(48, 304);
            this.confirmfield.Name = "confirmfield";
            this.confirmfield.Size = new System.Drawing.Size(260, 20);
            this.confirmfield.TabIndex = 10;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.checkBox1.Location = new System.Drawing.Point(48, 331);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(175, 17);
            this.checkBox1.TabIndex = 11;
            this.checkBox1.Text = "I Accept the Terms and Privacy";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // btnsubmit
            // 
            this.btnsubmit.BackColor = System.Drawing.Color.ForestGreen;
            this.btnsubmit.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsubmit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnsubmit.Location = new System.Drawing.Point(48, 354);
            this.btnsubmit.Name = "btnsubmit";
            this.btnsubmit.Size = new System.Drawing.Size(260, 42);
            this.btnsubmit.TabIndex = 12;
            this.btnsubmit.Text = "Register Now";
            this.btnsubmit.UseVisualStyleBackColor = false;
            this.btnsubmit.Click += new System.EventHandler(this.btnsubmit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(403, 492);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox confirmfield;
        private System.Windows.Forms.TextBox passwordfield;
        private System.Windows.Forms.TextBox emailfield;
        private System.Windows.Forms.TextBox lnamefield;
        private System.Windows.Forms.TextBox fnamefield;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnsubmit;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}


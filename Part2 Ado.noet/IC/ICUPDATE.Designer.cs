namespace Part2_Ado.noet
{
    partial class ICUPDATE
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.IC_ID = new System.Windows.Forms.TextBox();
            this.ICName = new System.Windows.Forms.TextBox();
            this.Type = new System.Windows.Forms.TextBox();
            this.Tech = new System.Windows.Forms.TextBox();
            this.Price = new System.Windows.Forms.TextBox();
            this.Min_Voltage = new System.Windows.Forms.TextBox();
            this.Max_Voltage = new System.Windows.Forms.TextBox();
            this.Max_Clock = new System.Windows.Forms.TextBox();
            this.Datasheet = new System.Windows.Forms.TextBox();
            this.Quantity = new System.Windows.Forms.TextBox();
            this.Max_Temp = new System.Windows.Forms.TextBox();
            this.Manfacturer_Id_combo = new System.Windows.Forms.ComboBox();
            this.Package_Id_combo = new System.Windows.Forms.ComboBox();
            this.Submit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.IC_ID.Location = new System.Drawing.Point(12, 21);
            this.IC_ID.Name = "IC_ID";
            this.IC_ID.Size = new System.Drawing.Size(159, 20);
            this.IC_ID.TabIndex = 0;
            this.IC_ID.ReadOnly = true;

            this.ICName.Location = new System.Drawing.Point(12, 61);
            this.ICName.Name = "ICName";
            this.ICName.Size = new System.Drawing.Size(159, 20);
            this.ICName.TabIndex = 2;

            this.Type.Location = new System.Drawing.Point(12, 103);
            this.Type.Name = "Type";
            this.Type.Size = new System.Drawing.Size(159, 20);
            this.Type.TabIndex = 3;

            this.Tech.Location = new System.Drawing.Point(12, 148);
            this.Tech.Name = "Tech";
            this.Tech.Size = new System.Drawing.Size(159, 20);
            this.Tech.TabIndex = 7;

            this.Price.Location = new System.Drawing.Point(189, 21);
            this.Price.Name = "Price";
            this.Price.Size = new System.Drawing.Size(159, 20);
            this.Price.TabIndex = 9;

            this.Min_Voltage.Location = new System.Drawing.Point(189, 103);
            this.Min_Voltage.Name = "Min_Voltage";
            this.Min_Voltage.Size = new System.Drawing.Size(159, 20);
            this.Min_Voltage.TabIndex = 12;

            this.Max_Voltage.Location = new System.Drawing.Point(189, 148);
            this.Max_Voltage.Name = "Max_Voltage";
            this.Max_Voltage.Size = new System.Drawing.Size(159, 20);
            this.Max_Voltage.TabIndex = 13;

            this.Max_Clock.Location = new System.Drawing.Point(369, 21);
            this.Max_Clock.Name = "Max_Clock";
            this.Max_Clock.Size = new System.Drawing.Size(159, 20);
            this.Max_Clock.TabIndex = 14;

            this.Datasheet.Location = new System.Drawing.Point(189, 64);
            this.Datasheet.Name = "Datasheet";
            this.Datasheet.Size = new System.Drawing.Size(159, 20);
            this.Datasheet.TabIndex = 15;

            this.Quantity.Location = new System.Drawing.Point(369, 64);
            this.Quantity.Name = "Quantity";
            this.Quantity.Size = new System.Drawing.Size(159, 20);
            this.Quantity.TabIndex = 16;

            this.Max_Temp.Location = new System.Drawing.Point(369, 103);
            this.Max_Temp.Name = "Max_Temp";
            this.Max_Temp.Size = new System.Drawing.Size(159, 20);
            this.Max_Temp.TabIndex = 27;

            this.Manfacturer_Id_combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Manfacturer_Id_combo.Location = new System.Drawing.Point(369, 147);
            this.Manfacturer_Id_combo.Name = "Manfacturer_Id_combo";
            this.Manfacturer_Id_combo.Size = new System.Drawing.Size(82, 21);
            this.Manfacturer_Id_combo.TabIndex = 17;

            this.Package_Id_combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Package_Id_combo.Location = new System.Drawing.Point(457, 147);
            this.Package_Id_combo.Name = "Package_Id_combo";
            this.Package_Id_combo.Size = new System.Drawing.Size(71, 21);
            this.Package_Id_combo.TabIndex = 18;

            this.Submit.BackColor = System.Drawing.Color.Green;
            this.Submit.ForeColor = System.Drawing.Color.White;
            this.Submit.Location = new System.Drawing.Point(502, 197);
            this.Submit.Name = "Submit";
            this.Submit.Size = new System.Drawing.Size(112, 34);
            this.Submit.TabIndex = 29;
            this.Submit.Text = "Update";
            this.Submit.UseVisualStyleBackColor = false;
            this.Submit.Click += new System.EventHandler(this.Submit_Click);

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.Text = "IC_ID";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.Text = "Name";

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.Text = "Type";

            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 132);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 13);
            this.label4.Text = "Technology";

            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(186, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 13);
            this.label5.Text = "Price";

            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(186, 87);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(66, 13);
            this.label7.Text = "Min_Voltage";

            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(186, 132);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(69, 13);
            this.label8.Text = "Max_Voltage";

            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(366, 5);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(60, 13);
            this.label9.Text = "Max_Clock";

            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(186, 48);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 13);
            this.label10.Text = "Datasheet";

            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(366, 48);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(46, 13);
            this.label11.Text = "Quantity";

            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(366, 132);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(79, 13);
            this.label12.Text = "Manfacturer_Id";

            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(457, 132);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(61, 13);
            this.label13.Text = "PackageID";

            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(366, 87);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(60, 13);
            this.label14.Text = "Max_Temp";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 240);
            this.Controls.Add(this.Submit);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.Max_Temp);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Package_Id_combo);
            this.Controls.Add(this.Manfacturer_Id_combo);
            this.Controls.Add(this.Quantity);
            this.Controls.Add(this.Datasheet);
            this.Controls.Add(this.Max_Clock);
            this.Controls.Add(this.Max_Voltage);
            this.Controls.Add(this.Min_Voltage);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.Price);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.Tech);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Type);
            this.Controls.Add(this.ICName);
            this.Controls.Add(this.IC_ID);
            this.Name = "ICUPDATE";
            this.Text = "Update IC";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox IC_ID;
        private System.Windows.Forms.TextBox ICName;
        private System.Windows.Forms.TextBox Type;
        private System.Windows.Forms.TextBox Tech;
        private System.Windows.Forms.TextBox Price;
        private System.Windows.Forms.TextBox Min_Voltage;
        private System.Windows.Forms.TextBox Max_Voltage;
        private System.Windows.Forms.TextBox Max_Clock;
        private System.Windows.Forms.TextBox Datasheet;
        private System.Windows.Forms.TextBox Quantity;
        private System.Windows.Forms.TextBox Max_Temp;
        private System.Windows.Forms.ComboBox Manfacturer_Id_combo;
        private System.Windows.Forms.ComboBox Package_Id_combo;
        private System.Windows.Forms.Button Submit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
    }
}
namespace Part2_Ado.noet
{
    partial class ProcessorUpdate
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
            this.Processor_ID = new System.Windows.Forms.TextBox();
            this.ProcessorName = new System.Windows.Forms.TextBox();
            this.Architecture = new System.Windows.Forms.TextBox();
            this.Core_Count = new System.Windows.Forms.TextBox();
            this.Price = new System.Windows.Forms.TextBox();
            this.Base_Clock = new System.Windows.Forms.TextBox();
            this.Min_Voltage = new System.Windows.Forms.TextBox();
            this.Max_Voltage = new System.Windows.Forms.TextBox();
            this.Max_Clock = new System.Windows.Forms.TextBox();
            this.Quantity = new System.Windows.Forms.TextBox();
            this.Max_Temp = new System.Windows.Forms.TextBox();
            this.Lane_Count = new System.Windows.Forms.TextBox();
            this.Manufacturer_Id_combo = new System.Windows.Forms.ComboBox();
            this.Protocol_Id_combo = new System.Windows.Forms.ComboBox();
            this.Submit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.Processor_ID.Location = new System.Drawing.Point(12, 21);
            this.Processor_ID.Name = "Processor_ID";
            this.Processor_ID.Size = new System.Drawing.Size(159, 20);
            this.Processor_ID.TabIndex = 0;
            this.Processor_ID.ReadOnly = true;

            this.ProcessorName.Location = new System.Drawing.Point(12, 61);
            this.ProcessorName.Name = "ProcessorName";
            this.ProcessorName.Size = new System.Drawing.Size(159, 20);
            this.ProcessorName.TabIndex = 1;

            this.Architecture.Location = new System.Drawing.Point(12, 103);
            this.Architecture.Name = "Architecture";
            this.Architecture.Size = new System.Drawing.Size(159, 20);
            this.Architecture.TabIndex = 2;

            this.Core_Count.Location = new System.Drawing.Point(12, 148);
            this.Core_Count.Name = "Core_Count";
            this.Core_Count.Size = new System.Drawing.Size(159, 20);
            this.Core_Count.TabIndex = 3;

            this.Price.Location = new System.Drawing.Point(189, 21);
            this.Price.Name = "Price";
            this.Price.Size = new System.Drawing.Size(159, 20);
            this.Price.TabIndex = 4;

            this.Base_Clock.Location = new System.Drawing.Point(189, 64);
            this.Base_Clock.Name = "Base_Clock";
            this.Base_Clock.Size = new System.Drawing.Size(159, 20);
            this.Base_Clock.TabIndex = 5;

            this.Min_Voltage.Location = new System.Drawing.Point(189, 103);
            this.Min_Voltage.Name = "Min_Voltage";
            this.Min_Voltage.Size = new System.Drawing.Size(159, 20);
            this.Min_Voltage.TabIndex = 6;

            this.Max_Voltage.Location = new System.Drawing.Point(189, 148);
            this.Max_Voltage.Name = "Max_Voltage";
            this.Max_Voltage.Size = new System.Drawing.Size(159, 20);
            this.Max_Voltage.TabIndex = 7;

            this.Max_Clock.Location = new System.Drawing.Point(369, 21);
            this.Max_Clock.Name = "Max_Clock";
            this.Max_Clock.Size = new System.Drawing.Size(159, 20);
            this.Max_Clock.TabIndex = 8;

            this.Quantity.Location = new System.Drawing.Point(369, 64);
            this.Quantity.Name = "Quantity";
            this.Quantity.Size = new System.Drawing.Size(159, 20);
            this.Quantity.TabIndex = 9;

            this.Max_Temp.Location = new System.Drawing.Point(369, 103);
            this.Max_Temp.Name = "Max_Temp";
            this.Max_Temp.Size = new System.Drawing.Size(82, 20);
            this.Max_Temp.TabIndex = 10;

            this.Lane_Count.Location = new System.Drawing.Point(457, 103);
            this.Lane_Count.Name = "Lane_Count";
            this.Lane_Count.Size = new System.Drawing.Size(71, 20);
            this.Lane_Count.TabIndex = 11;

            this.Manufacturer_Id_combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Manufacturer_Id_combo.Location = new System.Drawing.Point(369, 147);
            this.Manufacturer_Id_combo.Name = "Manufacturer_Id_combo";
            this.Manufacturer_Id_combo.Size = new System.Drawing.Size(82, 21);
            this.Manufacturer_Id_combo.TabIndex = 12;

            this.Protocol_Id_combo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Protocol_Id_combo.Location = new System.Drawing.Point(457, 147);
            this.Protocol_Id_combo.Name = "Protocol_Id_combo";
            this.Protocol_Id_combo.Size = new System.Drawing.Size(71, 21);
            this.Protocol_Id_combo.TabIndex = 13;

            this.Submit.BackColor = System.Drawing.Color.Green;
            this.Submit.ForeColor = System.Drawing.Color.White;
            this.Submit.Location = new System.Drawing.Point(502, 197);
            this.Submit.Name = "Submit";
            this.Submit.Size = new System.Drawing.Size(112, 34);
            this.Submit.TabIndex = 14;
            this.Submit.Text = "Update";
            this.Submit.UseVisualStyleBackColor = false;
            this.Submit.Click += new System.EventHandler(this.Submit_Click);

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.Text = "Processor_ID";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.Text = "Name";

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 13);
            this.label3.Text = "Architecture";

            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 132);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.Text = "Core Count";

            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(186, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 13);
            this.label5.Text = "Price";

            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(186, 48);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(61, 13);
            this.label6.Text = "Base Clock";

            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(186, 87);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 13);
            this.label7.Text = "Min Voltage";

            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(186, 132);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(66, 13);
            this.label8.Text = "Max Voltage";

            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(366, 5);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(57, 13);
            this.label9.Text = "Max Clock";

            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(366, 48);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(46, 13);
            this.label10.Text = "Quantity";

            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(366, 87);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(58, 13);
            this.label11.Text = "Max Temp";

            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(454, 87);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(62, 13);
            this.label12.Text = "Lane Count";

            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(366, 132);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(70, 13);
            this.label13.Text = "Manufacturer";

            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(454, 132);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(46, 13);
            this.label14.Text = "Protocol";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 252);
            this.Controls.Add(this.Submit);
            this.Controls.Add(this.Protocol_Id_combo);
            this.Controls.Add(this.Manufacturer_Id_combo);
            this.Controls.Add(this.Lane_Count);
            this.Controls.Add(this.Max_Temp);
            this.Controls.Add(this.Quantity);
            this.Controls.Add(this.Max_Clock);
            this.Controls.Add(this.Max_Voltage);
            this.Controls.Add(this.Min_Voltage);
            this.Controls.Add(this.Base_Clock);
            this.Controls.Add(this.Price);
            this.Controls.Add(this.Core_Count);
            this.Controls.Add(this.Architecture);
            this.Controls.Add(this.ProcessorName);
            this.Controls.Add(this.Processor_ID);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ProcessorUpdate";
            this.Text = "Update Processor";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox Processor_ID;
        private System.Windows.Forms.TextBox ProcessorName;
        private System.Windows.Forms.TextBox Architecture;
        private System.Windows.Forms.TextBox Core_Count;
        private System.Windows.Forms.TextBox Price;
        private System.Windows.Forms.TextBox Base_Clock;
        private System.Windows.Forms.TextBox Min_Voltage;
        private System.Windows.Forms.TextBox Max_Voltage;
        private System.Windows.Forms.TextBox Max_Clock;
        private System.Windows.Forms.TextBox Quantity;
        private System.Windows.Forms.TextBox Max_Temp;
        private System.Windows.Forms.TextBox Lane_Count;
        private System.Windows.Forms.ComboBox Manufacturer_Id_combo;
        private System.Windows.Forms.ComboBox Protocol_Id_combo;
        private System.Windows.Forms.Button Submit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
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
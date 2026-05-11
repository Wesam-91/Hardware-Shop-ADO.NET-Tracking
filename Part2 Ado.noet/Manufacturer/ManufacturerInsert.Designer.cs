namespace Part2_Ado.noet
{
    partial class ManufacturerInsert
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
            this.components = new System.ComponentModel.Container();
            this.Manufacturer_ID = new System.Windows.Forms.TextBox();
            this.ManufacturerName = new System.Windows.Forms.TextBox();
            this.Country = new System.Windows.Forms.TextBox();
            this.Address_Text = new System.Windows.Forms.TextBox();
            this.Submit = new System.Windows.Forms.Button();

            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();

            this.SuspendLayout();

            this.Manufacturer_ID.Location = new System.Drawing.Point(130, 30);
            this.Manufacturer_ID.Name = "Manufacturer_ID";
            this.Manufacturer_ID.Size = new System.Drawing.Size(200, 20);
            this.Manufacturer_ID.TabIndex = 0;

            this.ManufacturerName.Location = new System.Drawing.Point(130, 70);
            this.ManufacturerName.Name = "ManufacturerName";
            this.ManufacturerName.Size = new System.Drawing.Size(200, 20);
            this.ManufacturerName.TabIndex = 1;

            this.Country.Location = new System.Drawing.Point(130, 110);
            this.Country.Name = "Country";
            this.Country.Size = new System.Drawing.Size(200, 20);
            this.Country.TabIndex = 2;

            this.Address_Text.Location = new System.Drawing.Point(130, 150);
            this.Address_Text.Name = "Address_Text";
            this.Address_Text.Size = new System.Drawing.Size(200, 20);
            this.Address_Text.TabIndex = 3;

            this.Submit.BackColor = System.Drawing.Color.Green;
            this.Submit.ForeColor = System.Drawing.Color.White;
            this.Submit.Location = new System.Drawing.Point(130, 200);
            this.Submit.Name = "Submit";
            this.Submit.Size = new System.Drawing.Size(200, 35);
            this.Submit.TabIndex = 4;
            this.Submit.Text = "Submit";
            this.Submit.UseVisualStyleBackColor = false;
            this.Submit.Click += new System.EventHandler(this.Submit_Click);

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.Text = "Manufacturer_ID";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 73);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.Text = "Name";

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.Text = "Country";

            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 153);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.Text = "Address";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 270);
            this.Controls.Add(this.Submit);
            this.Controls.Add(this.Address_Text);
            this.Controls.Add(this.Country);
            this.Controls.Add(this.ManufacturerName);
            this.Controls.Add(this.Manufacturer_ID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "ManufacturerInsert";
            this.Text = "ManufacturerInsert";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox Manufacturer_ID;
        private System.Windows.Forms.TextBox ManufacturerName;
        private System.Windows.Forms.TextBox Country;
        private System.Windows.Forms.TextBox Address_Text;
        private System.Windows.Forms.Button Submit;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}
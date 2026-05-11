namespace Part2_Ado.noet
{
    partial class HomePage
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
            this.IC = new System.Windows.Forms.Button();
            this.COMPONENT = new System.Windows.Forms.Button();
            this.PROCESSOR = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.Manufacturer = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.ICsBtn = new System.Windows.Forms.Button();
            this.ProcessorsBtn = new System.Windows.Forms.Button();
            this.ComponentBtn = new System.Windows.Forms.Button();
            this.ManufacturerBtn = new System.Windows.Forms.Button();
            this.HomePageBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // IC
            // 
            this.IC.Dock = System.Windows.Forms.DockStyle.Left;
            this.IC.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IC.Location = new System.Drawing.Point(238, 263);
            this.IC.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.IC.Name = "IC";
            this.IC.Size = new System.Drawing.Size(227, 251);
            this.IC.TabIndex = 3;
            this.IC.Text = "IC";
            this.IC.UseVisualStyleBackColor = true;
            this.IC.Click += new System.EventHandler(this.IC_Click);
            // 
            // COMPONENT
            // 
            this.COMPONENT.Dock = System.Windows.Forms.DockStyle.Left;
            this.COMPONENT.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.COMPONENT.Location = new System.Drawing.Point(238, 4);
            this.COMPONENT.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.COMPONENT.Name = "COMPONENT";
            this.COMPONENT.Size = new System.Drawing.Size(227, 251);
            this.COMPONENT.TabIndex = 1;
            this.COMPONENT.Text = "COMPONENT";
            this.COMPONENT.UseVisualStyleBackColor = true;
            this.COMPONENT.Click += new System.EventHandler(this.Component_Click);
            // 
            // PROCESSOR
            // 
            this.PROCESSOR.Dock = System.Windows.Forms.DockStyle.Left;
            this.PROCESSOR.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PROCESSOR.Location = new System.Drawing.Point(4, 263);
            this.PROCESSOR.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.PROCESSOR.Name = "PROCESSOR";
            this.PROCESSOR.Size = new System.Drawing.Size(226, 251);
            this.PROCESSOR.TabIndex = 2;
            this.PROCESSOR.Text = "PROCESSOR";
            this.PROCESSOR.UseVisualStyleBackColor = true;
            this.PROCESSOR.Click += new System.EventHandler(this.Proc_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.tableLayoutPanel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1391, 783);
            this.panel1.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.IC, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.PROCESSOR, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.Manufacturer, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.COMPONENT, 1, 0);
            this.tableLayoutPanel1.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(509, 121);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.Size = new System.Drawing.Size(469, 519);
            this.tableLayoutPanel1.TabIndex = 0;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // Manufacturer
            // 
            this.Manufacturer.Dock = System.Windows.Forms.DockStyle.Left;
            this.Manufacturer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Manufacturer.Location = new System.Drawing.Point(4, 4);
            this.Manufacturer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Manufacturer.Name = "Manufacturer";
            this.Manufacturer.Size = new System.Drawing.Size(226, 251);
            this.Manufacturer.TabIndex = 0;
            this.Manufacturer.Text = "Manufacturer";
            this.Manufacturer.UseVisualStyleBackColor = true;
            this.Manufacturer.Click += new System.EventHandler(this.Man_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.button1, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.button4, 0, 3);
            this.tableLayoutPanel3.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(592, 87);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 6;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel3.Size = new System.Drawing.Size(38, 519);
            this.tableLayoutPanel3.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Left;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(4, 301);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(30, 214);
            this.button1.TabIndex = 2;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(4, 79);
            this.button4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(30, 188);
            this.button4.TabIndex = 0;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel2.Controls.Add(this.tableLayoutPanel2);
            this.panel2.Controls.Add(this.tableLayoutPanel3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel2.Location = new System.Drawing.Point(1391, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(108, 783);
            this.panel2.TabIndex = 3;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.ICsBtn, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.ProcessorsBtn, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.ComponentBtn, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.ManufacturerBtn, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.HomePageBtn, 0, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(4, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(104, 783);
            this.tableLayoutPanel2.TabIndex = 5;
            // 
            // ICsBtn
            // 
            this.ICsBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ICsBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ICsBtn.Location = new System.Drawing.Point(4, 628);
            this.ICsBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ICsBtn.Name = "ICsBtn";
            this.ICsBtn.Size = new System.Drawing.Size(96, 151);
            this.ICsBtn.TabIndex = 4;
            this.ICsBtn.Text = "ICs";
            this.ICsBtn.UseVisualStyleBackColor = false;
            this.ICsBtn.Click += new System.EventHandler(this.IC_Click);
            // 
            // ProcessorsBtn
            // 
            this.ProcessorsBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ProcessorsBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ProcessorsBtn.Location = new System.Drawing.Point(4, 472);
            this.ProcessorsBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ProcessorsBtn.Name = "ProcessorsBtn";
            this.ProcessorsBtn.Size = new System.Drawing.Size(96, 148);
            this.ProcessorsBtn.TabIndex = 3;
            this.ProcessorsBtn.Text = "Processors";
            this.ProcessorsBtn.UseVisualStyleBackColor = false;
            this.ProcessorsBtn.Click += new System.EventHandler(this.Proc_Click);
            // 
            // ComponentBtn
            // 
            this.ComponentBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ComponentBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ComponentBtn.Location = new System.Drawing.Point(4, 316);
            this.ComponentBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ComponentBtn.Name = "ComponentBtn";
            this.ComponentBtn.Size = new System.Drawing.Size(96, 148);
            this.ComponentBtn.TabIndex = 2;
            this.ComponentBtn.Text = "Components";
            this.ComponentBtn.UseVisualStyleBackColor = false;
            this.ComponentBtn.Click += new System.EventHandler(this.Component_Click);
            // 
            // ManufacturerBtn
            // 
            this.ManufacturerBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ManufacturerBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ManufacturerBtn.Location = new System.Drawing.Point(4, 160);
            this.ManufacturerBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ManufacturerBtn.Name = "ManufacturerBtn";
            this.ManufacturerBtn.Size = new System.Drawing.Size(96, 148);
            this.ManufacturerBtn.TabIndex = 1;
            this.ManufacturerBtn.Text = "Manufacturer";
            this.ManufacturerBtn.UseVisualStyleBackColor = false;
            this.ManufacturerBtn.Click += new System.EventHandler(this.Man_Click);
            // 
            // HomePageBtn
            // 
            this.HomePageBtn.BackColor = System.Drawing.Color.LightGreen;
            this.HomePageBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.HomePageBtn.Location = new System.Drawing.Point(4, 4);
            this.HomePageBtn.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.HomePageBtn.Name = "HomePageBtn";
            this.HomePageBtn.Size = new System.Drawing.Size(96, 148);
            this.HomePageBtn.TabIndex = 0;
            this.HomePageBtn.Text = "HomePage";
            this.HomePageBtn.UseVisualStyleBackColor = false;
            this.HomePageBtn.Click += new System.EventHandler(this.HomePageBtn_Click);
            // 
            // HomePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1499, 783);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "HomePage";
            this.Text = "HomePage";
            this.panel1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button COMPONENT;
        private System.Windows.Forms.Button IC;
        private System.Windows.Forms.Button PROCESSOR;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button Manufacturer;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button ICsBtn;
        private System.Windows.Forms.Button ProcessorsBtn;
        private System.Windows.Forms.Button ComponentBtn;
        private System.Windows.Forms.Button ManufacturerBtn;
        private System.Windows.Forms.Button HomePageBtn;
    }
}
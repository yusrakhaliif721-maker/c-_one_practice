namespace command_Bulder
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
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtid = new TextBox();
            txtdepartment = new TextBox();
            txtagge = new TextBox();
            txtfullname = new TextBox();
            btnADD = new Button();
            btnRead = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(98, 30);
            label1.Name = "label1";
            label1.Size = new Size(114, 32);
            label1.TabIndex = 0;
            label1.Text = "Enter ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(98, 154);
            label3.Name = "label3";
            label3.Size = new Size(159, 32);
            label3.TabIndex = 2;
            label3.Text = "Department:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.Location = new Point(98, 102);
            label4.Name = "label4";
            label4.Size = new Size(66, 32);
            label4.TabIndex = 3;
            label4.Text = "Age:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.Location = new Point(98, 65);
            label5.Name = "label5";
            label5.Size = new Size(189, 32);
            label5.TabIndex = 4;
            label5.Text = "EnterFullName:";
            // 
            // txtid
            // 
            txtid.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtid.Location = new Point(329, 12);
            txtid.Name = "txtid";
            txtid.Size = new Size(204, 34);
            txtid.TabIndex = 5;
            // 
            // txtdepartment
            // 
            txtdepartment.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtdepartment.Location = new Point(329, 168);
            txtdepartment.Name = "txtdepartment";
            txtdepartment.Size = new Size(204, 34);
            txtdepartment.TabIndex = 6;
            // 
            // txtagge
            // 
            txtagge.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtagge.Location = new Point(329, 117);
            txtagge.Name = "txtagge";
            txtagge.Size = new Size(204, 34);
            txtagge.TabIndex = 7;
            // 
            // txtfullname
            // 
            txtfullname.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtfullname.Location = new Point(329, 65);
            txtfullname.Name = "txtfullname";
            txtfullname.Size = new Size(204, 34);
            txtfullname.TabIndex = 8;
            txtfullname.TextChanged += textBox4_TextChanged;
            // 
            // btnADD
            // 
            btnADD.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnADD.Location = new Point(66, 255);
            btnADD.Name = "btnADD";
            btnADD.Size = new Size(189, 63);
            btnADD.TabIndex = 9;
            btnADD.Text = "ADD";
            btnADD.UseVisualStyleBackColor = true;
            btnADD.Click += btnADD_Click;
            // 
            // btnRead
            // 
            btnRead.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRead.Location = new Point(273, 255);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(189, 63);
            btnRead.TabIndex = 10;
            btnRead.Text = "Read";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(471, 255);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(189, 63);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(674, 255);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(189, 63);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 344);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(851, 225);
            dataGridView1.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1045, 581);
            Controls.Add(dataGridView1);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnRead);
            Controls.Add(btnADD);
            Controls.Add(txtfullname);
            Controls.Add(txtagge);
            Controls.Add(txtdepartment);
            Controls.Add(txtid);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtid;
        private TextBox txtdepartment;
        private TextBox txtagge;
        private TextBox txtfullname;
        private Button btn;
        private Button btnADD;
        private Button btnRead;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dataGridView1;
    }
}

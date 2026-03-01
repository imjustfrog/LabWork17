namespace LabWork17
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
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.burgersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.iDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cheeseDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.baconDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.letuceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tomatoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.picklesDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.burgersBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDDataGridViewTextBoxColumn,
            this.cheeseDataGridViewTextBoxColumn,
            this.baconDataGridViewTextBoxColumn,
            this.letuceDataGridViewTextBoxColumn,
            this.tomatoDataGridViewTextBoxColumn,
            this.picklesDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.burgersBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(42, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(714, 382);
            this.dataGridView1.TabIndex = 0;
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Бургер стандартный",
            "Бургер с беконом"});
            this.comboBox1.Location = new System.Drawing.Point(42, 400);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(633, 400);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(123, 41);
            this.button1.TabIndex = 2;
            this.button1.Text = "Добавить бургер";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // burgersBindingSource
            // 
            this.burgersBindingSource.DataSource = typeof(LabWork17.FolderModel.Burgers);
            // 
            // iDDataGridViewTextBoxColumn
            // 
            this.iDDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            // 
            // cheeseDataGridViewTextBoxColumn
            // 
            this.cheeseDataGridViewTextBoxColumn.DataPropertyName = "Cheese";
            this.cheeseDataGridViewTextBoxColumn.HeaderText = "Cheese";
            this.cheeseDataGridViewTextBoxColumn.Name = "cheeseDataGridViewTextBoxColumn";
            // 
            // baconDataGridViewTextBoxColumn
            // 
            this.baconDataGridViewTextBoxColumn.DataPropertyName = "Bacon";
            this.baconDataGridViewTextBoxColumn.HeaderText = "Bacon";
            this.baconDataGridViewTextBoxColumn.Name = "baconDataGridViewTextBoxColumn";
            // 
            // letuceDataGridViewTextBoxColumn
            // 
            this.letuceDataGridViewTextBoxColumn.DataPropertyName = "Letuce";
            this.letuceDataGridViewTextBoxColumn.HeaderText = "Letuce";
            this.letuceDataGridViewTextBoxColumn.Name = "letuceDataGridViewTextBoxColumn";
            // 
            // tomatoDataGridViewTextBoxColumn
            // 
            this.tomatoDataGridViewTextBoxColumn.DataPropertyName = "Tomato";
            this.tomatoDataGridViewTextBoxColumn.HeaderText = "Tomato";
            this.tomatoDataGridViewTextBoxColumn.Name = "tomatoDataGridViewTextBoxColumn";
            // 
            // picklesDataGridViewTextBoxColumn
            // 
            this.picklesDataGridViewTextBoxColumn.DataPropertyName = "Pickles";
            this.picklesDataGridViewTextBoxColumn.HeaderText = "Pickles";
            this.picklesDataGridViewTextBoxColumn.Name = "picklesDataGridViewTextBoxColumn";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.burgersBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cheeseDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn baconDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn letuceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tomatoDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn picklesDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource burgersBindingSource;
    }
}
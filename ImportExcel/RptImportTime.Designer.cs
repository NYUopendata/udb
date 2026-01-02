namespace ImportExcel
{
    partial class RptImportTime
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.RptConditionGroup = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.chkDel = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.RptConditionGroup);
            this.groupBox1.Location = new System.Drawing.Point(12, 29);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(648, 397);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "匯入資料條件";
            // 
            // RptConditionGroup
            // 
            this.RptConditionGroup.Location = new System.Drawing.Point(10, 20);
            this.RptConditionGroup.Name = "RptConditionGroup";
            this.RptConditionGroup.Size = new System.Drawing.Size(466, 298);
            this.RptConditionGroup.TabIndex = 10;
            this.RptConditionGroup.TabStop = false;
            this.RptConditionGroup.Text = "統計表自訂條件";
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(348, 465);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(128, 36);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "離開";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(190, 465);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(128, 36);
            this.btnOK.TabIndex = 12;
            this.btnOK.Text = "啟動";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // chkDel
            // 
            this.chkDel.Checked = true;
            this.chkDel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDel.Location = new System.Drawing.Point(191, 432);
            this.chkDel.Name = "chkDel";
            this.chkDel.Size = new System.Drawing.Size(286, 24);
            this.chkDel.TabIndex = 11;
            this.chkDel.Text = "回拋時如資料已存在是否要刪除已存在之資料?";
            this.chkDel.UseVisualStyleBackColor = true;
            this.chkDel.Visible = false;
            // 
            // RptImportTime
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(672, 519);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.chkDel);
            this.Name = "RptImportTime";
            this.Text = "RptImportTime";
            this.Load += new System.EventHandler(this.RptImportTime_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.CheckBox chkDel;
        private System.Windows.Forms.GroupBox RptConditionGroup;
    }
}

namespace ahmedMoha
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
            this.gbAccountRecords = new System.Windows.Forms.GroupBox();
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.lbldisplaycount = new System.Windows.Forms.Label();
            this.lblAccountID = new System.Windows.Forms.Label();
            this.txtAccountID = new System.Windows.Forms.TextBox();
            this.lblAccountName = new System.Windows.Forms.Label();
            this.txtAccountName = new System.Windows.Forms.TextBox();
            this.lblDeposit = new System.Windows.Forms.Label();
            this.txtDeposit = new System.Windows.Forms.TextBox();
            this.lblDateCreated = new System.Windows.Forms.Label();
            this.txtDateCreated = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnTotalCount = new System.Windows.Forms.Button();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.gbAccountInfo = new System.Windows.Forms.GroupBox();
            this.btnRead = new System.Windows.Forms.Button();
            this.gbAccountRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.gbAccountInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbAccountRecords
            // 
            this.gbAccountRecords.Controls.Add(this.dgvAccounts);
            this.gbAccountRecords.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.gbAccountRecords.Location = new System.Drawing.Point(28, 333);
            this.gbAccountRecords.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbAccountRecords.Name = "gbAccountRecords";
            this.gbAccountRecords.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbAccountRecords.Size = new System.Drawing.Size(1443, 359);
            this.gbAccountRecords.TabIndex = 7;
            this.gbAccountRecords.TabStop = false;
            this.gbAccountRecords.Text = "Account Records";
            // 
            // dgvAccounts
            // 
            this.dgvAccounts.AllowUserToAddRows = false;
            this.dgvAccounts.AllowUserToDeleteRows = false;
            this.dgvAccounts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAccounts.BackgroundColor = System.Drawing.Color.White;
            this.dgvAccounts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAccounts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAccounts.Location = new System.Drawing.Point(4, 28);
            this.dgvAccounts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.ReadOnly = true;
            this.dgvAccounts.RowHeadersWidth = 62;
            this.dgvAccounts.Size = new System.Drawing.Size(1435, 326);
            this.dgvAccounts.TabIndex = 0;
            // 
            // lbldisplaycount
            // 
            this.lbldisplaycount.BackColor = System.Drawing.Color.Khaki;
            this.lbldisplaycount.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbldisplaycount.Location = new System.Drawing.Point(1230, 205);
            this.lbldisplaycount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbldisplaycount.Name = "lbldisplaycount";
            this.lbldisplaycount.Size = new System.Drawing.Size(180, 31);
            this.lbldisplaycount.TabIndex = 14;
            this.lbldisplaycount.Text = " ";
            // 
            // lblAccountID
            // 
            this.lblAccountID.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblAccountID.Location = new System.Drawing.Point(15, 46);
            this.lblAccountID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAccountID.Name = "lblAccountID";
            this.lblAccountID.Size = new System.Drawing.Size(180, 31);
            this.lblAccountID.TabIndex = 0;
            this.lblAccountID.Text = "Account ID:";
            // 
            // txtAccountID
            // 
            this.txtAccountID.Location = new System.Drawing.Point(195, 46);
            this.txtAccountID.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAccountID.Name = "txtAccountID";
            this.txtAccountID.Size = new System.Drawing.Size(441, 30);
            this.txtAccountID.TabIndex = 1;
            // 
            // lblAccountName
            // 
            this.lblAccountName.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblAccountName.Location = new System.Drawing.Point(720, 45);
            this.lblAccountName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAccountName.Name = "lblAccountName";
            this.lblAccountName.Size = new System.Drawing.Size(180, 31);
            this.lblAccountName.TabIndex = 2;
            this.lblAccountName.Text = "Account Name:";
            // 
            // txtAccountName
            // 
            this.txtAccountName.Location = new System.Drawing.Point(908, 46);
            this.txtAccountName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAccountName.Name = "txtAccountName";
            this.txtAccountName.Size = new System.Drawing.Size(380, 30);
            this.txtAccountName.TabIndex = 3;
            // 
            // lblDeposit
            // 
            this.lblDeposit.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblDeposit.Location = new System.Drawing.Point(15, 108);
            this.lblDeposit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeposit.Name = "lblDeposit";
            this.lblDeposit.Size = new System.Drawing.Size(180, 31);
            this.lblDeposit.TabIndex = 4;
            this.lblDeposit.Text = "Deposit:";
            // 
            // txtDeposit
            // 
            this.txtDeposit.Location = new System.Drawing.Point(195, 109);
            this.txtDeposit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDeposit.Name = "txtDeposit";
            this.txtDeposit.Size = new System.Drawing.Size(441, 30);
            this.txtDeposit.TabIndex = 5;
            // 
            // lblDateCreated
            // 
            this.lblDateCreated.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblDateCreated.Location = new System.Drawing.Point(720, 107);
            this.lblDateCreated.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateCreated.Name = "lblDateCreated";
            this.lblDateCreated.Size = new System.Drawing.Size(180, 31);
            this.lblDateCreated.TabIndex = 6;
            this.lblDateCreated.Text = "Date Created:";
            // 
            // txtDateCreated
            // 
            this.txtDateCreated.Location = new System.Drawing.Point(908, 109);
            this.txtDateCreated.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDateCreated.Name = "txtDateCreated";
            this.txtDateCreated.Size = new System.Drawing.Size(380, 30);
            this.txtDateCreated.TabIndex = 7;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Green;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(15, 169);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(210, 46);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Blue;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(240, 169);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(210, 46);
            this.btnUpdate.TabIndex = 9;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(465, 169);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(210, 46);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(690, 169);
            this.btnClear.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(210, 46);
            this.btnClear.TabIndex = 11;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnTotalCount
            // 
            this.btnTotalCount.BackColor = System.Drawing.Color.Purple;
            this.btnTotalCount.ForeColor = System.Drawing.Color.White;
            this.btnTotalCount.Location = new System.Drawing.Point(975, 169);
            this.btnTotalCount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnTotalCount.Name = "btnTotalCount";
            this.btnTotalCount.Size = new System.Drawing.Size(210, 46);
            this.btnTotalCount.TabIndex = 12;
            this.btnTotalCount.Text = "Total Count";
            this.btnTotalCount.UseVisualStyleBackColor = false;
            this.btnTotalCount.Click += new System.EventHandler(this.btnTotalCount_Click);
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalCount.Location = new System.Drawing.Point(1193, 174);
            this.lblTotalCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(127, 31);
            this.lblTotalCount.TabIndex = 13;
            this.lblTotalCount.Text = "Total Count:";
            this.lblTotalCount.Click += new System.EventHandler(this.lblTotalCount_Click);
            // 
            // gbAccountInfo
            // 
            this.gbAccountInfo.Controls.Add(this.lbldisplaycount);
            this.gbAccountInfo.Controls.Add(this.lblAccountID);
            this.gbAccountInfo.Controls.Add(this.txtAccountID);
            this.gbAccountInfo.Controls.Add(this.lblAccountName);
            this.gbAccountInfo.Controls.Add(this.txtAccountName);
            this.gbAccountInfo.Controls.Add(this.lblDeposit);
            this.gbAccountInfo.Controls.Add(this.txtDeposit);
            this.gbAccountInfo.Controls.Add(this.lblDateCreated);
            this.gbAccountInfo.Controls.Add(this.txtDateCreated);
            this.gbAccountInfo.Controls.Add(this.btnSave);
            this.gbAccountInfo.Controls.Add(this.btnUpdate);
            this.gbAccountInfo.Controls.Add(this.btnDelete);
            this.gbAccountInfo.Controls.Add(this.btnClear);
            this.gbAccountInfo.Controls.Add(this.btnTotalCount);
            this.gbAccountInfo.Controls.Add(this.lblTotalCount);
            this.gbAccountInfo.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.gbAccountInfo.Location = new System.Drawing.Point(13, 23);
            this.gbAccountInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbAccountInfo.Name = "gbAccountInfo";
            this.gbAccountInfo.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gbAccountInfo.Size = new System.Drawing.Size(1443, 255);
            this.gbAccountInfo.TabIndex = 6;
            this.gbAccountInfo.TabStop = false;
            this.gbAccountInfo.Text = "Account Information";
            // 
            // btnRead
            // 
            this.btnRead.BackColor = System.Drawing.Color.Green;
            this.btnRead.ForeColor = System.Drawing.Color.White;
            this.btnRead.Location = new System.Drawing.Point(537, 277);
            this.btnRead.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(210, 46);
            this.btnRead.TabIndex = 9;
            this.btnRead.Text = "Read";
            this.btnRead.UseVisualStyleBackColor = false;
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1548, 706);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.gbAccountRecords);
            this.Controls.Add(this.gbAccountInfo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbAccountRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.gbAccountInfo.ResumeLayout(false);
            this.gbAccountInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbAccountRecords;
        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.Label lbldisplaycount;
        private System.Windows.Forms.Label lblAccountID;
        private System.Windows.Forms.TextBox txtAccountID;
        private System.Windows.Forms.Label lblAccountName;
        private System.Windows.Forms.TextBox txtAccountName;
        private System.Windows.Forms.Label lblDeposit;
        private System.Windows.Forms.TextBox txtDeposit;
        private System.Windows.Forms.Label lblDateCreated;
        private System.Windows.Forms.TextBox txtDateCreated;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnTotalCount;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.GroupBox gbAccountInfo;
        private System.Windows.Forms.Button btnRead;
    }
}


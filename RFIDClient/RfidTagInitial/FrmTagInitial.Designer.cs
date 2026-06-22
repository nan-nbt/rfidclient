namespace RFIDClient
{
    partial class FrmTagInitial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTagInitial));
            this.cbxTagType = new System.Windows.Forms.ComboBox();
            this.cbxComPort = new System.Windows.Forms.ComboBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblCount = new System.Windows.Forms.Label();
            this.txtInitEPC = new System.Windows.Forms.TextBox();
            this.btnRestart = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnClearTagLog = new System.Windows.Forms.Button();
            this.txtWriteEPC = new System.Windows.Forms.TextBox();
            this.btnUnmaskTag = new System.Windows.Forms.Button();
            this.btnMaskTag = new System.Windows.Forms.Button();
            this.lbxTag = new System.Windows.Forms.ListBox();
            this.txtMaskEPC = new System.Windows.Forms.TextBox();
            this.btnWriteTag = new System.Windows.Forms.Button();
            this.btnReadTag = new System.Windows.Forms.Button();
            this.imgReaderStatus = new System.Windows.Forms.PictureBox();
            this.imgComPort = new System.Windows.Forms.PictureBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgReaderStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgComPort)).BeginInit();
            this.SuspendLayout();
            // 
            // cbxTagType
            // 
            this.cbxTagType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxTagType.FormattingEnabled = true;
            this.cbxTagType.Location = new System.Drawing.Point(444, 14);
            this.cbxTagType.Name = "cbxTagType";
            this.cbxTagType.Size = new System.Drawing.Size(121, 21);
            this.cbxTagType.TabIndex = 1;
            // 
            // cbxComPort
            // 
            this.cbxComPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxComPort.FormattingEnabled = true;
            this.cbxComPort.Location = new System.Drawing.Point(444, 43);
            this.cbxComPort.Name = "cbxComPort";
            this.cbxComPort.Size = new System.Drawing.Size(121, 21);
            this.cbxComPort.TabIndex = 2;
            // 
            // btnClearLog
            // 
            this.btnClearLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearLog.Location = new System.Drawing.Point(577, 14);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(75, 50);
            this.btnClearLog.TabIndex = 3;
            this.btnClearLog.Text = "Clear Log";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearProgMsg_Click);
            // 
            // rtbLog
            // 
            this.rtbLog.BackColor = System.Drawing.SystemColors.Info;
            this.rtbLog.Location = new System.Drawing.Point(16, 512);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.ReadOnly = true;
            this.rtbLog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbLog.Size = new System.Drawing.Size(632, 137);
            this.rtbLog.TabIndex = 4;
            this.rtbLog.Text = "";
            this.rtbLog.WordWrap = false;
            this.rtbLog.TextChanged += new System.EventHandler(this.rtbProgMsg_TextChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(16, 78);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(636, 428);
            this.tabControl1.TabIndex = 5;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblCount);
            this.tabPage1.Controls.Add(this.txtInitEPC);
            this.tabPage1.Controls.Add(this.btnRestart);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(628, 402);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Automatic";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblCount
            // 
            this.lblCount.BackColor = System.Drawing.Color.LightGray;
            this.lblCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 80F);
            this.lblCount.Location = new System.Drawing.Point(6, 33);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(616, 363);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtInitEPC
            // 
            this.txtInitEPC.Location = new System.Drawing.Point(6, 6);
            this.txtInitEPC.Name = "txtInitEPC";
            this.txtInitEPC.ReadOnly = true;
            this.txtInitEPC.Size = new System.Drawing.Size(530, 20);
            this.txtInitEPC.TabIndex = 1;
            // 
            // btnRestart
            // 
            this.btnRestart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestart.Enabled = false;
            this.btnRestart.Location = new System.Drawing.Point(547, 4);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(75, 23);
            this.btnRestart.TabIndex = 0;
            this.btnRestart.Text = "Restart";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.btnRestart_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnClearTagLog);
            this.tabPage2.Controls.Add(this.txtWriteEPC);
            this.tabPage2.Controls.Add(this.btnUnmaskTag);
            this.tabPage2.Controls.Add(this.btnMaskTag);
            this.tabPage2.Controls.Add(this.lbxTag);
            this.tabPage2.Controls.Add(this.txtMaskEPC);
            this.tabPage2.Controls.Add(this.btnWriteTag);
            this.tabPage2.Controls.Add(this.btnReadTag);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(628, 402);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Manual";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnClearTagLog
            // 
            this.btnClearTagLog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearTagLog.Enabled = false;
            this.btnClearTagLog.Location = new System.Drawing.Point(6, 32);
            this.btnClearTagLog.Name = "btnClearTagLog";
            this.btnClearTagLog.Size = new System.Drawing.Size(200, 23);
            this.btnClearTagLog.TabIndex = 7;
            this.btnClearTagLog.Text = "Clear Tag Log";
            this.btnClearTagLog.UseVisualStyleBackColor = true;
            this.btnClearTagLog.Click += new System.EventHandler(this.btnClearTagLog_Click);
            // 
            // txtWriteEPC
            // 
            this.txtWriteEPC.Enabled = false;
            this.txtWriteEPC.Location = new System.Drawing.Point(422, 6);
            this.txtWriteEPC.Name = "txtWriteEPC";
            this.txtWriteEPC.Size = new System.Drawing.Size(200, 20);
            this.txtWriteEPC.TabIndex = 6;
            // 
            // btnUnmaskTag
            // 
            this.btnUnmaskTag.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUnmaskTag.Enabled = false;
            this.btnUnmaskTag.Location = new System.Drawing.Point(319, 32);
            this.btnUnmaskTag.Name = "btnUnmaskTag";
            this.btnUnmaskTag.Size = new System.Drawing.Size(95, 23);
            this.btnUnmaskTag.TabIndex = 5;
            this.btnUnmaskTag.Text = "Unmask Tag";
            this.btnUnmaskTag.UseVisualStyleBackColor = true;
            this.btnUnmaskTag.Click += new System.EventHandler(this.btnUnmask_Click);
            // 
            // btnMaskTag
            // 
            this.btnMaskTag.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMaskTag.Enabled = false;
            this.btnMaskTag.Location = new System.Drawing.Point(214, 32);
            this.btnMaskTag.Name = "btnMaskTag";
            this.btnMaskTag.Size = new System.Drawing.Size(95, 23);
            this.btnMaskTag.TabIndex = 4;
            this.btnMaskTag.Text = "Mask Tag";
            this.btnMaskTag.UseVisualStyleBackColor = true;
            this.btnMaskTag.Click += new System.EventHandler(this.btnMask_Click);
            // 
            // lbxTag
            // 
            this.lbxTag.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbxTag.FormattingEnabled = true;
            this.lbxTag.ItemHeight = 33;
            this.lbxTag.Location = new System.Drawing.Point(6, 62);
            this.lbxTag.Name = "lbxTag";
            this.lbxTag.Size = new System.Drawing.Size(616, 334);
            this.lbxTag.TabIndex = 3;
            // 
            // txtMaskEPC
            // 
            this.txtMaskEPC.Enabled = false;
            this.txtMaskEPC.Location = new System.Drawing.Point(214, 6);
            this.txtMaskEPC.Name = "txtMaskEPC";
            this.txtMaskEPC.Size = new System.Drawing.Size(200, 20);
            this.txtMaskEPC.TabIndex = 2;
            // 
            // btnWriteTag
            // 
            this.btnWriteTag.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWriteTag.Enabled = false;
            this.btnWriteTag.Location = new System.Drawing.Point(422, 32);
            this.btnWriteTag.Name = "btnWriteTag";
            this.btnWriteTag.Size = new System.Drawing.Size(200, 23);
            this.btnWriteTag.TabIndex = 1;
            this.btnWriteTag.Text = "Write Tag";
            this.btnWriteTag.UseVisualStyleBackColor = true;
            this.btnWriteTag.Click += new System.EventHandler(this.btnWriteTag_Click);
            // 
            // btnReadTag
            // 
            this.btnReadTag.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReadTag.Enabled = false;
            this.btnReadTag.Location = new System.Drawing.Point(6, 6);
            this.btnReadTag.Name = "btnReadTag";
            this.btnReadTag.Size = new System.Drawing.Size(200, 23);
            this.btnReadTag.TabIndex = 0;
            this.btnReadTag.Text = "Start Read Tag";
            this.btnReadTag.UseVisualStyleBackColor = true;
            this.btnReadTag.Click += new System.EventHandler(this.btnReadTag_Click);
            // 
            // imgReaderStatus
            // 
            this.imgReaderStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.imgReaderStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.imgReaderStatus.Image = global::RFIDClient.Properties.Resources.disconnect;
            this.imgReaderStatus.ImageLocation = "";
            this.imgReaderStatus.Location = new System.Drawing.Point(16, 14);
            this.imgReaderStatus.Name = "imgReaderStatus";
            this.imgReaderStatus.Size = new System.Drawing.Size(50, 50);
            this.imgReaderStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgReaderStatus.TabIndex = 6;
            this.imgReaderStatus.TabStop = false;
            this.imgReaderStatus.Tag = "disconnected";
            this.imgReaderStatus.Click += new System.EventHandler(this.imgReaderStatus_Click);
            // 
            // imgComPort
            // 
            this.imgComPort.Image = global::RFIDClient.Properties.Resources.ComPort;
            this.imgComPort.Location = new System.Drawing.Point(388, 14);
            this.imgComPort.Name = "imgComPort";
            this.imgComPort.Size = new System.Drawing.Size(50, 50);
            this.imgComPort.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgComPort.TabIndex = 7;
            this.imgComPort.TabStop = false;
            // 
            // FrmTagInitial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 661);
            this.Controls.Add(this.imgComPort);
            this.Controls.Add(this.imgReaderStatus);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.btnClearLog);
            this.Controls.Add(this.cbxComPort);
            this.Controls.Add(this.cbxTagType);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FrmTagInitial";
            this.Tag = "";
            this.Text = "Mass Batch Initialize Chip";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmTagInitial_FormClosing);
            this.Load += new System.EventHandler(this.FrmTagInitial_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgReaderStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgComPort)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ComboBox cbxTagType;
        private System.Windows.Forms.ComboBox cbxComPort;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TextBox txtInitEPC;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.TextBox txtMaskEPC;
        private System.Windows.Forms.Button btnWriteTag;
        private System.Windows.Forms.Button btnReadTag;
        private System.Windows.Forms.ListBox lbxTag;
        private System.Windows.Forms.PictureBox imgReaderStatus;
        private System.Windows.Forms.PictureBox imgComPort;
        private System.Windows.Forms.Button btnUnmaskTag;
        private System.Windows.Forms.Button btnMaskTag;
        private System.Windows.Forms.TextBox txtWriteEPC;
        private System.Windows.Forms.Button btnClearTagLog;
    }
}
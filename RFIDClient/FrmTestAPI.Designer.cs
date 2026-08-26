namespace RFIDClient
{
    partial class FrmTestAPI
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
            this.label1 = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSendRequest = new System.Windows.Forms.Button();
            this.cbxFactNo = new System.Windows.Forms.ComboBox();
            this.rtbResponse = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnClearResponse = new System.Windows.Forms.Button();
            this.btnReadTag = new System.Windows.Forms.Button();
            this.btnWriteTag = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbxDevice = new System.Windows.Forms.ComboBox();
            this.cbxPort = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Fact No.";
            // 
            // txtBarcode
            // 
            this.txtBarcode.Location = new System.Drawing.Point(63, 65);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Size = new System.Drawing.Size(326, 20);
            this.txtBarcode.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Barcode";
            // 
            // btnSendRequest
            // 
            this.btnSendRequest.Location = new System.Drawing.Point(438, 29);
            this.btnSendRequest.Name = "btnSendRequest";
            this.btnSendRequest.Size = new System.Drawing.Size(75, 56);
            this.btnSendRequest.TabIndex = 4;
            this.btnSendRequest.Text = "Send Request";
            this.btnSendRequest.UseVisualStyleBackColor = true;
            this.btnSendRequest.Click += new System.EventHandler(this.btnSendRequest_Click);
            // 
            // cbxFactNo
            // 
            this.cbxFactNo.FormattingEnabled = true;
            this.cbxFactNo.Items.AddRange(new object[] {
            "KAY0",
            "5430",
            "2460",
            "6560"});
            this.cbxFactNo.Location = new System.Drawing.Point(63, 29);
            this.cbxFactNo.Name = "cbxFactNo";
            this.cbxFactNo.Size = new System.Drawing.Size(65, 21);
            this.cbxFactNo.TabIndex = 5;
            // 
            // rtbResponse
            // 
            this.rtbResponse.Location = new System.Drawing.Point(12, 144);
            this.rtbResponse.Name = "rtbResponse";
            this.rtbResponse.Size = new System.Drawing.Size(776, 294);
            this.rtbResponse.TabIndex = 6;
            this.rtbResponse.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Response";
            // 
            // btnClearResponse
            // 
            this.btnClearResponse.Location = new System.Drawing.Point(713, 29);
            this.btnClearResponse.Name = "btnClearResponse";
            this.btnClearResponse.Size = new System.Drawing.Size(75, 56);
            this.btnClearResponse.TabIndex = 8;
            this.btnClearResponse.Text = "Clear Response";
            this.btnClearResponse.UseVisualStyleBackColor = true;
            this.btnClearResponse.Click += new System.EventHandler(this.btnClearResponse_Click);
            // 
            // btnReadTag
            // 
            this.btnReadTag.Location = new System.Drawing.Point(519, 29);
            this.btnReadTag.Name = "btnReadTag";
            this.btnReadTag.Size = new System.Drawing.Size(75, 56);
            this.btnReadTag.TabIndex = 9;
            this.btnReadTag.Text = "Read Tag EPC";
            this.btnReadTag.UseVisualStyleBackColor = true;
            this.btnReadTag.Click += new System.EventHandler(this.btnReadTag_Click);
            // 
            // btnWriteTag
            // 
            this.btnWriteTag.Location = new System.Drawing.Point(600, 29);
            this.btnWriteTag.Name = "btnWriteTag";
            this.btnWriteTag.Size = new System.Drawing.Size(75, 56);
            this.btnWriteTag.TabIndex = 10;
            this.btnWriteTag.Text = "Write Tag EPC";
            this.btnWriteTag.UseVisualStyleBackColor = true;
            this.btnWriteTag.Click += new System.EventHandler(this.btnWriteTag_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(154, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Device";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(292, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Port";
            // 
            // cbxDevice
            // 
            this.cbxDevice.FormattingEnabled = true;
            this.cbxDevice.Items.AddRange(new object[] {
            "Alien",
            "UHF"});
            this.cbxDevice.Location = new System.Drawing.Point(201, 29);
            this.cbxDevice.Name = "cbxDevice";
            this.cbxDevice.Size = new System.Drawing.Size(65, 21);
            this.cbxDevice.TabIndex = 13;
            // 
            // cbxPort
            // 
            this.cbxPort.FormattingEnabled = true;
            this.cbxPort.Location = new System.Drawing.Point(324, 29);
            this.cbxPort.Name = "cbxPort";
            this.cbxPort.Size = new System.Drawing.Size(65, 21);
            this.cbxPort.TabIndex = 14;
            // 
            // FrmTestAPI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cbxPort);
            this.Controls.Add(this.cbxDevice);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnWriteTag);
            this.Controls.Add(this.btnReadTag);
            this.Controls.Add(this.btnClearResponse);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.rtbResponse);
            this.Controls.Add(this.cbxFactNo);
            this.Controls.Add(this.btnSendRequest);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBarcode);
            this.Controls.Add(this.label1);
            this.Name = "FrmTestAPI";
            this.Text = "FrmTestAPI";
            this.Load += new System.EventHandler(this.FrmTestAPI_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSendRequest;
        private System.Windows.Forms.ComboBox cbxFactNo;
        private System.Windows.Forms.RichTextBox rtbResponse;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnClearResponse;
        private System.Windows.Forms.Button btnReadTag;
        private System.Windows.Forms.Button btnWriteTag;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbxDevice;
        private System.Windows.Forms.ComboBox cbxPort;
    }
}
using DPUruNet;
using Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RFID.Adapter;
using RFID.Command;
using RFIDModel.Interface.API;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RFIDClient
{
    public partial class FrmTestAPI : Form
    {
        private ReaderAdapter2 iReader;
        private BindingSource bindingSource;

        public FrmTestAPI()
        {
            InitializeComponent();
         
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FrmTestAPI_Load(object sender, EventArgs e)
        {
            bindingSource = new BindingSource();
            bindingSource.DataSource = AppConfig.ComPortList;
            cbxPort.DataSource = bindingSource;
            cbxPort.DisplayMember = "Key";
            cbxPort.ValueMember = "Value";
            cbxPort.SelectedValue = SrvStatic.comPort;
        }

        private async void btnSendRequest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbxFactNo.Text)) { 
                MessageBox.Show("Fact No. can not be empty!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                var oServiceBarcodeInfo = ServiceFactory<IBarcodeInfo>.GetService();
                var result = await oServiceBarcodeInfo.GetBarcodeInfo(cbxFactNo.Text, txtBarcode.Text);
                string formattedJson = JToken.Parse(result).ToString(Newtonsoft.Json.Formatting.Indented);

                rtbResponse.Text = formattedJson;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void btnReadTag_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbxFactNo.Text))
            {
                MessageBox.Show("Fact No. can not be empty!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cbxDevice.Text))
            {
                MessageBox.Show("Device can not be empty!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cbxPort.Text))
            {
                MessageBox.Show("Port can not be empty!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                rtbResponse.Clear();
                rtbResponse.AppendText("Read Tag Processing..." + Environment.NewLine);

                ReaderType readerType = 0;

                switch (cbxDevice.Text)
                {
                    case "Alien":
                        readerType = (ReaderType)Convert.ToInt32("1");
                        break;
                    case "UHF":
                        readerType = (ReaderType)Convert.ToInt32("2");
                        break;
                }

                iReader = new ReaderAdapter2(readerType);

                string strPort = cbxPort.Text;
                int intPort = int.Parse(new string(strPort.Where(char.IsDigit).ToArray()));

                rtbResponse.AppendText("Connecting to COM" + intPort + "..." + Environment.NewLine);

                if (!iReader.Connect(intPort))
                {
                    iReader.Disconnect();
                    rtbResponse.AppendText("Unable connect to COM" + intPort + "!" + Environment.NewLine);
                    rtbResponse.AppendText("Read Tag Failed!");
                    return;
                }

                rtbResponse.AppendText(cbxDevice.Text + " reader connected to COM" + intPort + "." + Environment.NewLine);

                string curTag = FormatStr(iReader.ReadSingleEPC());

                if (!string.IsNullOrEmpty(curTag))
                {
                    rtbResponse.AppendText("Original EPC: " + curTag + Environment.NewLine);
                    rtbResponse.AppendText("Read Tag Success.");
                }
                else
                {
                    rtbResponse.AppendText("Tag not found or unknown Tag error!" + Environment.NewLine);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                iReader.Disconnect();
                iReader = null;

                this.Cursor = Cursors.Default;
            }
        }

        private async void btnWriteTag_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbxFactNo.Text))
            {
                MessageBox.Show("Fact No. can not be empty!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cbxDevice.Text))
            {
                MessageBox.Show("Device can not be empty!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cbxPort.Text))
            {
                MessageBox.Show("Port can not be empty!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;

                rtbResponse.Clear();
                rtbResponse.AppendText("Write Tag Processing..." + Environment.NewLine);

                ReaderType readerType = 0;

                switch (cbxDevice.Text)
                {
                    case "Alien":
                        readerType = (ReaderType)Convert.ToInt32("1");
                        break;
                    case "UHF":
                        readerType = (ReaderType)Convert.ToInt32("2");
                        break;
                }

                iReader = new ReaderAdapter2(readerType);

                string strPort = cbxPort.Text;
                int intPort = int.Parse(new string(strPort.Where(char.IsDigit).ToArray()));

                rtbResponse.AppendText("Connecting to COM" + intPort + "..." + Environment.NewLine);

                if (!iReader.Connect(intPort))
                {
                    iReader.Disconnect();
                    rtbResponse.AppendText("Unable connect to COM" + intPort + "!" + Environment.NewLine);
                    rtbResponse.AppendText("Read Tag Failed!");
                    return;
                }

                rtbResponse.AppendText(cbxDevice.Text + " reader connected to COM" + intPort + "." + Environment.NewLine);

                string curTag = FormatStr(iReader.ReadSingleEPC());

                if (!string.IsNullOrEmpty(curTag))
                {
                    rtbResponse.AppendText("Original EPC: " + curTag + Environment.NewLine);
                }
                else
                {
                    rtbResponse.AppendText("Tag not found or unknown Tag error!" + Environment.NewLine);
                }

                var oServiceBarcodeInfo = ServiceFactory<IBarcodeInfo>.GetService();
                var result = await oServiceBarcodeInfo.GetBarcodeInfo(cbxFactNo.Text, txtBarcode.Text);

                JObject jsonObject = JObject.Parse(result);

                string serviceStatus = (string)jsonObject["IsSucc"];

                if (serviceStatus == "N")
                {
                    rtbResponse.AppendText("Error Msg: " + txtBarcode.Text + " " + (string)jsonObject["ErrorMessage"] + Environment.NewLine);
                    rtbResponse.AppendText("Write Tag Failed!");
                    return;
                }

                string DEM_MK = "0000";
                string rfid = (string)jsonObject["RFID"] + DEM_MK;
                string status = iReader.WriteSingleEPC(curTag, rfid);

                if (status.Replace(" ", "") == rfid.Replace(" ", ""))
                {
                    rtbResponse.AppendText("Current EPC: " + FormatStr(rfid) + Environment.NewLine);
                    rtbResponse.AppendText("Write Tag Success.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                iReader.Disconnect();
                iReader = null;

                this.Cursor = Cursors.Default;
            }
        }

        private void btnClearResponse_Click(object sender, EventArgs e)
        {
            rtbResponse.Clear();
        }

        public string FormatStr(string vPara, int iChar = 2)
        {
            string newStr = "";
            char[] arrChar = vPara.Replace(" ", "").ToCharArray();

            for (int i = 0; i < arrChar.Length; i++)
            {
                newStr += arrChar[i];
                if ((i + 1) % iChar == 0)
                    newStr += " ";
            }

            return newStr.Trim();
        }
    }
}

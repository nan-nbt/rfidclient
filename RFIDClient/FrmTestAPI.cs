using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Generic;
using RFIDModel.Interface.API;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace RFIDClient
{
    public partial class FrmTestAPI : Form
    {
        public FrmTestAPI()
        {
            InitializeComponent();
            //AppConfig.CenterDBName = "DEV_TEST";
        }

        private async void btnSendRequest_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cbxFactNo.Text)) { 
                MessageBox.Show("Fact No. can not be empty!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var oServiceBarcodeInfo = ServiceFactory<IBarcodeInfo>.GetService();
            var result = await oServiceBarcodeInfo.GetBarcodeInfo(cbxFactNo.Text, txtBarcode.Text);

            string formattedJson = JToken.Parse(result).ToString(Newtonsoft.Json.Formatting.Indented);
            rtbResponse.Text = formattedJson;
        }

        private void btnClearResponse_Click(object sender, EventArgs e)
        {
            rtbResponse.Clear();
        }
    }
}

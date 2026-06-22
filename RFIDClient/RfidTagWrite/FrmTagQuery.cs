using System;
using System.Text;
using Microsoft.Win32;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.ServiceModel;
using System.Threading;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
//Ref Others
using Generic;
using RFID.Command;
using RFID.Adapter;
using RFID.Reader;
using RFIDModel.Model.POJO;
using RFIDModel.Interface.POJO;
using RFIDModel.Common;
using System.Transactions;
using RFIDModel.Interface.DTO;
using RFIDModel.Model.DTO;
using Newtonsoft.Json;

namespace RFIDClient
{
    public partial class FrmTagQuery : Form
    {
        int iOkNum = 0, iTagNum = 0;
        string rfidSerialPortNm = "";
        // anan remove this code
        //const string INIT_CODE = "000000000000000000000000";
        string sqlMapperId = Common.SqlMapperId;
        // anan remove this code
        //ReaderAdapter oReader = null;
        //ReadWriteJson oReadWriteJson = new ReadWriteJson();
        private string RFAttenuation = AppConfig.RFAttenuation;
        private string ComTimeOutInterval = AppConfig.ComTimeOutInterval;
        private string NetworkTimeout = AppConfig.NetworkTimeout;
        string dbName = AppConfig.CurrentDBName;

        // start anan add
        private ReaderAdapter2 reader;
        private ReadWriteJson readWriteJson;
        private BindingSource bindingSource;
        private BindingList<TagItem> listTags = new BindingList<TagItem>();

        private bool isReadingTag = false;
        private bool isConnected = false;

        //private int duration = 500;

        private string INIT_EPC_CODE = "000000000000000000000000";
        // end anan add

        public FrmTagQuery()
        {
            InitializeComponent();
            this.Text = Lang.Dict("C0011", "Barcode 與 RFID Code 驗証查詢");

            // start anan add
            IReader2 alien = new AlienUhf2();
            reader = new ReaderAdapter2(alien);
            // end anan add
        }

        /// <summary> 窗口加載時 </summary>
        private void FrmMain_Load(object sender, EventArgs e)
        {
            // start anan add
            readWriteJson = new ReadWriteJson();
            List<PropName> listProperty = readWriteJson.ReadJson();
            PropName property = listProperty != null && listProperty.Count > 0 ? listProperty[0] : new PropName();

            SrvStatic.MinPower = string.IsNullOrEmpty(property.ReadPower) ? 0 : Convert.ToInt32(property.ReadPower);
            SrvStatic.MaxPower = string.IsNullOrEmpty(property.WritePower) ? 0 : Convert.ToInt32(property.WritePower);
            SrvStatic.TryTime = string.IsNullOrEmpty(property.WriteTime) ? 0 : Convert.ToInt32(property.WriteTime);
            SrvStatic.ReadDuration = string.IsNullOrEmpty(property.ReadDuration) ? 0 : Convert.ToInt32(property.ReadDuration);
            SrvStatic.readerType = string.IsNullOrEmpty(property.ReaderType) ? "" : property.ReaderType;
            SrvStatic.comPort = string.IsNullOrEmpty(property.ComPort) ? "" : property.ComPort;

            SetComponentEnabled(true);
            // end anan add

            BindComPort();
            ResetAll();
        }

        /// <summary>綁定COM</summary>
        private void BindComPort()
        {
            // start anan add
            bindingSource = new BindingSource();
            bindingSource.DataSource = AppConfig.ComPortList;
            cbxComPort.DataSource = bindingSource;
            cbxComPort.DisplayMember = "Key";
            cbxComPort.ValueMember = "Value";
            cbxComPort.SelectedValue = SrvStatic.comPort;
            // end anan add

            ////cbPortName.SelectedIndexChanged -= new EventHandler(cbPortName_SelectedIndexChanged);
            //BindingSource oBs = new BindingSource();
            //oBs.DataSource = AppConfig.ComPortList;
            //cbxComPort.DataSource = oBs;
            //cbxComPort.DisplayMember = "Value";
            //cbxComPort.ValueMember = "Key";
            ////cbPortName.SelectedIndexChanged += new EventHandler(cbPortName_SelectedIndexChanged);
            //List<PropName> paraList = readWriteJson.ReadJson();
            //PropName oPropName = paraList != null && paraList.Count > 0 ? paraList[0] : new PropName();
            //SrvStatic.comPort = oPropName.ComPort == null ? "" : oPropName.ComPort;
            //SrvStatic.readerType = oPropName.ReaderType == null ? "" : oPropName.ReaderType;
            //SrvStatic.MinPower = string.IsNullOrEmpty(oPropName.ReadPower) ? 0 : Convert.ToInt32(oPropName.ReadPower);
            //SrvStatic.MaxPower = string.IsNullOrEmpty(oPropName.WritePower) ? 0 : Convert.ToInt32(oPropName.WritePower);
            //SrvStatic.TryTime = string.IsNullOrEmpty(oPropName.WriteTime) ? 0 : Convert.ToInt32(oPropName.WriteTime);
            //cbxComPort.SelectedValue = SrvStatic.comPort;
        }

        /// <summary> 連接 / 斷開  </summary>
        private void picConn_Click(object sender, EventArgs e)
        {
            // start anan add
            this.Cursor = Cursors.WaitCursor;

            object readerStatus = picConn.Tag;

            if (readerStatus != null && readerStatus.Equals("connected"))
            {
                DisconnectReader();
            }
            else
            {
                ConnectReader();
            }

            this.Cursor = Cursors.Default;
            // end anan add

            //this.Cursor = Cursors.WaitCursor;
            //if (reader == null || !reader.IsConnected())
            //    SetBaseConfig();
            //else
            //    DisconnectReader();
            //cbPortName.Enabled = (reader == null || !reader.IsConnected()) ? true : false;
            //this.Cursor = Cursors.Default;
            //if (reader != null && reader.IsConnected())
            //{
            //    readWriteJson.WriteJson(new PropName() { ComPort = cbPortName.Text.Trim() });
            //}
        }

        /// <summary> 連接 Reader </summary>
        //public bool ConnectReader(string portNm = null, string hostBaudRate = null)
        public void ConnectReader()
        {
            // start anan add
            try
            {
                SetStatus("【INFO】Attempting to connect to the reader...");

                if (cbxComPort.DataSource != null || cbxComPort.Items.Count != 0)
                {
                    int com = AutoFindCom();

                    //SetStatus("【INFO】Connecting to reader on port: COM" + com);

                    if (com == 0)
                    {
                        SetStatus("【ERROR】Can't find COM Port or RFID Reader not found!");
                        return;
                    }

                    if (!reader.Connect(com))
                    {
                        SetStatus("【ERROR】Open connection on port: COM" + com + " failed!");
                        return;
                    }

                    SetStatus("【INFO】Reader connected successfully on port: COM" + com + ".");

                    picConn.Image = Properties.Resources.connect;
                    picConn.Tag = "connected";

                    SetComponentEnabled(false);

                    txtBarcode.Select();

                    isConnected = true;

                    SetOutputPower(1, (byte)SrvStatic.MinPower); // set output power MinPower dBm.

                    // Write and update JSON log
                    readWriteJson = new ReadWriteJson();
                    readWriteJson.WriteJson(new PropName(){
                        ComPort = Convert.ToString(cbxComPort.SelectedValue)
                    });
                }
                else
                {
                    MessageBox.Show("【ERROR】Failed to binding COM port on combo box component!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetStatus("【ERROR】Failed to connect to reader!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("【ERROR】" + ex);
            }
            // end anan add

            //try
            //{
            //    if (!Common.IsEnabledUSB()) { SetStatus("【INFO】USB has been locked."); Common.InvokeBeep(50000, 500, 2); return false; }
            //    if (reader == null)
            //    {
            //        string a = SrvStatic.readerType;
            //        ReaderType readerType = (ReaderType)Convert.ToInt32(SrvStatic.readerType);
            //        reader = new ReaderAdapter(readerType);
            //        reader.iReader.WriteTime(SrvStatic.MinPower, SrvStatic.MaxPower, SrvStatic.TryTime);
            //    }
            //    reader.SetReaderBySingle(ParameterNm.RFAttenuation, RFAttenuation);
            //    reader.SetReaderBySingle(ParameterNm.RSSIFilter, AppConfig.RssiFilter);
            //    if (string.IsNullOrWhiteSpace(portNm) || rfidSerialPortNm == "") { GetPortName(); }
            //    if (reader != null && !reader.IsConnected()) { reader.OpenConnect(); }
            //    SetReaderRequire();
            //    if (reader == null || !reader.IsConnected()) { return false; }
            //    txtBarcode.Select();
            //}
            //catch
            //{
            //    Common.InvokeBeep(50000, 500, 2);
            //    return false;
            //}
            //return true;
        }

        /// <summary> 斷開 Reader </summary>
        public void DisconnectReader()
        {
            // start anan add
            SetStatus("【INFO】Attempting to disconnect to the reader...");

            if (isConnected)
            {
                reader.StopEPC();
                Thread.Sleep(5);

                reader.Disconnect();
                Thread.Sleep(5);

                SetStatus("【INFO】Reader disconnected successfully.");

                picConn.Image = Properties.Resources.disconnect;
                picConn.Tag = "disconnected";

                SetComponentEnabled(true);

                picStatus.Image = null;

                ResetAll();

                isConnected = false;

                SetOutputPower(1, (byte)SrvStatic.MinPower); // set output power MinPower dBm.

                // Set readWriteJson object null
                readWriteJson = null;
            }
            else
            {
                SetStatus("【ERROR】Failed to disconnect! Reader not connected!");
            }
            // end anan add

            //if (reader != null && reader.IsConnected())
            //{
            //    reader.iReader.SetPower();
            //    reader.SetReaderBySingle(ParameterNm.RFAttenuation, RFAttenuation);
            //    reader.SetReaderBySingle(ParameterNm.RSSIFilter, AppConfig.RssiFilter);
            //    reader.SetReaderBySingle(ParameterNm.ProgEPCData, Common.FormatStr(INIT_EPC_CODE));
            //    reader.SetReaderBySingle(ParameterNm.AcqG2Mask, "0");
            //    reader.SetReaderBySingle(ParameterNm.AcqG2MaskAction, "Include");
            //    reader.SetReaderBySingle(ParameterNm.ProgDataUnit, "Word");
            //    reader.SetReaderBySingle(ParameterNm.ProgEPCDataInc, "OFF");
            //    reader.SetReaderBySingle(ParameterNm.NotifyMode, "OFF");
            //    reader.SetReaderBySingle(ParameterNm.NotifyTrigger, "OFF");
            //    reader.SetReaderBySingle(ParameterNm.AutoAction, "Acquire");
            //    reader.SetReaderBySingle(ParameterNm.TagListFormat, "Terse");
            //    reader.SetReaderBySingle(ParameterNm.AutoMode, "OFF");
            //    reader.Disconnect();
            //}
            //reader = null;
            //picStatus.Image = null;
            //SetStatus("【INFO】Reader has been disconnected.");
            //picConn.Image = Properties.Resources.disconnect;
            //ResetAll();
        }

        /// <summary> 關閉窗口時 </summary>
        private void FrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            DisconnectReader();
            this.Close();
            this.Dispose();
            readWriteJson = null;
            GC.Collect();
        }

        /// <summary> 選擇所有 </summary>
        private void txtBarcode_Click(object sender, EventArgs e)
        {
            txtBarcode.SelectAll();
            picStatus.Image = null;

            // anan remove this code
            //this.Cursor = Cursors.WaitCursor;
            //try
            //{
            //    //偵測有無斷線過
            //    if (reader != null && !reader.IsConnected())
            //    {
            //        DisconnectReader();
            //    }
            //}
            //catch
            //{
            //    picStatus.Image = Properties.Resources.Error;
            //    SetStatus("【ERR】Happen bug, please contact administrator.");
            //    Common.InvokeBeep(50000, 500, 2);
            //}
            //this.Cursor = Cursors.Default;
        }

        /// <summary> 回車寫Tag </summary>
        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            string barcode = txtBarcode.Text.Trim();
            bool bVerify = true;
            try
            {
                if (e.KeyCode == Keys.Enter && barcode != "")
                {
                    txtBarcode.Enabled = false;
                    txtBarcode.SelectAll();
                    picStatus.Image = null;
                    dgvBarcode.Rows[0].Cells[0].Value = "";
                    dgvBarcode.Rows[0].Cells[1].Value = "";
                    dgvBarcode.Rows[0].Cells[2].Value = "";
                    dgvBarcode.Rows[0].Cells[3].Value = "";
                    dgvBarcode.Rows[0].Cells[4].Value = "";
                    dgvBarcode.Rows[0].Cells[5].Value = "";
                    dgvBarcode.Rows[0].Cells[0].Value = barcode;
                    Application.DoEvents();
                    this.Cursor = Cursors.WaitCursor;
                    for (var r = dgvHistory.Rows.Count - 1; r >= 0; r--)
                    {
                        dgvHistory.Rows.RemoveAt(r);
                    }
                    groupBox3.Text = "History";

                    // start anan add
                    if (reader == null || !isConnected)
                    {
                        SetStatus("【INFO】Reader has been disconnected, please try connect again.");
                        this.Cursor = Cursors.Default;
                        picStatus.Image = Properties.Resources.Error;
                        picConn.Image = Properties.Resources.disconnect;
                        txtBarcode.Text = "";
                        Common.InvokeBeep(50000, 500, 2);
                        return;
                    }
                    // end anan add

                    // 讀取器是否連線
                    //if (reader == null || !reader.IsConnected())
                    //{
                    //    SetStatus("【INFO】Reader has been disconnected, please try connect again.");
                    //    this.Cursor = Cursors.Default;
                    //    picStatus.Image = Properties.Resources.Error;
                    //    picConn.Image = Properties.Resources.disconnect;
                    //    txtBarcode.Text = "";
                    //    Common.InvokeBeep(50000, 500, 2);
                    //    return;
                    //}
                    lblShoeCode.ForeColor = Color.FromArgb(51, 153, 255);
                    lblSystemCode.ForeColor = Color.FromArgb(51, 153, 255);
                    //驗證資料
                    bVerify = VerifyQuery();
                    if (bVerify)
                    {
                        lblShoeCode.ForeColor = Color.Green;
                        lblSystemCode.ForeColor = Color.Green;
                        SetStatus("【SUCCESS】The RFID code of shoe is equal to system, the data is correct.");
                        iOkNum++;
                        picStatus.Image = Properties.Resources.Success;
                        Common.InvokeBeep(50000, 500);
                    }
                    else
                    {
                        if (lblShoeCode.Text.Trim() != "")
                            SetStatus("【ERROR】The RFID code of shoe is not equal to system, the data is wrong!");
                        picStatus.Image = Properties.Resources.Error;
                        lblSystemCode.ForeColor = Color.Red;
                        Common.InvokeBeep(50000, 500, 2);
                    }
                    txtBarcode.Text = "";
                    this.Cursor = Cursors.Default;
                }
            }
            catch { }
            finally { txtBarcode.Enabled = true; txtBarcode.Focus(); }
        }

        /// <summary> 初始化基本配置 </summary>
        //private void SetBaseConfig()
        //{
        //    bool bConn = ConnectReader(cbxComPort.Text.Trim(), "");
        //    if (!bConn)
        //    {
        //        picConn.Image = Properties.Resources.disconnect;
        //        SetStatus("【INFO】Reader can not connect.");
        //    }
        //    else
        //    {
        //        picConn.Image = Properties.Resources.connect;
        //        SetStatus("【OK】Connect success.");
        //        txtBarcode.Select();
        //    }
        //    cbxComPort.Enabled = (reader == null || !reader.IsConnected()) ? true : false;
        //}

        /// <summary>驗證資料</summary>
        private bool VerifyQuery()
        {
            string epcCode = "", rfidCode = "", tagEpc = "";
            DevBarno oDevBarno;
            DevHisBarnoInOut oDevHisBarnoInOut;
            IList<DevBarno> dataList;
            IList<DevHisBarnoInOut> hisList;
            DateTime st, et;
            st = DateTime.Now;
            if (!Common.CheckChannel())
            {
                MessageBox.Show(Common.CHANNEL_FAULT_INFO, "【ERROR】", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            var oCallbackProxy = ServiceFactory<IClientSendMsg>.GetService();
            var oServiceDevBarno = ServiceFactory<IDevBarnoDAO>.GetService();
            var oServiceDevHisBarno = ServiceFactory<IDevHisBarnoInOutDAO>.GetService();
            try
            {
                // start anan add
                ReadTags();
                // end anan add

                picStatus.Image = null;
                lblShoeCode.Text = "";
                lblSystemCode.Text = "";
                if (dbName == null) { SetStatus("【ERROR】CurrentDBName is NULL."); return false; }
                oServiceDevBarno.SetConnection(dbName, AppConfig.CurrentDBConn);
                //查詢 dev_barno_his
                oDevHisBarnoInOut = new DevHisBarnoInOut();
                oDevHisBarnoInOut.BarNo = txtBarcode.Text.Trim().ToUpper();
                oServiceDevHisBarno.SetPara(SqlConst.SelDevHisBarnoInOut, dbName, oDevHisBarnoInOut, sqlMapperId);
                hisList = oServiceDevHisBarno.GetData();
                if (hisList == null || hisList.Count <= 0)
                {
                    //查詢 DEV_BARNO
                    oDevBarno = new DevBarno();
                    oDevBarno.BarNo = txtBarcode.Text.Trim().ToUpper();
                    oServiceDevBarno.SetPara(SqlConst.SelDevBarnoAll, dbName, oDevBarno, sqlMapperId);
                    dataList = oServiceDevBarno.GetData();
                    // anan remove this code
                    //reader.ClearTagList();
                    if (dataList == null || dataList.Count <= 0)
                    {
                        picStatus.Image = Properties.Resources.Error;
                        SetStatus("【ERROR】The barcode [" + oDevBarno.BarNo + "] not exist in DEV_BARNO OR DEV_BARNO.RFID_CODE is NULL!");

                        // anan remove this code
                        //IList<TagStruct> listTags = reader.GetTagList();
                        //int iTagCnt = listTags.Count;
                        //if (iTagCnt != 1)
                        //{
                        //    lblShoeCode.Text = "";
                        //    if (iTagCnt == 0)
                        //        SetStatus("【ERROR】There is no Tag found or unknown Tag error!");
                        //    else
                        //        SetStatus("【WARNING】More than one Tags detected! Please check again!");
                        //}
                        //else
                        //{
                        //    tagEpc = GetTagEPC();
                        //    lblShoeCode.Text = tagEpc;
                        //}
                        Common.InvokeBeep(50000, 500, 2);
                        return false;
                    }
                    dgvBarcode.Rows[0].Cells[0].Value = dataList[0].BarNo;
                    dgvBarcode.Rows[0].Cells[1].Value = dataList[0].ArticNo;
                    dgvBarcode.Rows[0].Cells[2].Value = dataList[0].SpecNo + "-" + dataList[0].SpecVersion;
                    dgvBarcode.Rows[0].Cells[3].Value = dataList[0].SizeNo;
                    dgvBarcode.Rows[0].Cells[4].Value = dataList[0].LrMk;
                    dgvBarcode.Rows[0].Cells[5].Value = dataList[0].RfidCode;
                    rfidCode = dataList[0].RfidCode.Trim();
                }
                else
                {
                    dgvBarcode.Rows[0].Cells[0].Value = hisList[0].BarNo;
                    dgvBarcode.Rows[0].Cells[1].Value = hisList[0].ArticNo;
                    dgvBarcode.Rows[0].Cells[2].Value = hisList[0].SpecNo + "-" + hisList[0].SpecVersion;
                    dgvBarcode.Rows[0].Cells[3].Value = hisList[0].SizeNo;
                    dgvBarcode.Rows[0].Cells[4].Value = hisList[0].LrMk;
                    dgvBarcode.Rows[0].Cells[5].Value = hisList[0].RfidCode;
                    rfidCode = hisList[0].RfidCode.Trim();
                    //綁定History
                    dgvHistory.DataSource = Common.ToDataTable(hisList);
                    foreach (DataGridViewColumn col in dgvHistory.Columns)
                    {
                        if (col.Index >= 6) { col.Visible = false; }
                    }
                    dgvHistory.Sort(dgvHistory.Columns[5], ListSortDirection.Descending);
                    groupBox3.Text = "History【" + dgvHistory.Rows.Count.ToString() + "】";
                }
                rfidCode = rfidCode.Length == 20 ? rfidCode.PadRight(24, '0') : rfidCode;
                lblSystemCode.Text = rfidCode;
                //取得Tag數量
                // anan remove this code
                //IList<TagStruct> listTags = reader.GetTagList();
                iTagNum = listTags.Count;
                if (iTagNum != 1)
                {
                    lblShoeCode.Text = "";
                    epcCode = GetTagEPC();
                    lblShoeCode.Text = epcCode;
                    if (iTagNum == 0 && epcCode == "")
                        SetStatus("【ERROR】There is no Tag found or unknown Tag error!");
                    else if (iTagNum > 1)
                        SetStatus("【WARNING】More than one Tags detected! Please check again!");
                }
                else
                {
                    epcCode = GetTagEPC();
                    epcCode = epcCode.Length == 20 ? epcCode.PadRight(24, '0') : epcCode;
                    lblShoeCode.Text = epcCode;
                }
                //關閉通道
                Common.CloseService(oCallbackProxy);
                Common.CloseService(oServiceDevBarno);
                return rfidCode == epcCode ? true : false;
            }
            catch (Exception ex)
            {
                Common.CurStatusMsg = ex.Message;
                Common.InvokeBeep(50000, 500, 2);
                SetStatus("【ERROR】 " + ex.Message);
                lblSystemCode.Text = INIT_EPC_CODE;
                lblSystemCode.ForeColor = Color.Red;
                picStatus.Image = Properties.Resources.Error;
                return false;
            }
            finally
            {
                et = DateTime.Now;
                TimeSpan ts = et.Subtract(st);
                //MessageBox.Show(string.Format("運行時間: {0}", ts.TotalMilliseconds));
            }
        }

        /// <summary>設置Reader必需參數 </summary>
        //private void SetReaderRequire()
        //{
        //    if (reader != null && reader.IsConnected())
        //    {
        //        reader.SetReaderBySingle(ParameterNm.ProgEPCData, Common.FormatStr(INIT_EPC_CODE));
        //        reader.SetReaderBySingle(ParameterNm.ComTimeOutInterval, ComTimeOutInterval);
        //        reader.SetReaderBySingle(ParameterNm.NetworkTimeout, NetworkTimeout);
        //        reader.SetReaderBySingle(ParameterNm.RFAttenuation, RFAttenuation);
        //        reader.SetReaderBySingle(ParameterNm.AcqG2Mask, "0");
        //        reader.SetReaderBySingle(ParameterNm.AcqG2MaskAction, "Include");
        //        reader.SetReaderBySingle(ParameterNm.ProgDataUnit, "Word");
        //        reader.SetReaderBySingle(ParameterNm.ProgEPCDataInc, "OFF");
        //        reader.SetReaderBySingle(ParameterNm.NotifyMode, "OFF");
        //        reader.SetReaderBySingle(ParameterNm.NotifyTrigger, "OFF");
        //        reader.SetReaderBySingle(ParameterNm.AutoAction, "Acquire");
        //        reader.SetReaderBySingle(ParameterNm.TagListFormat, "Terse");
        //        reader.SetReaderBySingle(ParameterNm.AutoMode, "ON");
        //    }
        //}

        /// <summary>讀取標簽</summary>
        private string GetTagEPC()
        {
            // start anan add
            ReadTags();

            string result = null;

            if (listTags.Count > 1)
            {
                //SetStatus("【WARNING】More than one Tags detected! Please check again!");
                return null;
            }

            foreach (TagItem item in listTags)
            {
                //if (item.EPC != INIT_EPC_CODE) continue;

                result = item.EPC.Replace(" ", "");
            }

            return result;
            // end anan add

            //try
            //{
            //    string tagData = "", retTag = "";
            //    reader.SetReaderBySingle(ParameterNm.AcqG2Mask, "0");
            //    tagData = reader.ReadTagByBank(1, "2", "6");
            //    retTag = tagData.Replace(" ", "").Trim();
            //    return retTag;
            //}
            //catch (Exception ex)
            //{
            //    SetStatus("【WARN】GetTagEPC Exception " + ex.Message);
            //    return "";
            //}
        }

        /// <summary> 獲取 Portname </summary>
        //private void GetPortName()
        //{
        //    if (reader == null) { reader = new ReaderAdapter(ReaderType.ALIEN); }
        //    if (!string.IsNullOrWhiteSpace(cbxComPort.Text.Trim()))
        //        reader.SetSerialPort(cbxComPort.Text.Trim());
        //    bool bConn = false;
        //    if (rfidSerialPortNm != "" || !string.IsNullOrWhiteSpace(cbxComPort.Text.Trim()))
        //        bConn = reader.OpenConnect();
        //    if (!bConn)
        //    {
        //        List<string> arrPortName = reader.GetSerialPortNm();
        //        foreach (var item in arrPortName)
        //        {
        //            try
        //            {
        //                reader.SetSerialPort(item);
        //                SetStatus("【INFO】Try use " + item + " to connect reader...");
        //                bConn = reader.OpenConnect();
        //                if (bConn)
        //                {
        //                    rfidSerialPortNm = item;
        //                    cbxComPort.SelectedValue = rfidSerialPortNm;
        //                }
        //            }
        //            catch { continue; }
        //        }
        //    }
        //}

        /// <summary> 重設所有 </summary>
        private void ResetAll()
        {
            iOkNum = 0;
            txtBarcode.Text = "";
            picStatus.Image = null;
            lblShoeCode.Text = "";
            lblSystemCode.Text = "";
            dgvBarcode.Rows[0].Cells[0].Value = "";
            dgvBarcode.Rows[0].Cells[1].Value = "";
            dgvBarcode.Rows[0].Cells[2].Value = "";
            dgvBarcode.Rows[0].Cells[3].Value = "";
            dgvBarcode.Rows[0].Cells[4].Value = "";
            dgvBarcode.Rows[0].Cells[5].Value = "";
            txtBarcode.Select();
            for (var r = dgvHistory.Rows.Count - 1; r >= 0; r--)
            {
                dgvHistory.Rows.RemoveAt(r);
            }
        }

        /// <summary> 狀態信息</summary>
        private void SetStatus(string infoStatus)
        {
            lstStatus.Items.Insert(0, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + infoStatus);
            lstStatus.SelectedIndex = 0;
        }

        /// <summary>清除狀態信息 </summary>
        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lstStatus.Items.Clear();
        }

        /// <summary> 自動提示 </summary>
        private void lstStatus_MouseMove(object sender, MouseEventArgs e)
        {
            int index = lstStatus.IndexFromPoint(e.Location);
            if (index != -1 && index < lstStatus.Items.Count)
            {
                if (toolTip1.GetToolTip(lstStatus) != lstStatus.Items[index].ToString())
                {
                    toolTip1.SetToolTip(lstStatus, lstStatus.Items[index].ToString());
                }
            }
        }

        private void clearStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lstStatus.Items.Clear();
        }

        // start anan add
        private int AutoFindCom()
        {
            cbxComPort.DataSource = SerialPort.GetPortNames();
            cbxComPort.SelectedIndex = -1;

            foreach (var item in cbxComPort.Items)
            {
                int com = Convert.ToInt32(item.ToString().Replace("COM", ""));

                if (reader.Connect(com))
                {
                    cbxComPort.SelectedItem = item;
                    reader.Disconnect();
                    return com;
                }
            }
            return 0;
        }

        private void ReadTags()
        {
            listTags.Clear();
            var tags = reader.ReadEPC(SrvStatic.ReadDuration);

            int id = 1;
            foreach (var t in tags)
            {
                if (listTags.Any(x => x.TID == t.Tid))
                    continue;

                listTags.Add(new TagItem
                {
                    ID = id++,
                    EPC = t.Epc,
                    TID = t.Tid
                });
            }
        }

        private void SetOutputPower(byte save, byte power)
        {
            reader.SetPower(save, power);
        }

        private void SetComponentEnabled(bool enabled)
        {
            cbxComPort.Enabled = enabled;
            txtBarcode.Enabled = !enabled;
        }
        
        // end anan add
    }
}

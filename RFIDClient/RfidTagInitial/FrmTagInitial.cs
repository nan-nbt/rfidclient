//using UR4RFID;
using Generic;
using RFID.Command;
using RFID.Adapter;
using RFID.Reader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Web.UI.WebControls;
using System.Windows.Forms;

/**
 * RFIDClient Mass Initialize Batch (NEW)
 * Created By. Anan IT on 20240927 -- Updated on 20251231
 * */
namespace RFIDClient
{
    public partial class FrmTagInitial : Form
    {
        private Thread autoInitializeThread;
        private Thread manualReadTagsThread;
        private CancellationTokenSource autoInitializeCts;
        private CancellationTokenSource manualReadTagsCts;

        private ReadWriteJson readWriteJson;
        private BindingSource bindingSource;

        private ReaderAdapter2 reader;
        private BindingList<TagItem> listTags = new BindingList<TagItem>();

        private bool isAutoInitializing = false;
        private bool isReadingTag = false;
        private bool isConnected = false;

        private int mask_flag = 0;
        private int cnt = 0;
        //private int duration = 500; // milliseconds

        private string INIT_EPC_CODE = "00 00 00 00 00 00 00 00 00 00 00 00";

        internal delegate void UpdateUILogDelegate(string info, bool show);

        // Constructor when Object FrmTagInitial is Instantiated
        public FrmTagInitial()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            autoInitializeCts = new CancellationTokenSource();

            //ALFITO
            //IReader2 alien = new AlienUhf2();
            //reader = new ReaderAdapter2(alien);
        }

        private void FrmTagInitial_Load(object sender, EventArgs e)
        {
            try
            {
                readWriteJson = new ReadWriteJson();
                List<PropName> listProperty = readWriteJson.ReadJson();
                PropName property = listProperty != null && listProperty.Count > 0 ? listProperty[0] : new PropName();

                SrvStatic.MinPower = string.IsNullOrEmpty(property.ReadPower) ? 0 : Convert.ToInt32(property.ReadPower);
                SrvStatic.MaxPower = string.IsNullOrEmpty(property.WritePower) ? 0 : Convert.ToInt32(property.WritePower);
                SrvStatic.TryTime = string.IsNullOrEmpty(property.WriteTime) ? 0 : Convert.ToInt32(property.WriteTime);
                SrvStatic.ReadDuration = string.IsNullOrEmpty(property.ReadDuration) ? 0 : Convert.ToInt32(property.ReadDuration);
                SrvStatic.readerType = string.IsNullOrEmpty(property.ReaderType) ? "" : property.ReaderType;
                SrvStatic.comPort = string.IsNullOrEmpty(property.ComPort) ? "" : property.ComPort;

                bindingSource = new BindingSource();
                bindingSource.DataSource = AppConfig.ComPortList;
                cbxComPort.DataSource = bindingSource;
                cbxComPort.DisplayMember = "Key";
                cbxComPort.ValueMember = "Value";
                cbxComPort.SelectedValue = SrvStatic.comPort;

                bindingSource = new BindingSource();
                bindingSource.DataSource = AppConfig.GetReaderList;
                cbxTagType.DataSource = bindingSource;
                cbxTagType.DisplayMember = "Key";
                cbxTagType.ValueMember = "Value";
                cbxTagType.SelectedValue = SrvStatic.readerType;

                txtInitEPC.Text = INIT_EPC_CODE;

                SetCompFrmEnabled(true);
            }
            catch (Exception ex)
            {
                    MessageBox.Show("【ERROR】 : " + ex.ToString());
            }
        }

        /**
         * Event when Tab Control (Automatic/Manual) is changed
         * */
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int indexTab = tabControl1.SelectedIndex;

            DisplayTabInformation(indexTab);

            if (isConnected && !isAutoInitializing && indexTab == 0)
            {
                StartAutoInitialize();
            }
            else if (isConnected && isAutoInitializing && indexTab == 1)
            {
                StopAutoInitialize();
            }

            // Stop the reading thread if not in Manual tab
            if (isReadingTag && indexTab != 1)
            {
                StopReadTags();
            }
        }

        // Display information about which Tab is currently selected
        private void DisplayTabInformation(int indexTab)
        {
            if (indexTab == 0)
            {
                UpdateUILog("【INFO】 Automatic Initialize Tab selected.", true);
            }
            else if (indexTab == 1)
            {
                UpdateUILog("【INFO】 Manual Initialize Tab selected.", true);
            }
            else
            {
                UpdateUILog("【INFO】 Other Tab selected.", true);
            }
        }

        // Connect/Disconnect Reader (Click Event)
        private void imgReaderStatus_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;

            object readerStatus = imgReaderStatus.Tag;

            if (readerStatus != null && readerStatus.Equals("connected"))
            {
                if (isAutoInitializing)
                {
                    StopAutoInitialize();
                }

                if (isReadingTag)
                {
                    StopReadTags();
                }

                DisconnectReader();

                this.Cursor = Cursors.Default;

                return;
            }

            SetTabControl();

            this.Cursor = Cursors.Default;
        }

        // Auto scroll down to the new text on log field when there is a new text (Text Changed Event)
        private void rtbProgMsg_TextChanged(object sender, EventArgs e)
        {
            rtbLog.ScrollToCaret();
        }

        // Restart the Reader Connection and Thread Auto Initialize (Click Event)
        private void btnRestart_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;

            if (isConnected && isAutoInitializing)
            {
                StopAutoInitialize();

                UpdateUILog("【INFO】 Attempting to restart the reader...", true);

                DisconnectReader();

                cnt = 0;
                lblCount.Text = cnt.ToString();

                ConnectReader();

                StartAutoInitialize();

                UpdateUILog("【INFO】 Reader restart successfully.", true);
            }
            else
            {
                UpdateUILog("【ERROR】 Reader is not connected and auto initialize thread not running!", true);
            }

            this.Cursor = Cursors.Default;
        }

        // Clear the log message (Click Event)
        private void btnClearProgMsg_Click(object sender, EventArgs e)
        {
            rtbLog.Text = "";
        }

        // For handle FrmTagInitial closing event
        private void FrmTagInitial_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Stop the auto-initialization
            StopAutoInitialize();

            // Stop manual-read-tag
            StopReadTags();

            // Disconnecet reader 
            DisconnectReader();

            // Cancel any ongoing operations of auto initialize
            if (autoInitializeCts != null)
            {
                autoInitializeCts.Cancel();
            }

            // Safely wait for the auto-initialize thread to finish if it exists
            if (autoInitializeThread != null && autoInitializeThread.IsAlive)
            {
                try
                {
                    autoInitializeThread.Join(); // Wait for the thread to finish
                    autoInitializeThread = null; // Reset the thread reference
                }
                catch (ThreadInterruptedException)
                {
                    // Handle the situation if the thread was interrupted
                    throw;
                }
                catch (Exception ex)
                {
                    // Log or handle other exceptions as necessary
                    UpdateUILog("【ERROR】 Waiting for auto-initialize thread to finish: " + ex.Message, true);
                }
            }

            // Cancel any ongoing operation of manual read tags
            if (manualReadTagsCts != null)
            {
                manualReadTagsCts.Cancel();
            }

            // Safely wait for the manual-read-tags thread to finish if it exists
            if (manualReadTagsThread != null && manualReadTagsThread.IsAlive)
            {
                if (manualReadTagsThread != null && manualReadTagsThread.IsAlive)
                {
                    try
                    {
                        manualReadTagsThread.Join(); // Wait for the thread to finish
                        manualReadTagsThread = null; // Reset the thread reference
                    }
                    catch (ThreadInterruptedException)
                    {
                        // Handle the situation if the thread was interrupted
                        throw;
                    }
                    catch (Exception ex)
                    {
                        // Log or handle other exceptions as necessary
                        UpdateUILog("【ERROR】 Waiting for manual-read-tags thread to finish: " + ex.Message, true);
                    }
                }
            }
        }

        /**
         * Manual Tab Events
         * */
        // Manual Read Tag event
        private void btnReadTag_Click(object sender, EventArgs e)
        {
            if (btnReadTag.Text.Equals("Start Read Tag"))
            {
                StartReadTags();
            }
            else
            {
                StopReadTags();
            }
        }

        // Manual Mask Tag event
        private void btnMask_Click(object sender, EventArgs e)
        {
            MessageBox.Show("【WARNING】 This function is not support on new API!");

            //mask_flag = 0;
            //if (!String.IsNullOrEmpty(txtManualEPC.Text) && txtManualEPC.Text.Length == 24)
            //{
            //    string maskResult = ur4.SetAcqG2Mask("1", "32", "96", txtManualEPC.Text);
            //    if (maskResult.IndexOf("Success") > -1)
            //    {
            //        mask_flag = 1;
            //        btnUnmask.Enabled = true;
            //        UpdateUILog("Mask Success! " + txtManualEPC.Text, true);
            //    }
            //    else
            //    {
            //        UpdateUILog("Mask Failed! " + txtManualEPC.Text, true);
            //    }
            //}
            //else
            //{
            //    UpdateUILog("Mask Length <> 24 Character!", true);
            //}
        }

        // Manual Unmask Tag event
        private void btnUnmask_Click(object sender, EventArgs e)
        {
            MessageBox.Show("【WARNING】 This function is not support on new API!");

            //if (ur4.SetAcqG2unMask().IndexOf("Success") > -1)
            //{
            //    mask_flag = 0;
            //    txtManualEPC.Text = "";
            //    UpdateUILog("Unmask Success!", true);
            //}
            //else
            //{
            //    UpdateUILog("Unmask Failed!", true);
            //}
        }

        // Manual Write Tag event
        private void btnWriteTag_Click(object sender, EventArgs e)
        {
            if (txtWriteEPC.Text.Length != 24)
            {
                MessageBox.Show("【WARNING】 EPC should be have 24 characters! Please try again!");
                txtWriteEPC.Focus();
                return;
            }

            // Read Tags 
            ReadTags();

            // Shapping write Tags
            ShappingTags();

            txtWriteEPC.Text = "";
            txtWriteEPC.Focus();
        }

        // Clear Tag Log in Manual Tab
        private void btnClearTagLog_Click(object sender, EventArgs e)
        {
            lbxTag.Items.Clear();
        }

        /**
         * Group function  for handle events
         * */
        // Connecting to the Reader
        private void ConnectReader()
        {
            UpdateUILog("【INFO】 Attempting to connect to the reader...", true);

            // ALFITO
            string strComport = cbxComPort.Text;
            int numberPort = int.Parse(new string(strComport.Where(char.IsDigit).ToArray()));
            ReaderType readerType = (ReaderType)Convert.ToInt32(cbxTagType.SelectedValue);
            reader = new ReaderAdapter2(readerType);
            //reader.SetSerialPort(strComport);
            //reader.Connect(numberPort);
            //reader.WriteTime(SrvStatic.MinPower, SrvStatic.MaxPower, SrvStatic.TryTime);
            //if (!reader.IsConnected())
            //{
            //    UpdateUILog("Can Not Connect RFID Reader", true);
            //    reader.Disconnect();
            //    reader = null;
            //    cbxComPort.Enabled = true;
            //    cbxTagType.Enabled = true;
            //    return;
            //}
            if (!reader.Connect(numberPort))
            {
                UpdateUILog("Can Not Connect RFID Reader", true);
                reader?.Disconnect();
                reader = null;
                cbxComPort.Enabled = true;
                cbxTagType.Enabled = true;
                return;
            }
            UpdateUILog("Connect Reader", true);
            imgReaderStatus.Image = Properties.Resources.connect;
            imgReaderStatus.Tag = "connected";
            SetCompFrmEnabled(false);
            SetCompTabEnabled(true);
            isConnected = true;

            readWriteJson = new ReadWriteJson();
            readWriteJson.WriteJson(new PropName()
            {
                ReaderType = Convert.ToString(cbxTagType.SelectedValue),
                ComPort = Convert.ToString(cbxComPort.SelectedValue)
            });

            //if (cbxComPort.DataSource != null || cbxComPort.Items.Count != 0)
            //{
            //    int com = AutoFindCom();

            //    //UpdateUILog("【INFO】 Connecting to reader on port: COM" + com, true);

            //    if (com == 0)
            //    {
            //        UpdateUILog("【ERROR】 Can't find COM Port or RFID Reader not found!", true);
            //        return;
            //    }

            //    if (!reader.Connect(com))
            //    {
            //        UpdateUILog("【ERROR】 Open connection on port: COM" + com + " failed!", true);
            //        return;
            //    }

            //    UpdateUILog("【INFO】 Reader connected successfully on port: COM" + com + ".", true);

            //    imgReaderStatus.Image = Properties.Resources.connect;
            //    imgReaderStatus.Tag = "connected";

            //    SetCompFrmEnabled(false);
            //    SetCompTabEnabled(true);

            //    isConnected = true;

            //    SetOutputPower(1, (byte) SrvStatic.MinPower); // set output power MinPower dBm.

            //    // Write and update JSON log
            //    readWriteJson = new ReadWriteJson();
            //    readWriteJson.WriteJson(new PropName(){
            //        ReaderType = Convert.ToString(cbxTagType.SelectedValue),
            //        ComPort = Convert.ToString(cbxComPort.SelectedValue)
            //    });
            //}
            //else
            //{
            //    MessageBox.Show("【ERROR】 Failed to binding COM port on combo box component!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    UpdateUILog("【ERROR】 Failed to connect to the reader!", true);
            //}
        }

        // Disconnecting the Reader
        private void DisconnectReader()
        {
            UpdateUILog("【INFO】 Attempting to disconnect to the reader...", true);

            //bool bolOk = false;
            if (isConnected && reader != null)
            {
                //if (reader.IsConnected()) { reader.Disconnect(); }
                reader.Disconnect();
                imgReaderStatus.Image = Properties.Resources.disconnect;
                imgReaderStatus.Tag = "disconnected";
                reader = null;
                cbxComPort.Enabled = true;
                cbxTagType.Enabled = true;
                isConnected = false;
                UpdateUILog("Disconnect Reader", true);
                //bolOk = true;
                SetCompFrmEnabled(true);
                SetCompTabEnabled(false);
                readWriteJson = null;
            }

            //if (isConnected)
            //{
            //    reader.StopEPC();
            //    Thread.Sleep(5);

            //    reader.Disconnect();
            //    Thread.Sleep(5);

            //    UpdateUILog("【INFO】 Reader disconnected successfully.", true);

            //    imgReaderStatus.Image = Properties.Resources.disconnect;
            //    imgReaderStatus.Tag = "disconnected";

            //    SetCompFrmEnabled(true);
            //    SetCompTabEnabled(false);

            //    isConnected = false;
            //    isAutoInitializing = false;

            //    SetOutputPower(1, (byte) SrvStatic.MinPower); // set output power MinPower dBm.

            //    // Set readWriteJson object null
            //    readWriteJson = null;
            //}
            //else
            //{
            //    UpdateUILog("【ERROR】 Failed to disconnect! Reader not connected!", true);
            //}
        }

        // Start Auto Initialize Method
        private void StartAutoInitialize()
        {
            if (isConnected && !isAutoInitializing)
            {
                isAutoInitializing = true;

                autoInitializeCts = new CancellationTokenSource();
                CancellationToken token = autoInitializeCts.Token;

                autoInitializeThread = new Thread(() => AutoInitialize(token));
                autoInitializeThread.IsBackground = true;
                autoInitializeThread.Start();
            }
        }

        // Stop Auto Initialize Method
        private void StopAutoInitialize()
        {
            if (isAutoInitializing)
            {
                isAutoInitializing = false;

                autoInitializeCts.Cancel();

                if (autoInitializeThread != null && autoInitializeThread.IsAlive)
                {
                    reader.StopEPC();
                    Thread.Sleep(5);

                    autoInitializeThread.Join(); // Wait for the thread to finish
                    autoInitializeThread = null; // Reset the thread reference
                }

            }
        }

        // Thread of Initialize Tag Automatically 
        private void AutoInitialize(CancellationToken token)
        {
            while (isAutoInitializing && !token.IsCancellationRequested)
            {
                ReadTags();

                if (token.IsCancellationRequested) return;

                if (listTags.Count > 0)
                {
                    InitTags();
                }
                else
                {
                    UpdateUILog("【ERROR】 There is no Tag can be Initialize or unknown Tag error!", true);
                }

                Thread.Sleep(5);
            }
        }

        // Set Output Power Method
        private void SetOutputPower(byte save, byte power)
        {
            reader.SetPower(save, power);
        }

        // Display information to Log field
        public void UpdateUILog(string info, bool show)
        {
            string log;

            try
            {
                if (rtbLog.InvokeRequired)
                {
                    // call back on this same method, but in a different thread.
                    rtbLog.Invoke(
                         new UpdateUILogDelegate(UpdateUILog), // the method to call back on
                         new object[] { info, show }
                    );
                }
                else
                {
                    // you are in this method on the correct thread.
                    log = "〖" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "〗: " + info + "\r\n";

                    if (show) rtbLog.AppendText(log);
                }
            }
            catch (Exception ex)
            {
                // you are in this method on the correct thread.
                log = "〖" + DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss") + "〗: " + "Thread:" + ex.Message + "\r\n";
            }
        }

        // Start Multiple Read Tag Method
        private void StartReadTags()
        {
            if (isConnected && !isReadingTag)
            {
                isReadingTag = true;

                manualReadTagsCts = new CancellationTokenSource();
                CancellationToken token = manualReadTagsCts.Token;

                manualReadTagsThread = new Thread(() => ManualReadTags(token));
                manualReadTagsThread.IsBackground = true;
                manualReadTagsThread.Start();

                btnReadTag.Text = "Stop Read Tag";
                btnMaskTag.Enabled = false;
                btnUnmaskTag.Enabled = false;
                btnWriteTag.Enabled = false;
                txtMaskEPC.Enabled = false;
                txtWriteEPC.Enabled = false;
            }
        }

        // Stop Multiple Read Tag Method
        private void StopReadTags()
        {
            if (isReadingTag)
            {
                isReadingTag = false;

                // Do not block the UI thread; wait for the thread to finish asynchronously.
                var timer = new System.Windows.Forms.Timer();
                timer.Interval = 100;  // Polling interval to check the thread status
                timer.Tick += (s, args) =>
                {
                    if (manualReadTagsThread != null && !manualReadTagsThread.IsAlive)
                    {
                        reader.StopEPC();
                        Thread.Sleep(5);

                        timer.Stop();  // Stop the timer once the thread finishes
                        manualReadTagsThread = null; // Reset the thread reference
                    }
                };
                timer.Start();

                btnReadTag.Text = "Start Read Tag";
                btnMaskTag.Enabled = true;
                btnUnmaskTag.Enabled = true;
                btnWriteTag.Enabled = true;
                txtMaskEPC.Enabled = true;
                txtWriteEPC.Enabled = true;
            }
        }

        // Thread of Multiple Read Tag in Manual Tab
        private void ManualReadTags(CancellationToken token)
        {
            while (isReadingTag && !token.IsCancellationRequested)
            {
                ReadTags();

                if (token.IsCancellationRequested) return;

                Invoke((MethodInvoker)delegate
                {
                    lbxTag.Items.Clear();
                });

                if (listTags.Count > 0)
                {
                    foreach (TagItem item in listTags)
                    {
                        Invoke((MethodInvoker)delegate
                        {
                            lbxTag.Items.Add(item.EPC);
                            lbxTag.TopIndex = lbxTag.Items.Count - 1;
                        });
                    }
                }
                else
                {
                    Invoke((MethodInvoker)delegate
                    {
                        lbxTag.Items.Clear();
                    });

                    UpdateUILog("【ERROR】 There is no Tag can be read or unknown Tag error!", true);
                }

                Thread.Sleep(5);
            }
        }

        // For handle component FrmTagInitial is Enabled/Disabled
        private void SetCompFrmEnabled(bool flag)
        {
            cbxTagType.Enabled = flag;
            cbxComPort.Enabled = flag;
        }

        // For handle component Tab is Enabled/Disabled
        private void SetCompTabEnabled(bool flag)
        {
            btnRestart.Enabled = flag;
            btnReadTag.Enabled = flag;
            btnClearTagLog.Enabled = flag;
            btnMaskTag.Enabled = flag;
            btnUnmaskTag.Enabled = flag;
            btnWriteTag.Enabled = flag;
            txtWriteEPC.Enabled = flag;
            txtMaskEPC.Enabled = flag;
        }

        // Tab Control
        private void SetTabControl()
        {
            int indexTab = tabControl1.SelectedIndex;

            switch (indexTab)
            {
                case 0:
                    ConnectReader();
                    StartAutoInitialize();

                    break;
                case 1:
                    ConnectReader();

                    break;
            }
        }

        // Automatic find COM Port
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

        // Read Tags Once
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

        // Initialize Tags
        private void InitTags()
        {
            foreach (TagItem item in listTags)
            {
                if (item.EPC == txtInitEPC.Text.Replace(" ", "")) continue;

                SetOutputPower(1, (byte) SrvStatic.MaxPower);

                bool ok = reader.WriteEPC(item.TID, txtInitEPC.Text.Replace(" ", ""));
                string msg;

                if (ok)
                {
                    cnt++;
                    msg = "【SUCCESS】 " + item.TID + " Tag Initialized successful!";
                }
                else
                {
                    msg = "【ERROR】 " + item.TID + " Tag Initialized failed!";
                }

                Invoke((MethodInvoker)(() => UpdateUILog(msg, true)));
                Invoke((MethodInvoker)(() => lblCount.Text = cnt.ToString()));

                SetOutputPower(1, (byte)SrvStatic.MinPower);
            }
        }

        // Shapping Write Tags
        private void ShappingTags()
        {
            if (listTags.Count == 0)
            {
                Invoke((MethodInvoker)(() => UpdateUILog("【ERROR】 There is no Tag can be read or unknown Tag error!", true)));
                return;
            }

            if (listTags.Count > 1)
            {
                Invoke((MethodInvoker)(() => UpdateUILog("【ERROR】 More than One Tags detected! Tag Shapping failed!", true)));
                return;
            }

            foreach (TagItem item in listTags)
            {
                if (item.EPC != INIT_EPC_CODE.Replace(" ", ""))
                {
                    UpdateUILog("【ERROR】 Tag EPC is not equal INIT_EPC_CODE! Please try again!", true);
                    return;
                }

                if (item.EPC == txtWriteEPC.Text.Replace(" ", "")) continue;

                SetOutputPower(1, (byte)SrvStatic.MaxPower);

                bool ok = reader.WriteEPC(item.TID, txtWriteEPC.Text.Replace(" ", ""));
                string msg;

                if (ok)
                {
                    msg = "【SUCCESS】 " + item.TID + " Tag Shapping successful!";
                }
                else
                {
                    msg = "【ERROR】 " + item.TID + " Tag Shapping failed!";
                }

                Invoke((MethodInvoker)(() => UpdateUILog(msg, true)));

                SetOutputPower(1, (byte)SrvStatic.MinPower);
            }
        }
    }
}

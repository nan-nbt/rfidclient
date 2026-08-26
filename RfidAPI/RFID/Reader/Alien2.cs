using BLEDeviceAPI;
using nsAlienRFID2;
using RFID.Command;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UHFAPP;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

// ALFITO
namespace RFID.Reader
{
    public class Alien2 : IReader2
    {
        private clsReader oReader;
        private string _readerPortNm;
        private clsReaderMonitor oReadMonitor;
        private int iTryTime = 0, iMinPower = 11, iMaxPower = 22;

        public void SetSerialPort(string portNm)
        {
            _readerPortNm = portNm;
        }

        public bool Open(int comPort)
        {
            _readerPortNm = "COM" + comPort;
            WriteTime(0, 0, 0);
            bool bolOk = false;
            oReader = new clsReader();
            bolOk = ConnectBySerial();
            SetPower(1,12);
            WriteTime(0, 0, 0);
            return bolOk;
        }

        private bool ConnectBySerial()
        {
            if (oReader == null || !oReader.IsConnected)
            {
                if (String.IsNullOrEmpty(_readerPortNm))
                    _readerPortNm = SearchSerialPort();
                if (String.IsNullOrEmpty(_readerPortNm))
                    return false;
                oReader.SerialPort = _readerPortNm;
                oReader.InitOnCom();
                oReader.Connect();
                if (oReader == null || !oReader.IsConnected)
                {
                    _readerPortNm = null;
                    return false;
                }
            }
            return true;
        }

        public string SearchSerialPort()
        {
            int iPort = 0;
            IReaderInfo[] rs;
            oReadMonitor = new clsReaderMonitor();
            if (String.IsNullOrEmpty(oReadMonitor.CheckComPorts()))
            {
                iPort = oReadMonitor.GetReaderListOnSerial(out rs);
                if (iPort > 0)
                {
                    _readerPortNm = rs[0].IPAddress;
                    return _readerPortNm;
                }
            }
            return "";
        }

        public int WriteTime(int iMinOutP, int iMaxOutP, int iTime)
        {
            iMinPower = iMinOutP == 0 ? 11 : iMinOutP;
            iMaxPower = iMaxOutP == 0 ? 22 : iMaxOutP;
            iTryTime = iTime == 0 ? 3 : iTime;
            return iTryTime;
        }

        public void Close()
        {
            if (oReadMonitor != null)
                oReadMonitor.Dispose();
            if (oReader != null && oReader.IsConnected)
            {
                oReader.AutoModeReset();
                oReader.TagListFormat = "Terse";
                oReader.AcqG2Mask = "0";
                oReader.AutoAction = "Acquire";
                oReader.Disconnect();
                oReader.Dispose();
                oReader = null;
            }


        }

        public UHFTAGInfo GetTag()
        {
            throw new NotImplementedException();
        }

        public bool Inventory()
        {
            throw new NotImplementedException();
        }

        public bool SetEpcAndTidMode(bool onlyEpc)
        {
            throw new NotImplementedException();
        }

        public bool SetPower(byte save, byte uPower)
        {
            return true;
        }

        public bool Stop()
        {
            throw new NotImplementedException();
        }

        public bool WriteEPC(string tid, string newEpc, out string readBackEpc)
        {
            throw new NotImplementedException();
        }

        public bool IsConnected()
        {
            if (oReader != null)
                return oReader.IsConnected;
            return false;
        }

        public string ReadSingleEPC()
        {
            string tag = "";
            if (oReader != null && oReader.IsConnected)
            {
                if (oReader.AutoMode != "ON")
                    oReader.AutoMode = "ON";
                tag = TagFormatByBank(1, oReader.G2Read(GetTagBankByIdx(1), "2", "6"));
            }
            return tag;
        }

        public string TagFormatByBank(int iBank, string tag)
        {
            switch (iBank)
            {
                case 1:
                    if (tag.Length >= 35)
                        tag = tag.Substring(0, 35);//2*12 (字) + 11 (空白)
                    else
                        tag = tag.Substring(0, 23);//2*12 (字)
                    tag = FormatStr(tag);
                    return tag;
                default:
                    return "";
            }
        }

        private string FormatStr(string vPara, int iChar = 2)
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

        private eG2Bank GetTagBankByIdx(int iBank)
        {
            switch (iBank)
            {
                case 1:
                    return eG2Bank.EPC;
                case 2:
                    return eG2Bank.RESERVED;
                case 3:
                    return eG2Bank.TID;
                case 4:
                    return eG2Bank.USER;
                default:
                    return eG2Bank.EPC;
            }
        }

        public string WriteSingleEPC(string curTag, string newEPC)
        {
            string MASK_BANK_IDX = "1";
            string MASK_BITPTR = "32";
            string MASK_BITLEN = "96";

            SetReaderBySingle(ParameterNm.SetAcqG2Mask, new Parameters()
            {
                MEMORY_BANK = MASK_BANK_IDX,
                BITLEN = MASK_BITLEN,
                BITPTR = MASK_BITPTR,
                HEX_BYTES = curTag
            });

            SetReaderBySingle(ParameterNm.AcqG2MaskAction, "Include");

            string result = ProgTagBySingle(1, newEPC);
            return result;
        }

        public string ProgTagBySingle(int iBank, string progCode)
        {
            switch (iBank)
            {
                case 1:
                    oReader.ProgDataUnit = "WORD";
                    progCode = oReader.ProgramEPC(FormatStr(progCode));
                    return FormatStr(progCode);
                default:
                    return "";
            }
        }

        public bool SetReaderBySingle(ParameterNm commmandNm, Parameters classAttr)
        {
            if (oReader != null && oReader.IsConnected)
            {
                switch (commmandNm)
                {
                    case ParameterNm.SetAcqG2Mask:
                        oReader.SetAcqG2Mask(classAttr.MEMORY_BANK, classAttr.BITPTR, classAttr.BITLEN, FormatStr(classAttr.HEX_BYTES));
                        break;
                }
                return true;
            }
            return false;
        }

        public bool SetReaderBySingle(ParameterNm commmandNm, string strAttr)
        {
            if (oReader != null && oReader.IsConnected)
            {
                switch (commmandNm)
                {
                    case ParameterNm.AcqG2MaskAction:
                        oReader.AcqG2MaskAction = strAttr;
                        break;
                    case ParameterNm.TagListFormat:
                        oReader.TagListFormat = strAttr;
                        break;
                    case ParameterNm.AcqG2Mask:
                        oReader.AcqG2Mask = strAttr;
                        break;
                    case ParameterNm.AutoAction:
                        oReader.AutoAction = strAttr;
                        break;
                    case ParameterNm.AutoMode:
                        oReader.AutoMode = strAttr;
                        break;
                    case ParameterNm.ProgDataUnit:
                        oReader.ProgDataUnit = strAttr;
                        break;
                    case ParameterNm.NotifyTime:
                        oReader.NotifyTime = strAttr;
                        break;
                    case ParameterNm.NotifyFormat:
                        oReader.NotifyFormat = strAttr;
                        break;
                    case ParameterNm.NotifyTrigger:
                        oReader.NotifyTrigger = strAttr;
                        break;
                    case ParameterNm.PersistTime:
                        oReader.PersistTime = strAttr;
                        break;
                    case ParameterNm.NotifyMode:
                        oReader.NotifyMode = strAttr;
                        break;
                    case ParameterNm.RSSIFilter:
                        oReader.RSSIFilter = strAttr;
                        break;
                    case ParameterNm.ComTimeOutInterval:
                        oReader.ComTimeOutInterval = string.IsNullOrEmpty(strAttr) ? 5000 : Convert.ToInt32(strAttr);
                        break;
                    case ParameterNm.NetworkTimeout:
                        oReader.NetworkTimeout = strAttr;
                        break;
                    case ParameterNm.RFLevel:
                        oReader.RFLevel = Convert.ToInt32(strAttr);
                        break;
                    case ParameterNm.RFAttenuation:
                        oReader.RFAttenuation = string.IsNullOrEmpty(strAttr) ? 90 : Convert.ToInt32(strAttr);
                        break;
                    case ParameterNm.ProgEPCData:
                        oReader.ProgEPCData = strAttr;
                        break;
                    case ParameterNm.ProgEPCDataInc:
                        oReader.ProgEPCDataInc = strAttr;
                        break;
                    case ParameterNm.NotifyAddress:
                        oReader.NotifyAddress = strAttr;
                        break;
                    case ParameterNm.NotifyHeader:
                        oReader.NotifyHeader = strAttr;
                        break;
                    case ParameterNm.Mask:
                        oReader.Mask = strAttr;
                        break;
                    case ParameterNm.AntennaSequence:
                        int iMaxAntenna = oReader.MaxAntenna;
                        string tempAntenna;
                        string[] arrAntenna;
                        strAttr = strAttr.Trim();
                        tempAntenna = strAttr.Replace(" ", ",");
                        if (tempAntenna.IndexOf(',') != -1)
                        {
                            strAttr = "";
                            arrAntenna = tempAntenna.Split(',');
                            for (int i = 0; i < arrAntenna.Length; i++)
                            {
                                if (Convert.ToInt32(arrAntenna[i]) <= iMaxAntenna)
                                {
                                    strAttr += arrAntenna[i] + " ";
                                }
                            }
                            strAttr = strAttr.Trim();
                        }
                        else if (Convert.ToInt32(strAttr) > iMaxAntenna)
                        {
                            strAttr = Convert.ToString(iMaxAntenna);
                        }

                        if (!String.IsNullOrEmpty(strAttr))
                        {
                            oReader.AntennaSequence = strAttr;
                            oReader.ProgAntenna = strAttr;
                        }
                        break;
                }
                return true;
            }
            return false;
        }
    }
}

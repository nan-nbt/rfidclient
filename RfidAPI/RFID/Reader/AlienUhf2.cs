using BLEDeviceAPI;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml.Linq;
using UHFAPP;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace RFID.Reader
{
    public class AlienUhf2 : IReader2
    {
        private readonly UHFAPI _uhf;

        public AlienUhf2()
        {
            _uhf = UHFAPI.getInstance();
        }

        // m_alfito.it start
        public bool Open(int comPort)
        {
            comPort = AutoFindCom();
            if (comPort == 0) return false;
            bool open = _uhf.Open(comPort);

            if (!open) return false;

            SetPower(1, 12);
            return SetEpcAndTidMode(false);
        }
        // m_alfito.it end

        // old
        public bool TestOpen(int comPort)
        {
            bool open = _uhf.Open(comPort);

            if (!open) return false;

            return SetEpcAndTidMode(false);
        }

        private int AutoFindCom()
        {
            string[] comPort = SerialPort.GetPortNames();
            foreach (var item in comPort)
            {
                int com = Convert.ToInt32(item.ToString().Replace("COM", ""));

                if (TestOpen(com))
                {
                    _uhf.Close();
                    return com;
                }
            }
            return 0;
        }

        public bool SetEpcAndTidMode(bool onlyEpc)
        {
            return _uhf.setEPCAndTIDMode(onlyEpc);
        }

        public bool Inventory()
        {
            return _uhf.Inventory();
        }

        public UHFTAGInfo GetTag()
        {
            return _uhf.uhfGetReceived();
        }

        public bool Stop()
        {
            return _uhf.StopGet();
        }

        public void Close()
        {
            Stop();
            Thread.Sleep(5);
            _uhf.Close();
            Thread.Sleep(5);
            SetPower(1, 0);
        }

        public bool WriteEPC(string tid, string newEpc, out string readBackEpc)
        {
            readBackEpc = null;
            string accessPwd = "00000000";
            byte[] pwd = DataConvert.HexStringToByteArray(accessPwd);
            byte[] filterBuff = DataConvert.HexStringToByteArray(tid);
            byte[] dataBuff = DataConvert.HexStringToByteArray("3400" + newEpc);
            bool success = _uhf.WriteData(
                pwd,
                2, 0, 96, filterBuff,
                1, 1, 7, dataBuff
            );

            if (!success)
            {
                return false;
            }

            //Thread.Sleep(50);

            readBackEpc = _uhf.ReadData(
                pwd,
                2, 0, 96, filterBuff,
                1, 1, 7
            );

            return readBackEpc.Replace(" ", "").Contains(newEpc);
        }

        public bool SetPower(byte save, byte uPower)
        {
            return _uhf.SetPower(save, uPower);
        }

        // m_alfito.it start
        public void SetSerialPort(string portNm)
        {
            throw new NotImplementedException();
        }

        public int WriteTime(int iMinOutP, int iMaxOutP, int iTime)
        {
            throw new NotImplementedException();
        }

        public bool IsConnected()
        {
            throw new NotImplementedException();
        }

        public string ReadSingleEPC()
        {
            string filterData = "";
            string accessPwd = "00000000";

            int filterBank = 1;
            byte[] filterBuff = DataConvert.HexStringToByteArray(filterData);
            int filterPtr = 32;
            int filterLen = 0;

            byte[] pwd = DataConvert.HexStringToByteArray(accessPwd);
            int bank = 1;
            int Ptr = 2;
            int leng = 6;

            string epc = _uhf.ReadData(pwd, (byte)filterBank, filterPtr, filterLen, filterBuff, (byte)bank, Ptr, leng);
            return epc;
        }

        public string WriteSingleEPC(string curTag, string newEPC)
        {
            //string filterData = "";
            //string accessPwd = "00000000";
            //byte[] pwd = DataConvert.HexStringToByteArray(accessPwd);
            //byte[] filterBuff = DataConvert.HexStringToByteArray(filterData);
            //byte[] dataBuff = DataConvert.HexStringToByteArray("3400" + newEPC);
            //bool success = _uhf.WriteData(
            //    pwd,
            //    2, 0, 96, filterBuff,
            //    1, 1, 7, dataBuff
            //);

            //string readBackEpc = _uhf.ReadData(
            //    pwd,
            //    2, 0, 96, filterBuff,
            //    1, 1, 7
            //);

            //if (readBackEpc.Replace(" ", "").Contains(newEPC)) {
            //    return newEPC;
            //} else
            //{
            //    return readBackEpc;
            //}

            string filterData = "";
            string accessPwd = "00000000";

            int filterBank = 1;
            byte[] filterBuff = DataConvert.HexStringToByteArray(filterData);
            int filterPtr = 32;
            int filterLen = 0;

            byte[] pwd = DataConvert.HexStringToByteArray(accessPwd);
            int bank = 1;
            int Ptr = 2;
            int leng = 6;
            byte[] uDatabuf = DataConvert.HexStringToByteArray(newEPC);

            var result = _uhf.WriteData(pwd, (byte)filterBank, filterPtr, filterLen, filterBuff, (byte)bank, Ptr, (byte)leng, uDatabuf);
            return newEPC;

        }
        // m_alfito.it end


    }
}

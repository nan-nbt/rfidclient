using BLEDeviceAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using UHFAPP;

namespace RFID.Reader
{
    public class AlienUhf2 : IReader2
    {
        private readonly UHFAPI _uhf;

        public AlienUhf2()
        {
            _uhf = UHFAPI.getInstance();
        }

        public bool Open(int comPort)
        {
            bool open = _uhf.Open(comPort);

            if (!open) return false;

            return SetEpcAndTidMode(false);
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
            _uhf.Close();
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
    }
}

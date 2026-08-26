using BLEDeviceAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RFID.Reader
{
    public interface IReader2
    {
        bool Open(int comPort);
        bool SetEpcAndTidMode(bool onlyEpc);
        UHFTAGInfo GetTag();
        bool Inventory();
        bool Stop();
        void Close();
        bool WriteEPC(
            string tid,
            string newEpc,
            out string readBackEpc
        );
        bool SetPower(byte save, byte uPower);

        // ALFITO
        void SetSerialPort(string portNm);
        int WriteTime(int iMinOutP, int iMaxOutP, int iTime);
        bool IsConnected();

        string ReadSingleEPC();
        string WriteSingleEPC(string curTag, string newEPC);
        // ALFITO
    }
}

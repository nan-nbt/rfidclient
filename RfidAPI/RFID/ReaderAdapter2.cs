using BLEDeviceAPI;
using RFID.Reader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace RFID.Adapter
{
    public class ReaderAdapter2
    {
        private readonly IReader2 _reader;
        private bool _reading;
        private int _readerType;

        /**
         * Constructor ReaderAdapter2
         **/
        public ReaderAdapter2(IReader2 reader)
        {
            _reader = reader;
        }

        public ReaderAdapter2(ReaderType type)
        {
            _readerType = Convert.ToInt32(type);
            switch (type)
            {
                case ReaderType.ALIEN:
                    _reader = new Alien2();
                    break;
                case ReaderType.ALIEN_UHF:
                    _reader = new AlienUhf2();
                    break;
            }
        }

        /**
         * Method for connect to reader device
         * @params: com
         * @return: true or false
         **/
        public bool Connect(int com)
        {
            return _reader.Open(com);
        }

        //public int GetPort()
        //{

        //}

        /**
         * Method for disconnect to reader device
         * @return: no need return (void)
         **/
        public void Disconnect()
        {
            //_reader.Stop();
            _reader.Close(); 
        }

        /**
         * Method for read once tag info as list
         * @params: durationMs
         * @return: List<UHFTagInfo>
         **/
        public List<UHFTAGInfo> ReadEPC(int durationMs)
        {
            var tags = new List<UHFTAGInfo>();

            if (!_reader.Inventory())
            {
                return tags;
            }

            Thread.Sleep(5);

            _reading = true;
            
            var start = System.Environment.TickCount;

            while (_reading && System.Environment.TickCount - start < durationMs)
            {
                var tag = _reader.GetTag();

                if (tag != null)
                {
                    tags.Add(tag);
                }

                Thread.Sleep(5);
            }

            _reader.Stop();

            Thread.Sleep(5);

            return tags;
        }

        /**
         * Method for write EPC data to Tag
         * @params: tid, epc
         * @return: true or false
         **/
        public bool WriteEPC(string tid, string epc)
        {
            string readBack;
            
            bool result = _reader.WriteEPC(tid, epc, out readBack);
            
            Thread.Sleep(5);

            return result;
        }

        /**
         * Method for stop get info EPC
         * @params:
         * @return:
         **/
        public void StopEPC()
        {
            _reader.Stop();
        }

        /**
         * Method for set reader output power
         * @params: save = 1, power
         * @return: true or false
         **/
        public bool SetPower(byte save, byte power)
        {
            bool result = _reader.SetPower(save, power);

            Thread.Sleep(5);

            return result;
        }

        public void SetSerialPort(string portNm)
        {
            _reader.SetSerialPort(portNm);
        }

        public int WriteTime(int iMinOutP, int iMaxOutP, int iTime)
        {
            return _reader.WriteTime(iMinOutP, iMaxOutP, iTime);
        }

        public bool IsConnected()
        {
            return _reader.IsConnected();
        }

        public string ReadSingleEPC()
        {
            return _reader.ReadSingleEPC();
        }

        public string WriteSingleEPC(string curTag, string newEPC)
        {
            return _reader.WriteSingleEPC(curTag, newEPC);
        }
    }
}

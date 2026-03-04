using BLB_Backend.Models;
using BLB_Backend.Utils;
using Microsoft.EntityFrameworkCore;
using PCSC;
using PCSC.Iso7816;
using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace BLB_Backend.Services
{
    public class NfcService
    {
        private readonly ApiClient _apiClient;
        private readonly ISCardContext _context;
        private readonly string _readerName;
        private readonly byte[] _defaultKey = { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };

        public NfcService(ApiClient apiClient)
        {
            _context = ContextFactory.Instance.Establish(SCardScope.System);
            var readers = _context.GetReaders();
            if (readers == null || readers.Length == 0)
                throw new Exception("No NFC readers found");
            _readerName = readers[0];
            _apiClient = apiClient;
        }

        public async Task<CardData?> ReadCard(byte[]? lastUid)
        {
            using var iso = new IsoReader(_context, _readerName, SCardShareMode.Shared, SCardProtocol.Any, false);

            byte[] uid;
            try
            {
                uid = iso.Transmit(new CommandApdu(IsoCase.Case2Short, iso.ActiveProtocol)
                {
                    CLA = 0xFF,
                    INS = 0xCA,
                    P1 = 0x00,
                    P2 = 0x00,
                    Le = 0x00
                }).GetData();
            }
            catch (PCSC.Exceptions.RemovedCardException)
            {
                return null;
            }

            if (lastUid != null && ByteExtensions.AreEqual(uid, lastUid))
                return null;

            var asciiData = new StringBuilder();
            for (int sector = 1; sector <= 15; sector++)
            {
                int block = sector * 4;
                if (!Authenticate(iso, block)) continue;
                for (int b = block; b < block + 3; b++)
                {
                    var data = ReadBlock(iso, b);
                    if (data != null) asciiData.Append(Encoding.ASCII.GetString(data));
                }
            }

            var text = asciiData.ToString().Trim('\0');
            var cardData = new CardData
            {
                Uid = BitConverter.ToString(uid),
                Data = ParseFields(text)
            };

            Console.WriteLine($"Card Read: {cardData.Uid}");

            var readEvent = new TblReadEvent
            {
                REventDateTime = DateTime.UtcNow,   // or local time
                LibraryID = null,                   // fill in if you have a library ID
                Successful = true,
                App = null,                         // fill if you track app ID
                AppMode = null,
                NodeAddress = null,                  // optional: could be reader name or IP
                NodeArchitecture = null,
                TagUID = null,                        // or some meaningful value
                NodeOS = null,
                ObjectID = cardData.Uid           // save UID in ObjectID column
            };

            try
            {
                await _apiClient.SendReadEventAsync(readEvent);
                Console.WriteLine("Sent to cloud");
            }
            catch (Exception ex)
            {
                Console.WriteLine("API ERROR:");
                Console.WriteLine(ex.ToString());
            }

            return cardData;
        }

        private bool Authenticate(IsoReader iso, int block)
        {
            iso.Transmit(new CommandApdu(IsoCase.Case3Short, iso.ActiveProtocol)
            {
                CLA = 0xFF,
                INS = 0x82,
                P1 = 0x00,
                P2 = 0x00,
                Data = _defaultKey
            });

            var resp = iso.Transmit(new CommandApdu(IsoCase.Case3Short, iso.ActiveProtocol)
            {
                CLA = 0xFF,
                INS = 0x86,
                P1 = 0x00,
                P2 = 0x00,
                Data = new byte[] { 0x01, 0x00, (byte)block, 0x60, 0x00 }
            });

            return resp.SW1 == 0x90;
        }

        private byte[]? ReadBlock(IsoReader iso, int block)
        {
            var resp = iso.Transmit(new CommandApdu(IsoCase.Case2Short, iso.ActiveProtocol)
            {
                CLA = 0xFF,
                INS = 0xB0,
                P1 = 0x00,
                P2 = (byte)block,
                Le = 0x10
            });
            return resp.SW1 == 0x90 ? resp.GetData() : null;
        }

        private Dictionary<string, string> ParseFields(string data)
        {
            var dict = new Dictionary<string, string>();
            var parts = data.Split('|', StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length - 1; i += 2)
                dict[parts[i]] = parts[i + 1];
            return dict;
        }
    }
}
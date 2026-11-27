using System;

namespace YMH219_ChatApp
{
    public class ChatMesaji
    {
        public string Gonderen { get; set; }
        public string Icerik { get; set; }
        public string Zaman { get; set; }

        public ChatMesaji(string gonderen, string icerik)
        {
            Gonderen = gonderen;
            Icerik = icerik;
            Zaman = DateTime.Now.ToString("HH:mm:ss");
        }
        public string Formatla()
        {
            return $"[{Zaman}] {Gonderen}: {Icerik}";
        }
    }
}
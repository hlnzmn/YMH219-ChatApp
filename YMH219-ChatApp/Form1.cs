using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_ChatApp
{
    public partial class Form1 : Form
    {
        TcpListener sunucu;
        TcpClient istemci;
        StreamReader okuyucu;
        StreamWriter yazici;
        List<StreamWriter> bagliIstemciYazicilari = new List<StreamWriter>();
        bool bagliMi = false;
        bool sunucuMu = false;

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false; 
        }

        private async void btnSunucuBaslat_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(txtPort.Text);
                sunucu = new TcpListener(IPAddress.Any, port);
                sunucu.Start();

                sunucuMu = true;
                bagliMi = true;

                lblDurum.Text = "Durum: Sunucu Aktif (Port " + port + ")";
                lblDurum.ForeColor = Color.Green;
                btnSunucuBaslat.Enabled = false;
                btnBaglan.Enabled = false;
                btnKes.Enabled = true;
                btnGonder.Enabled = true;

                lstMesajlar.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] Sunucu başlatıldı, istemci bekleniyor...");

                await Task.Run(() => IstemciKabulEt());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucu başlatılamadı: " + ex.Message);
            }
        }

        private void IstemciKabulEt()
        {
            while (bagliMi && sunucuMu)
            {
                try
                {
                    TcpClient yeniIstemci = sunucu.AcceptTcpClient();
                    StreamReader sr = new StreamReader(yeniIstemci.GetStream());
                    StreamWriter sw = new StreamWriter(yeniIstemci.GetStream()) { AutoFlush = true };

                    string gelenKullanici = sr.ReadLine();
                    string istemciBilgisi = gelenKullanici + " (" + yeniIstemci.Client.RemoteEndPoint + ")";

                    bagliIstemciYazicilari.Add(sw);
                    lstIstemciler.Items.Add(istemciBilgisi);
                    lstMesajlar.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + gelenKullanici + " sohbete katıldı.");

                    Task.Run(() => SunucuMesajDinle(sr, sw, istemciBilgisi));
                }
                catch
                {
                    break;
                }
            }
        }

        private void SunucuMesajDinle(StreamReader sr, StreamWriter sw, string istemciBilgisi)
        {
            try
            {
                while (bagliMi)
                {
                    string mesaj = sr.ReadLine();
                    if (mesaj == null) break;

                    lstMesajlar.Items.Add(mesaj);

                    foreach (StreamWriter digerSw in bagliIstemciYazicilari)
                    {
                        if (digerSw != sw)
                        {
                            digerSw.WriteLine(mesaj);
                        }
                    }
                }
            }
            catch { }
            finally
            {
                bagliIstemciYazicilari.Remove(sw);
                lstIstemciler.Items.Remove(istemciBilgisi);
            }
        }
        private async void btnBaglan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı girin!");
                return;
            }

            try
            {
                int port = int.Parse(txtPort.Text);
                istemci = new TcpClient();
                await istemci.ConnectAsync(txtIp.Text, port);

                okuyucu = new StreamReader(istemci.GetStream());
                yazici = new StreamWriter(istemci.GetStream()) { AutoFlush = true };

                yazici.WriteLine(txtKullaniciAdi.Text);

                bagliMi = true;
                sunucuMu = false;

                lblDurum.Text = "Durum: Sunucuya Bağlandı (" + txtKullaniciAdi.Text + ")";
                lblDurum.ForeColor = Color.Green;
                btnBaglan.Enabled = false;
                btnSunucuBaslat.Enabled = false;
                btnKes.Enabled = true;
                btnGonder.Enabled = true;

                lstMesajlar.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] Sunucuya bağlanıldı.");

                await Task.Run(() => IstemciMesajDinle());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sunucuya bağlanılamadı: " + ex.Message);
            }
        }

        private void IstemciMesajDinle()
        {
            try
            {
                while (bagliMi)
                {
                    string gelenMesaj = okuyucu.ReadLine();
                    if (gelenMesaj == null) break;
                    lstMesajlar.Items.Add(gelenMesaj);
                }
            }
            catch { }
            finally
            {
                if (bagliMi)
                {
                    lstMesajlar.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] Sunucu bağlantısı kesildi.");
                    BaglantiyiSifirla();
                }
            }
        }

        private void btnGonder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMesaj.Text) || !bagliMi) return;

            ChatMesaji yeniMesaj = new ChatMesaji(txtKullaniciAdi.Text, txtMesaj.Text);
            string formatliMesaj = yeniMesaj.Formatla();

            try
            {
                if (sunucuMu)
                {
                    lstMesajlar.Items.Add(formatliMesaj);
                    foreach (StreamWriter sw in bagliIstemciYazicilari)
                    {
                        sw.WriteLine(formatliMesaj);
                    }
                }
                else
                {
                    yazici.WriteLine(formatliMesaj);
                    lstMesajlar.Items.Add(formatliMesaj);
                }

                txtMesaj.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mesaj gönderilemedi: " + ex.Message);
            }
        }

        private void btnKes_Click(object sender, EventArgs e)
        {
            BaglantiyiSifirla();
            lstMesajlar.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] Bağlantı sonlandırıldı.");
        }

        private void BaglantiyiSifirla()
        {
            bagliMi = false;
            try
            {
                if (sunucu != null) sunucu.Stop();
                if (istemci != null) istemci.Close();
            }
            catch { }

            lblDurum.Text = "Durum: Bağlantı Yok";
            lblDurum.ForeColor = Color.Red;
            btnSunucuBaslat.Enabled = true;
            btnBaglan.Enabled = true;
            btnKes.Enabled = false;
            btnGonder.Enabled = false;
            lstIstemciler.Items.Clear();
        }
    }
}
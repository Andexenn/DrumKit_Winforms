using BTQT.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NAudio.Wave;
using System.IO;

namespace BTQT
{
    public partial class Form1 : Form
    {
        private SoundPlayer player;
        private Color originalColor = Color.White;
        private Color targetColor = Color.Yellow;
        private Button animatingButton = null;
        private int animationStep = 0;
        private bool growing = true;
        private Size originalSize;
        private IWavePlayer output;
        private WaveChannel32 volumeChannel;
        private float currentVolume = 0.5f; // Volume level from 0.0 to 1.0

        private Dictionary<Keys, int> drumCount = new Dictionary<Keys, int>() {
            {Keys.A, 0 },
            {Keys.S, 0 },
            {Keys.D, 0 },
            {Keys.F, 0 },
            {Keys.G, 0 },
            {Keys.H, 0 },
            {Keys.J, 0},
            {Keys.K, 0 },
            {Keys.L, 0 }
        };
        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            player = new SoundPlayer();
            this.Text = "Drum Kit";
        }

  

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            eventLog1.WriteEntry($"Key Pressed:{e.KeyCode} at {DateTime.Now}", System.Diagnostics.EventLogEntryType.Information);

            switch (e.KeyCode)
            {
                case Keys.A:
                    TriggerButtonAnimation(this.button1);
                    PlaySound(Resource1.boom);
                    break;
                case Keys.S:
                    TriggerButtonAnimation(this.button2);
                    PlaySound(Resource1.clap);
                    break;
                case Keys.D:
                    TriggerButtonAnimation(this.button3);
                    PlaySound(Resource1.hihat);
                    break;
                case Keys.F:
                    TriggerButtonAnimation(this.button4);
                    PlaySound(Resource1.kick);
                    break;
                case Keys.G:
                    TriggerButtonAnimation(this.button5);
                    PlaySound(Resource1.openhat); 
                    break;
                case Keys.H:
                    TriggerButtonAnimation(this.button6);
                    PlaySound(Resource1.ride);
                    break;
                case Keys.J:
                    TriggerButtonAnimation(this.button7);
                    PlaySound(Resource1.snare);
                    break;
                case Keys.K:
                    TriggerButtonAnimation(this.button8);
                    PlaySound(Resource1.tink);
                    break;
                case Keys.L:
                    TriggerButtonAnimation(this.button9);
                    PlaySound(Resource1.tom);
                    break;
                default:
                    break;
            }

            if (drumCount.ContainsKey(e.KeyCode))
            {
                drumCount[e.KeyCode]++;
                UpdateChart();
            }
        }

        private void PlaySound(System.IO.Stream soundStream)
        {
            if (animatingButton != null)
            {
                animatingButton.FlatAppearance.BorderColor = originalColor;
                animatingButton.Size = originalSize;
            }
            //player.Stop();

            //soundStream.Position = 0;
            //player.Stream = soundStream;

            //player.Play();

            output?.Stop();
            output?.Dispose();
            volumeChannel?.Dispose();

            var ms = new MemoryStream();
            soundStream.Position = 0;
            soundStream.CopyTo(ms);
            ms.Position = 0;

            var reader = new WaveFileReader(ms);
            volumeChannel = new WaveChannel32(reader) { Volume = currentVolume };

            output = new WaveOutEvent();
            output.Init(volumeChannel);
            output.Play();
        }

        private void TriggerButtonAnimation(Button button)
        {
            animatingButton = button;
            originalSize = button.Size;
            animationStep = 0;
            growing = true;

            timer1.Interval = 5;
            timer1.Start();
        }

        private void UpdateChart()
        {
            this.chart1.Series["DrumCount"].Points.Clear();

            foreach (var rec in drumCount)
            {
                chart1.Series["DrumCount"].Points.AddXY(rec.Key.ToString(), rec.Value);
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateChart();  
            if(!System.Diagnostics.EventLog.SourceExists("DrumKit"))
            {
                System.Diagnostics.EventLog.CreateEventSource("DrumKit", "Application");
            }

            eventLog1.Source = "DrumKit";
            eventLog1.Log = "Application";

            //using (var ms = new System.IO.MemoryStream(Resource1.volume_up))
            //{
            //    notifyIcon1.Icon = new Icon(ms);
            //}
            //notifyIcon1.Text = "Tắt âm thanh";
            //notifyIcon1.Visible = true;

            this.trackBar1.Value = (int)(currentVolume * 100);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (animatingButton == null) return;
            animatingButton.FlatAppearance.BorderColor = originalColor;
            animatingButton.Size = originalSize;

            // Calculate border color between original and animation color
            float progress = animationStep / 10f; // total steps: 10 up, 10 down
            int r = (int)(originalColor.R + (targetColor.R - originalColor.R) * progress);
            int g = (int)(originalColor.G + (targetColor.G - originalColor.G) * progress);
            int b = (int)(originalColor.B + (targetColor.B - originalColor.B) * progress);

            animatingButton.FlatAppearance.BorderColor = Color.FromArgb(r, g, b);

            if (growing)
            {
                animatingButton.Size = new Size(animatingButton.Width + 2, animatingButton.Height + 2);
                animationStep++;
                if (animationStep >= 3) growing = false;
            }
            else
            {
                animatingButton.Size = new Size(animatingButton.Width - 2, animatingButton.Height - 2);
                animationStep--;
                if (animationStep <= 0)
                {
                    // Reset everything when done
                    animatingButton.Size = originalSize;
                    animatingButton.FlatAppearance.BorderColor = originalColor;
                    animatingButton = null;
                    timer1.Stop();
                }
            }
        }

        private void showChartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.chart1.Visible = true;
        }

        private void hideChartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.chart1.Visible = false;
        }


        private void exportEventLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filePath = "D:\\Downloads\\mylog.txt";
            bool f = false;
            using (var writer = new System.IO.StreamWriter(filePath))
            {   
                foreach (System.Diagnostics.EventLogEntry entry in eventLog1.Entries)
                {
                    if (entry.Source == "DrumKit")
                    {
                        writer.WriteLine($"{entry.TimeGenerated}: {entry.Message}");
                        writer.WriteLine("--------------------------------------------------");
                        f = true;
                    }
                }
            }

            if(f)
                MessageBox.Show("Event log exported to: " + filePath);
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            currentVolume = this.trackBar1.Value / 100f;
            if(volumeChannel != null)
                volumeChannel.Volume = currentVolume;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
        }
    }
}

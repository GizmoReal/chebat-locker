using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Windows;


namespace Chebat_Locker
{
    public partial class Form1 : Form
    {
        private FormBorderStyle backupStyle;
        private FormWindowState backupState;
        private bool isFullscreen = false;
        public Form1()
        {
            this.MaximizeBox = false;
            TopMost = true;
            GoFullscreen(true);
            InitializeComponent();
            DisableTaskManager();
            this.FormClosing += Form1_FormClosing;
            SetAutoStart(true);

        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }
        private void SetAutoStart(bool enable)
        {
            string appName = "WinFormsApp1";
            string exePath = Application.ExecutablePath;

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
            {
                if (key == null) return;

                if (enable)
                {
                    key.SetValue(appName, $"\"{exePath}\"");
                }
                else
                {
                    key.DeleteValue(appName, false);
                }
            }
        }
        protected override void WndProc(ref Message m)
        {
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020;

            if (m.Msg == WM_SYSCOMMAND && (m.WParam.ToInt32() & 0xFFF0) == SC_MINIMIZE)
            {
                return;
            }

            base.WndProc(ref m);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "12344321111") // код от винлокера
            {
                Application.Exit();
            }
            else
            {
                MessageBox.Show("fuck you lmao");
            }
        }
        private void DisableTaskManager()
        {
            
            string keyPath = @"Software\Microsoft\Windows\CurrentVersion\Policies\System";

            RegistryKey key = Registry.CurrentUser.CreateSubKey(keyPath);

            key.SetValue("DisableTaskMgr", 1);

            key.Close();
        }
        private void GoFullscreen(bool on)
        {
            if (on)
            {
                backupStyle = this.FormBorderStyle;
                backupState = this.WindowState;

                this.FormBorderStyle = FormBorderStyle.None;
                this.WindowState = FormWindowState.Maximized;
                this.TopMost = true;
                isFullscreen = true;
            }
        }


    }
}

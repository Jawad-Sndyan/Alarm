using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Reflection;
using System.Windows.Forms;

namespace Alarm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        DateTime currentTime;

        private void Form1_Load(object sender, EventArgs e)
        {
            CB_AM_PM.SelectedIndex = 0;
            CB_Hours.SelectedIndex = 11;
            CB_Min.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string SelectedTime = (monthCalendar.SelectionStart.ToString("M/dd/yyyy") + " " + CB_Hours.Text + ":" + CB_Min.Text + " " + CB_AM_PM.Text).Trim();
            ListViewItem item = new ListViewItem(SelectedTime);
            item.Tag = SelectedTime;
            item.ImageIndex = 0;
            listView1.Items.Add(item);

            MessageBox.Show($"Added alarm: '{SelectedTime}'");
            monthCalendar.Focus();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count > 0 && listView1.SelectedItems.Count > 0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
        }
        private void listView1_ItemCheck(object sender, ItemCheckedEventArgs e)
        {
            timer1.Start();

            ListViewItem item = listView1.Items[e.Item.Index];
            if (item.Checked)
            {
                item.ImageIndex = 1;
            }
            else
            {
                item.ImageIndex = 0;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            currentTime = DateTime.Now;
            string currentTimeString = currentTime.ToString("M/dd/yyyy h:mm tt").Trim();

            foreach (ListViewItem item in listView1.Items)
            {
                if (item.Checked && item.Tag != null)
                {
                    string alarmTime = item.Tag.ToString().Trim();
                    if (currentTimeString == alarmTime)
                    {
                        notifyIcon1.Icon = SystemIcons.Application;
                        notifyIcon1.BalloonTipIcon = ToolTipIcon.Warning;
                        notifyIcon1.BalloonTipTitle = "Alarm Notification";
                        notifyIcon1.BalloonTipText = $"Alarm time reached: {alarmTime}";
                        notifyIcon1.ShowBalloonTip(5000);
                        item.Checked = false;
                        item.ImageIndex = 0;
                        timer1.Stop();
                    }
                }
            }
        }


    }
}
namespace Alarm
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.listView1 = new System.Windows.Forms.ListView();
            this.Time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            this.CB_Hours = new System.Windows.Forms.ComboBox();
            this.CB_Min = new System.Windows.Forms.ComboBox();
            this.CB_AM_PM = new System.Windows.Forms.ComboBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.BackColor = System.Drawing.Color.Black;
            this.listView1.CheckBoxes = true;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Time});
            this.listView1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.ForeColor = System.Drawing.Color.White;
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 639);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1080, 545);
            this.listView1.SmallImageList = this.imageList1;
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.List;
            this.listView1.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.listView1_ItemCheck);
            // 
            // Time
            // 
            this.Time.Text = "Time";
            this.Time.Width = 500;
            // 
            // btnAdd
            // 
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(146, 469);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(188, 115);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnRemove.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Black;
            this.btnRemove.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemove.ForeColor = System.Drawing.Color.White;
            this.btnRemove.Location = new System.Drawing.Point(676, 469);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(220, 115);
            this.btnRemove.TabIndex = 3;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            // 
            // monthCalendar
            // 
            this.monthCalendar.BackColor = System.Drawing.Color.Black;
            this.monthCalendar.ForeColor = System.Drawing.Color.White;
            this.monthCalendar.Location = new System.Drawing.Point(28, 58);
            this.monthCalendar.MaxSelectionCount = 1;
            this.monthCalendar.Name = "monthCalendar";
            this.monthCalendar.TabIndex = 5;
            this.monthCalendar.TitleBackColor = System.Drawing.Color.White;
            this.monthCalendar.TitleForeColor = System.Drawing.Color.White;
            this.monthCalendar.TodayDate = new System.DateTime(2025, 8, 28, 0, 0, 0, 0);
            this.monthCalendar.TrailingForeColor = System.Drawing.Color.White;
            // 
            // CB_Hours
            // 
            this.CB_Hours.BackColor = System.Drawing.Color.Black;
            this.CB_Hours.DropDownHeight = 120;
            this.CB_Hours.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Hours.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Hours.ForeColor = System.Drawing.Color.White;
            this.CB_Hours.FormattingEnabled = true;
            this.CB_Hours.IntegralHeight = false;
            this.CB_Hours.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12"});
            this.CB_Hours.Location = new System.Drawing.Point(499, 58);
            this.CB_Hours.MaxDropDownItems = 10;
            this.CB_Hours.Name = "CB_Hours";
            this.CB_Hours.Size = new System.Drawing.Size(168, 69);
            this.CB_Hours.TabIndex = 6;
            // 
            // CB_Min
            // 
            this.CB_Min.BackColor = System.Drawing.Color.Black;
            this.CB_Min.DropDownHeight = 120;
            this.CB_Min.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_Min.ForeColor = System.Drawing.Color.White;
            this.CB_Min.FormattingEnabled = true;
            this.CB_Min.IntegralHeight = false;
            this.CB_Min.Items.AddRange(new object[] {
            "00",
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15",
            "16",
            "17",
            "18",
            "19",
            "20",
            "21",
            "22",
            "23",
            "24",
            "25",
            "26",
            "27",
            "28",
            "29",
            "30",
            "31",
            "32",
            "33",
            "34",
            "35",
            "36",
            "37",
            "38",
            "39",
            "40",
            "41",
            "42",
            "43",
            "44",
            "45",
            "46",
            "47",
            "48",
            "49",
            "50",
            "51",
            "52",
            "53",
            "54",
            "55",
            "56",
            "57",
            "58",
            "59"});
            this.CB_Min.Location = new System.Drawing.Point(706, 58);
            this.CB_Min.MaxDropDownItems = 10;
            this.CB_Min.Name = "CB_Min";
            this.CB_Min.Size = new System.Drawing.Size(168, 69);
            this.CB_Min.TabIndex = 7;
            // 
            // CB_AM_PM
            // 
            this.CB_AM_PM.BackColor = System.Drawing.Color.Black;
            this.CB_AM_PM.DropDownHeight = 100;
            this.CB_AM_PM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CB_AM_PM.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_AM_PM.ForeColor = System.Drawing.Color.White;
            this.CB_AM_PM.FormattingEnabled = true;
            this.CB_AM_PM.IntegralHeight = false;
            this.CB_AM_PM.Items.AddRange(new object[] {
            "PM",
            "AM"});
            this.CB_AM_PM.Location = new System.Drawing.Point(913, 58);
            this.CB_AM_PM.MaxDropDownItems = 10;
            this.CB_AM_PM.Name = "CB_AM_PM";
            this.CB_AM_PM.Size = new System.Drawing.Size(168, 69);
            this.CB_AM_PM.TabIndex = 10;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "ChatGPT Image Aug 28, 2025, 02_47_25 AM.png");
            this.imageList1.Images.SetKeyName(1, "ChatGPT Image Aug 28, 2025, 03_02_36 AM.png");
            // 
            // Form1
            // 
            this.AcceptButton = this.btnAdd;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1104, 1196);
            this.Controls.Add(this.CB_AM_PM);
            this.Controls.Add(this.CB_Min);
            this.Controls.Add(this.CB_Hours);
            this.Controls.Add(this.monthCalendar);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.listView1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alarm";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader Time;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.MonthCalendar monthCalendar;
        private System.Windows.Forms.ComboBox CB_Hours;
        private System.Windows.Forms.ComboBox CB_Min;
        private System.Windows.Forms.ComboBox CB_AM_PM;
        private System.Windows.Forms.ImageList imageList1;
    }
}


namespace TimerClock
{
    partial class TimerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblCurrentTime = new System.Windows.Forms.Label();
            this.lblCurrentDate = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnSetAlarm = new System.Windows.Forms.Button();
            this.dateTimePickerAlarm = new System.Windows.Forms.DateTimePicker();
            this.lblAlarmStatus = new System.Windows.Forms.Label();
            this.lblAlarmTime = new System.Windows.Forms.Label();
            this.btnStopAlarm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblCurrentTime
            // 
            this.lblCurrentTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCurrentTime.Location = new System.Drawing.Point(12, 9);
            this.lblCurrentTime.Name = "lblCurrentTime";
            this.lblCurrentTime.Size = new System.Drawing.Size(360, 70);
            this.lblCurrentTime.TabIndex = 0;
            this.lblCurrentTime.Text = "00:00:00";
            this.lblCurrentTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCurrentDate
            // 
            this.lblCurrentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCurrentDate.Location = new System.Drawing.Point(12, 79);
            this.lblCurrentDate.Name = "lblCurrentDate";
            this.lblCurrentDate.Size = new System.Drawing.Size(360, 30);
            this.lblCurrentDate.TabIndex = 1;
            this.lblCurrentDate.Text = "01.01.2024";
            this.lblCurrentDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnSetAlarm
            // 
            this.btnSetAlarm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnSetAlarm.Location = new System.Drawing.Point(12, 150);
            this.btnSetAlarm.Name = "btnSetAlarm";
            this.btnSetAlarm.Size = new System.Drawing.Size(120, 40);
            this.btnSetAlarm.TabIndex = 2;
            this.btnSetAlarm.Text = "Установить";
            this.btnSetAlarm.UseVisualStyleBackColor = true;
            this.btnSetAlarm.Click += new System.EventHandler(this.btnSetAlarm_Click);
            // 
            // dateTimePickerAlarm
            // 
            this.dateTimePickerAlarm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateTimePickerAlarm.Location = new System.Drawing.Point(138, 156);
            this.dateTimePickerAlarm.Name = "dateTimePickerAlarm";
            this.dateTimePickerAlarm.Size = new System.Drawing.Size(120, 26);
            this.dateTimePickerAlarm.TabIndex = 3;
            this.dateTimePickerAlarm.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dateTimePickerAlarm_KeyDown);
            // 
            // lblAlarmStatus
            // 
            this.lblAlarmStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAlarmStatus.Location = new System.Drawing.Point(12, 200);
            this.lblAlarmStatus.Name = "lblAlarmStatus";
            this.lblAlarmStatus.Size = new System.Drawing.Size(360, 30);
            this.lblAlarmStatus.TabIndex = 4;
            this.lblAlarmStatus.Text = "Будильник: Выключен";
            this.lblAlarmStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAlarmTime
            // 
            this.lblAlarmTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblAlarmTime.Location = new System.Drawing.Point(12, 230);
            this.lblAlarmTime.Name = "lblAlarmTime";
            this.lblAlarmTime.Size = new System.Drawing.Size(360, 30);
            this.lblAlarmTime.TabIndex = 5;
            this.lblAlarmTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStopAlarm
            // 
            this.btnStopAlarm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnStopAlarm.Location = new System.Drawing.Point(264, 150);
            this.btnStopAlarm.Name = "btnStopAlarm";
            this.btnStopAlarm.Size = new System.Drawing.Size(120, 40);
            this.btnStopAlarm.TabIndex = 6;
            this.btnStopAlarm.Text = "Отменить";
            this.btnStopAlarm.UseVisualStyleBackColor = true;
            this.btnStopAlarm.Click += new System.EventHandler(this.btnStopAlarm_Click);
            // 
            // TimerForm
            // 
            this.ClientSize = new System.Drawing.Size(384, 261);
            this.Controls.Add(this.btnStopAlarm);
            this.Controls.Add(this.lblAlarmTime);
            this.Controls.Add(this.lblAlarmStatus);
            this.Controls.Add(this.dateTimePickerAlarm);
            this.Controls.Add(this.btnSetAlarm);
            this.Controls.Add(this.lblCurrentDate);
            this.Controls.Add(this.lblCurrentTime);
            this.Name = "TimerForm";
            this.Text = "Таймер-Часы";
            this.Load += new System.EventHandler(this.TimerForm_Load);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblCurrentTime;
        private System.Windows.Forms.Label lblCurrentDate;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnSetAlarm;
        private System.Windows.Forms.DateTimePicker dateTimePickerAlarm;
        private System.Windows.Forms.Label lblAlarmStatus;
        private System.Windows.Forms.Label lblAlarmTime;
        private System.Windows.Forms.Button btnStopAlarm;
    }
}

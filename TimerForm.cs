
using System;
using System.Media;
using System.Windows.Forms;

namespace TimerClock
{
    public partial class TimerForm : Form
    {
        private DateTime alarmTime;
        private bool alarmSet = false;
        private SoundPlayer alarmSound;

        public TimerForm()
        {
            InitializeComponent();
            alarmSound = new SoundPlayer(); // Можно загрузить свой звук
        }

        private void TimerForm_Load(object sender, EventArgs e)
        {
            // Запускаем таймер для обновления времени
            timer1.Interval = 1000; // 1 секунда
            timer1.Start();

            // Инициализируем время будильника
            dateTimePickerAlarm.Format = DateTimePickerFormat.Custom;
            dateTimePickerAlarm.CustomFormat = "HH:mm:ss";
            dateTimePickerAlarm.ShowUpDown = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Обновляем текущее время
            lblCurrentTime.Text = DateTime.Now.ToString("HH:mm:ss");
            lblCurrentDate.Text = DateTime.Now.ToString("dd.MM.yyyy");

            // Проверяем срабатывание будильника
            CheckAlarm();
        }

        private void CheckAlarm()
        {
            if (alarmSet && DateTime.Now >= alarmTime && DateTime.Now < alarmTime.AddSeconds(1))
            {
                TriggerAlarm();
            }
        }

        private void TriggerAlarm()
        {
            // Проигрываем звук будильника (системный звук)
            SystemSounds.Exclamation.Play();

            // Показываем сообщение
            MessageBox.Show("Будильник! Время: " + alarmTime.ToString("HH:mm:ss"),
                          "Таймер",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);

            // Сбрасываем будильник
            alarmSet = false;
            lblAlarmStatus.Text = "Будильник: Выключен";
            lblAlarmTime.Text = "";
        }

        private void btnSetAlarm_Click(object sender, EventArgs e)
        {
            SetAlarm();
        }

        private void SetAlarm()
        {
            alarmTime = dateTimePickerAlarm.Value;

            // Если выбранное время уже прошло сегодня, устанавливаем на завтра
            if (alarmTime.TimeOfDay <= DateTime.Now.TimeOfDay)
            {
                alarmTime = alarmTime.AddDays(1);
            }

            alarmSet = true;

            lblAlarmStatus.Text = "Будильник: Включен";
            lblAlarmTime.Text = "Сработает в: " + alarmTime.ToString("HH:mm:ss");

            MessageBox.Show($"Будильник установлен на {alarmTime:HH:mm:ss}");
        }

        private void btnStopAlarm_Click(object sender, EventArgs e)
        {
            alarmSet = false;
            lblAlarmStatus.Text = "Будильник: Выключен";
            lblAlarmTime.Text = "";
        }

        private void dateTimePickerAlarm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SetAlarm();
            }
        }
    }
}
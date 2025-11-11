

namespace Lab2.WinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            _clock = new Clock(1000);                 // тик раз в секунду
            _clock.SecondTick += Clock_SecondTick;    // подпишемся на событие

            // смещения "город → TimeSpan" считаем относительно ЛОКАЛЬНОГО времени ПК.
            // Используем Windows time zone ID, чтобы учесть сезонные сдвиги (DST).
            _clock.AddCity("Moscow", OffsetFromLocalNow("Russian Standard Time"));
            _clock.AddCity("London", OffsetFromLocalNow("GMT Standard Time"));
            _clock.AddCity("Vladivostok", OffsetFromLocalNow("Vladivostok Standard Time"));


        }

        private void Clock_SecondTick(object? sender, EventArgs e)
        {
            if (_clock is null) return;
            txtMoscow.Text = _clock.GetLocalTime("Moscow").ToLongTimeString();
            txtLondon.Text = _clock.GetLocalTime("London").ToLongTimeString();
            txtVladivostok.Text = _clock.GetLocalTime("Vladivostok").ToLongTimeString();
        }

        private static TimeSpan OffsetFromLocalNow(string windowsTimeZoneId)
        {
            var now = DateTime.Now;
            var tz = TimeZoneInfo.FindSystemTimeZoneById(windowsTimeZoneId);
            var toUTC = TimeZoneInfo.Local.GetUtcOffset(now);
            var toTZ = tz.GetUtcOffset(now);
            return toTZ - toUTC; // сдвиг города относительно локального пояса ПК
        }

        private Clock? _clock; // поле появится и инициализируется на шаге с Clock

        private void Start_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Start");
            _clock?.Start();
        }

        private void Stop_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Start");
            _clock?.Stop();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Clock_SecondTick(this, EventArgs.Empty);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab2.WinForms
{
    // 2.1. Делегат по методичке (можно было бы EventHandler, но оставим явный делегат)
    public delegate void SecondTickHandler(object sender, EventArgs e);

    public class Clock
    {
        // 2.2. Событие "каждую секунду"
        public event SecondTickHandler? SecondTick;

        // 2.3. Поля
        private readonly System.Windows.Forms.Timer _timer;                 // WinForms-таймер (тикает на UI-потоке)
        private DateTime _now;                                               // текущее базовое время
        private readonly Dictionary<string, TimeSpan> _offsets =
            new(StringComparer.OrdinalIgnoreCase);                             // имена городов без учёта регистра

        // 2.4. Конструкторы
        public Clock() : this(1000) { }               // по умолчанию 1 секунда
        public Clock(int intervalMs)
        {
            _now = DateTime.Now;                      // база: локальное время машины
            _timer = new System.Windows.Forms.Timer { Interval = intervalMs };
            _timer.Tick += OnTimerTick;
        }

        // 2.5. Публичные методы управления
        public void Start() { if (!_timer.Enabled) _timer.Start(); }
        public void Stop() { if (_timer.Enabled) _timer.Stop(); }

        // 2.6. Работа с городами
        public void AddCity(string name, TimeSpan offset) => _offsets[name] = offset;

        public DateTime GetLocalTime(string city)
        {
            if (!_offsets.TryGetValue(city, out var ofs))
                throw new KeyNotFoundException($"Город '{city}' не добавлен.");
            return _now + ofs;
        }

        // 2.7. Тик таймера → обновить время → поднять событие
        private void OnTimerTick(object? sender, EventArgs e)
        {
            _now = DateTime.Now;
            OnSecondTick();
        }

        // Каноничный способ поднять событие
        protected virtual void OnSecondTick()
            => SecondTick?.Invoke(this, EventArgs.Empty);
            
    }
}

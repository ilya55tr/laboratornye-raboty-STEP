using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace excersise2
{
    public class MyTimer : INotifyPropertyChanged
    {

        private TimeSpan _ts;
        public event PropertyChangedEventHandler PropertyChanged;
        public TimeSpan TimeSpan
        {
            get
            {
                return _ts;
            }
            set
            {
                _ts = value;
                PropertyChanged(this, new PropertyChangedEventArgs("TimeSpan"));
            }
        }

        private DateTime start;

        private TimeSpan stopTime;
        private DispatcherTimer timer;
        public MyTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(1);
            timer.Tick += (s, e) =>
            {
                TimeSpan = stopTime + (DateTime.Now - start);
            };
        }

        public void Start()
        {
            start = DateTime.Now;
            timer.Start();
        }

        public void Reset()
        {
            TimeSpan = TimeSpan.Zero;
            stopTime = TimeSpan.Zero;
        }

        public void Stop()
        {
            if (timer.IsEnabled)
            {
                stopTime += DateTime.Now - start;
                timer.Stop();
            }
        }
    }
}

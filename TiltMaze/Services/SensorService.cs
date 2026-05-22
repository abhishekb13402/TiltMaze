using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;

namespace TiltMaze.Services
{
    public class SensorService
    {
        public event Action<double, double>? OnSensorChanged;

        public void Start()
        {
            if (Accelerometer.Default.IsSupported)
            {
                Accelerometer.Default.ReadingChanged += Accelerometer_ReadingChanged;

                Accelerometer.Default.Start(SensorSpeed.Game);
            }
        }

        public void Stop()
        {
            if (Accelerometer.Default.IsSupported)
            {
                Accelerometer.Default.Stop();

                Accelerometer.Default.ReadingChanged -= Accelerometer_ReadingChanged;
            }
        }

        private void Accelerometer_ReadingChanged(object? sender, AccelerometerChangedEventArgs e)
        {
            double x = e.Reading.Acceleration.X;
            double y = e.Reading.Acceleration.Y;

            OnSensorChanged?.Invoke(x, y);
        }
    }
}
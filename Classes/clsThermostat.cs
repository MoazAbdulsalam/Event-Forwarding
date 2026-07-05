using System;
using System.Collections.Generic;
using System.Text;

namespace TempratureWinForm.Classes
{
    public class clsThermostat
    {
        public class TemperatureEventArgs : EventArgs
        {
            public int Temperature { get; }
            public int LastTemperature { get; }
            public int TemperatureDifferenc { get; }
            public TemperatureEventArgs(int temperature, int LastTemprature)
            {
                Temperature = temperature;
                LastTemperature = LastTemprature;
                TemperatureDifferenc = Math.Abs(Math.Abs(LastTemprature) - Math.Abs(temperature));
            }
        }

        public event EventHandler<TemperatureEventArgs> TemperatureChanged;
        protected virtual void OnTemperatureChanged(TemperatureEventArgs e)
        {
            TemperatureChanged?.Invoke(this, e);
        }

        int Temperature;
        public clsThermostat()
        {
            Temperature = 0;
        }
        public void SetTemperature(int temp)
        {
            if (Temperature != temp)
            {
                OnTemperatureChanged(new TemperatureEventArgs(temp, Temperature));

                Temperature = temp;
            }

        }

    }
}

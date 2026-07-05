using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TempratureWinForm.Classes;

namespace TempratureWinForm
{
    public partial class ctrlTemprature : UserControl
    {
        //for forwording the temperature selected event to the parent form
        public event Action<int> TemperatureSelected;
        protected virtual void OnTemperatureSelected(int temperature)
        {
            TemperatureSelected?.Invoke(temperature);
        }

        clsThermostat thermostat;

        public ctrlTemprature()
        {
            InitializeComponent();
            thermostat = new clsThermostat();
            thermostat.TemperatureChanged += HandleTemperatureChanged;
            thermostat.TemperatureChanged += DisplayTemperature;

        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            int number;
            if (int.TryParse(txtTemprature.Text, out number))
            {
                number++;
                txtTemprature.Text = number.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid integer temperature.");
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            int number;
            if (int.TryParse(txtTemprature.Text, out number))
            {
                number--;
                txtTemprature.Text = number.ToString();
            }
            else
            {
                MessageBox.Show("Please enter a valid integer temperature.");
            }
        }
        private void HandleTemperatureChanged(object sender, clsThermostat.TemperatureEventArgs e)
        {
            OnTemperatureSelected(e.Temperature);
        }
        public void DisplayTemperature(object sender, clsThermostat.TemperatureEventArgs e)
        {
            lbHistory.Items.Add($" [{DateTime.Now.ToString("T")}] Temperature changed from {e.LastTemperature} to {e.Temperature}. Difference: {e.TemperatureDifferenc}");

        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTemprature.Text))
            {

                thermostat.SetTemperature(int.Parse(txtTemprature.Text));
            }
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            lbHistory.Items.Clear();
        }

        private void txtTemprature_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == '-' && txtTemprature.SelectionStart == 0 && !txtTemprature.Text.Contains('-'))
            {
                return;
            }
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)  )
            {
                e.Handled = true;
                return;
            }
        }
    }
}

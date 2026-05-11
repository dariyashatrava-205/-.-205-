
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BusStation
{
    public partial class Form1 : Form
    {
        class Flight
        {
            public string BusNumber { get; set; }
            public string Departure { get; set; }
            public string Destination { get; set; }
            public string Time { get; set; }
            public double Price { get; set; }
        }

        List<Flight> flights = new List<Flight>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Flight flight = new Flight();

            flight.BusNumber = txtBusNumber.Text;
            flight.Departure = txtDeparture.Text;
            flight.Destination = txtDestination.Text;
            flight.Time = txtTime.Text;
            flight.Price = Convert.ToDouble(txtPrice.Text);

            flights.Add(flight);

            ShowFlights();

            MessageBox.Show("Рейс додано!");

            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxFlights.SelectedIndex != -1)
            {
                flights.RemoveAt(listBoxFlights.SelectedIndex);

                ShowFlights();

                MessageBox.Show("Рейс видалено!");
            }
            else
            {
                MessageBox.Show("Оберіть рейс для видалення!");
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowFlights();
        }

        private void ShowFlights()
        {
            listBoxFlights.Items.Clear();

            foreach (Flight flight in flights)
            {
                listBoxFlights.Items.Add(
                    "Автобус №" + flight.BusNumber +
                    " | З: " + flight.Departure +
                    " | До: " + flight.Destination +
                    " | Час: " + flight.Time +
                    " | Ціна: " + flight.Price + " грн"
                );
            }
        }

        private void ClearFields()
        {
            txtBusNumber.Clear();
            txtDeparture.Clear();
            txtDestination.Clear();
            txtTime.Clear();
            txtPrice.Clear();
        }
    }
}

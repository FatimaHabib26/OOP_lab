using System;
using System.Collections.Generic;
using System.Windows.Forms;
using TransportManagementSystem02.Models;
using TransportManagementSystem02.Repositories;
using TransportManagementSystem02.Utilities;

namespace TransportManagementSystem02
{
    public partial class Form1 : Form
    {
        private readonly BusRepository _busRepository = new BusRepository();
        private int? _selectedBusId = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (statusCombo.Items.Count == 0)
            {
                statusCombo.Items.AddRange(new object[] { "Active", "Inactive", "Maintenance" });
            }

            if (statusCombo.Items.Count > 0 && statusCombo.SelectedIndex == -1)
            {
                statusCombo.SelectedIndex = 0;
            }

            LoadBuses();
        }

        private void LoadBuses()
        {
            try
            {
                List<Bus> buses = _busRepository.GetAllBuses();
                busesGrid.DataSource = null;
                busesGrid.DataSource = buses;
            }
            catch (Exception ex)
            {
                Logger.Log($"Form1 LoadBuses Error: {ex.Message} | {ex.StackTrace}");
                MessageBox.Show("Failed to load buses from the database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryReadBusInputs(out Bus bus, int busId = 0)
        {
            bus = null;

            string busNumber = BusNumber.Text.Trim();
            string routeName = routeBox.Text.Trim();
            string status = statusCombo.SelectedItem?.ToString() ?? "Active";

            if (string.IsNullOrWhiteSpace(busNumber) || string.IsNullOrWhiteSpace(routeName))
            {
                MessageBox.Show("Please enter both Bus Number and Route Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(totalSeatsBox.Text.Trim(), out int totalSeats) || totalSeats <= 0)
            {
                MessageBox.Show("Please enter a valid number (> 0) for Total Seats.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(availableSeatsBox.Text.Trim(), out int availableSeats) || availableSeats < 0 || availableSeats > totalSeats)
            {
                MessageBox.Show("Available Seats must be between 0 and Total Seats.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            bus = new Bus
            {
                BusId = busId,
                BusNumber = busNumber,
                RouteName = routeName,
                TotalSeats = totalSeats,
                AvailableSeats = availableSeats,
                Status = status
            };

            return true;
        }

        private Bus GetSelectedBusFromGrid()
        {
            if (busesGrid.CurrentRow == null || busesGrid.CurrentRow.Index < 0)
            {
                return null;
            }

            return busesGrid.CurrentRow.DataBoundItem as Bus;
        }

        private void PopulateInputsFromBus(Bus bus)
        {
            _selectedBusId = bus.BusId;
            BusNumber.Text = bus.BusNumber;
            routeBox.Text = bus.RouteName;
            totalSeatsBox.Text = bus.TotalSeats.ToString();
            availableSeatsBox.Text = bus.AvailableSeats.ToString();

            if (statusCombo.Items.Contains(bus.Status))
            {
                statusCombo.SelectedItem = bus.Status;
            }
            else if (statusCombo.Items.Count > 0)
            {
                statusCombo.SelectedIndex = 0;
            }
        }

        private void busesGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                {
                    return;
                }

                Bus selectedBus = GetSelectedBusFromGrid();
                if (selectedBus != null)
                {
                    PopulateInputsFromBus(selectedBus);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Form1 busesGrid_CellClick Error: {ex.Message} | {ex.StackTrace}");
                MessageBox.Show("Could not load the selected bus details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void addBusBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryReadBusInputs(out Bus bus))
                {
                    return;
                }

                bool added = _busRepository.AddBus(bus);
                if (added)
                {
                    MessageBox.Show("Bus added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadBuses();
                }
                else
                {
                    MessageBox.Show("Could not save the bus. Please check the log file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Form1 addBusBtn_Click Error: {ex.Message} | {ex.StackTrace}");
                MessageBox.Show("An unexpected error occurred. Details have been written to the log.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void updateBusBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedBusId == null)
                {
                    MessageBox.Show("Please select a bus from the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryReadBusInputs(out Bus bus, _selectedBusId.Value))
                {
                    return;
                }

                bool updated = _busRepository.UpdateBus(bus);
                if (updated)
                {
                    MessageBox.Show("Bus updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadBuses();
                }
                else
                {
                    MessageBox.Show("Could not update the bus. Please check the log file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Form1 updateBusBtn_Click Error: {ex.Message} | {ex.StackTrace}");
                MessageBox.Show("An unexpected error occurred while updating. Details have been written to the log.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deleteBusBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedBusId == null)
                {
                    MessageBox.Show("Please select a bus from the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete the selected bus?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                bool deleted = _busRepository.DeleteBus(_selectedBusId.Value);
                if (deleted)
                {
                    MessageBox.Show("Bus deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadBuses();
                }
                else
                {
                    MessageBox.Show("Could not delete the bus. Please check the log file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Form1 deleteBusBtn_Click Error: {ex.Message} | {ex.StackTrace}");
                MessageBox.Show("An unexpected error occurred while deleting. Details have been written to the log.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bookSeatBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Bus selectedBus = GetSelectedBusFromGrid();
                if (selectedBus == null && _selectedBusId == null)
                {
                    MessageBox.Show("Please select a bus from the table to book a seat.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Bus targetBus = selectedBus ?? new Bus
                {
                    BusId = _selectedBusId.Value,
                    BusNumber = BusNumber.Text.Trim(),
                    RouteName = routeBox.Text.Trim(),
                    TotalSeats = int.TryParse(totalSeatsBox.Text.Trim(), out int ts) ? ts : 0,
                    AvailableSeats = int.TryParse(availableSeatsBox.Text.Trim(), out int av) ? av : 0,
                    Status = statusCombo.SelectedItem?.ToString() ?? "Active"
                };

                if (targetBus.AvailableSeats <= 0)
                {
                    MessageBox.Show("No seats available on this bus.", "Fully Booked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                targetBus.AvailableSeats -= 1;

                bool updated = _busRepository.UpdateBus(targetBus);
                if (updated)
                {
                    MessageBox.Show("Seat booked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBuses();
                    PopulateInputsFromBus(targetBus);
                }
                else
                {
                    MessageBox.Show("Could not book the seat. Please check the log file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Form1 bookSeatBtn_Click Error: {ex.Message} | {ex.StackTrace}");
                MessageBox.Show("An unexpected error occurred while booking a seat. Details have been written to the log.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            LoadBuses();
        }

        private void ClearInputs()
        {
            _selectedBusId = null;
            BusNumber.Clear();
            routeBox.Clear();
            totalSeatsBox.Clear();
            availableSeatsBox.Clear();
            if (statusCombo.Items.Count > 0)
            {
                statusCombo.SelectedIndex = 0;
            }
            BusNumber.Focus();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void U6(object sender, EventArgs e)
        {

        }
    }
}

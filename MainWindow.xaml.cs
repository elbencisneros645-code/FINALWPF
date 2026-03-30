using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LIst_of_Online_Games
{
    public partial class MainWindow : Window
    {
        string[] employeeNames = new string[100];
        string[] addresses = new string[100];
        string[] departments = new string[100];
        string[] employmentTypes = new string[100];

        int count = 0; // tracks actual data count

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                comboBoxDepartment.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (count >= 100)
            {
                MessageBox.Show("Array is full!");
                return;
            }

            string employmentType = "";
            if (rbFullTime.IsChecked == true)
                employmentType = "Full-Time";
            else if (rbPartTime.IsChecked == true)
                employmentType = "Part-Time";

            string department = (comboBoxDepartment.SelectedItem as ComboBoxItem)?.Content.ToString();

            //  Store using counter (NO resizing)
            employeeNames[count] = txtEmployeeName.Text;
            addresses[count] = txtAddress.Text;
            departments[count] = department;
            employmentTypes[count] = employmentType;

            count++; // increase count

            RefreshDataGrid();
            ClearFields();
        }

        private void RefreshDataGrid()
        {
            var data = employeeNames
                .Take(count) //  only show actual data
                .Select((name, i) => new
                {
                    EmployeeName = name,
                    Address = addresses[i],
                    Department = departments[i],
                    EmploymentType = employmentTypes[i]
                })
                .ToList();

            dataGrid.ItemsSource = null;
            dataGrid.ItemsSource = data;
        }

        private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGrid.SelectedIndex >= 0)
            {
                int i = dataGrid.SelectedIndex;

                txtEmployeeName.Text = employeeNames[i];
                txtAddress.Text = addresses[i];

                foreach (ComboBoxItem item in comboBoxDepartment.Items)
                {
                    if (item.Content.ToString() == departments[i])
                    {
                        comboBoxDepartment.SelectedItem = item;
                        break;
                    }
                }

                if (employmentTypes[i] == "Full-Time")
                    rbFullTime.IsChecked = true;
                else
                    rbPartTime.IsChecked = true;

                btnDeleteData.IsEnabled = true;
            }
        }

        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            int i = dataGrid.SelectedIndex;

            if (i >= 0)
            {
                // shift values left
                for (int j = i; j < count - 1; j++)
                {
                    employeeNames[j] = employeeNames[j + 1];
                    addresses[j] = addresses[j + 1];
                    departments[j] = departments[j + 1];
                    employmentTypes[j] = employmentTypes[j + 1];
                }

                count--; // reduce count

                RefreshDataGrid();
                ClearFields();
                btnDeleteData.IsEnabled = false;
            }
        }

        private void ClearFields()
        {
            txtEmployeeName.Clear();
            txtAddress.Clear();
            comboBoxDepartment.SelectedIndex = -1;
            rbFullTime.IsChecked = false;
            rbPartTime.IsChecked = false;
            dataGrid.SelectedItem = null;
        }
    }
}
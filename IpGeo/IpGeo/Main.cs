using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IpGeo
{
    public partial class Main : Form
    {
        private bool mouseDown;
        private Point lastLocation;
        public Main()
        {
            InitializeComponent();

            this.dataGridView1.AutoGenerateColumns = true;
            this.dataGridView1.DataSource =  DatabaseHandler.LoadData("EduReady");

            this.MouseDown += Form_MouseDown;
            this.MouseMove += Form_MouseMove;
            this.MouseUp += Form_MouseUp;

            this.Shown += MainForm_Shown; // Attach the event handler to the Shown event
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            ShowConfirmationDialog();
        }

        private static void ShowConfirmationDialog()
        {
            List<Record> allRecords = DatabaseHandler.GetAllRecords();

            foreach (Record record in allRecords)
            {
                //Record record = DatabaseHandler.GetLastRecord();

                if (record != null)
                {
                    string message = "";
                    string tableName = "";
                    Action<Record> updateOperation = null;

                    if (record.tableName == "GeoIpData")
                    {
                        message = "При оновленні веб орієнтирів на основі даних IT компаній виникла неочікувана помилка! Бажаєте продовжити минулу операцію?";
                        tableName = "GeoIpData";

                        string[] valuesTable = record.lastValue.Split(new string[] { "||" }, StringSplitOptions.None);
                        string type = valuesTable[valuesTable.Length - 1].Trim();
                        if (type == "company") updateOperation = GeoCompContinue;
                        else if (type == "enterprise") updateOperation = GeoEnterContinue;
                        else if (type == "education") updateOperation = GeoEduContinue;
                        else return;
                    }
                    else if (record.tableName == "EduReady")
                    {
                        message = "При оновленні даних навчальних закладів виникла неочікувана помилка! Бажаєте продовжити минулу операцію?";
                        tableName = "EduReady";
                        updateOperation = EduProcederUpdateEduData;
                    }
                    else if (record.tableName == "EnterReady")
                    {
                        message = "При оновленні даних підприємств виникла неочікувана помилка! Бажаєте продовжити минулу операцію?";
                        tableName = "EnterReady";
                        updateOperation = ParserUpdateEnterprisesContinue;
                    }
                    else if (record.tableName == "CompReady")
                    {
                        message = "При оновленні даних IT компаній виникла неочікувана помилка! Бажаєте продовжити минулу операцію?";
                        tableName = "CompReady";
                        updateOperation = CompanyContinue;
                    }
                    else if (record.tableName == "CompRaw")
                    {
                        message = "При оновленні початкових даних IT компаній виникла неочікувана помилка! Бажаєте продовжити минулу операцію?";
                        tableName = "CompRaw";
                        updateOperation = CompanyRawContinue;
                    }

                    if (!string.IsNullOrEmpty(message))
                    {
                        DialogResult result = MessageBox.Show(message, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            if (updateOperation != null)
                            {
                                updateOperation(record);
                            }
                        }
                        else
                        {
                            DatabaseHandler.StatusChange(tableName, "canceled");
                        }
                    }
                }
            }
        }
        private static void GeoEduContinue(Record record)
        {
            EduProceder.WriteGeoIpData_EduContinue(record.lastValue);
        }
        private static void GeoEnterContinue(Record record)
        {
            EnterProceder.WriteGeoIpData_EnterpriseContinue(record.lastValue);
        }
        private static void GeoCompContinue(Record record)
        {
            CompProceder.WriteGeoIpData_CompanyContinue(record.lastValue);
        }
        private static void CompanyContinue(Record record)
        {
            CompProceder.UpdateCompReadyContinue(record.lastValue);
        }
        private static void CompanyRawContinue(Record record)
        {
            CompanyParser.UpdateCompaniesRawContinue(record.lastValue);
        }
        private static void EduProcederUpdateEduData(Record record)
        {
            EduProceder.UpdateEduData(record.lastValue);
        }
        private static void ParserUpdateEnterprisesContinue(Record record)
        {
            EnterprisesParser.UpdateEnterprisesContinue(record.lastValue);
        }


        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            // При нажатии кнопки мыши запоминаем текущую позицию
            mouseDown = true;
            lastLocation = e.Location;
        }

        private void Form_MouseMove(object sender, MouseEventArgs e)
        {
            // Если кнопка мыши нажата, перемещаем форму на величину изменения позиции мыши
            if (mouseDown)
            {
                this.Location = new Point(
                    (this.Location.X - lastLocation.X) + e.X,
                    (this.Location.Y - lastLocation.Y) + e.Y);

                this.Update(); // Обновляем форму, чтобы она обновлялась в реальном времени
            }
        }

        private void Form_MouseUp(object sender, MouseEventArgs e)
        {
            // При отпускании кнопки мыши завершаем перетаскивание
            mouseDown = false;
        }
        private void Main_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private async void button3_Click(object sender, EventArgs e)
        {
            // Show loading animation
            Loader.Visible = true;
            Loader.Image = Properties.Resources.loading;

            try
            {
                label1.Text = "Перегляд підприємств";
                panel3.Location = new Point(0, button3.Location.Y);

                if (panelFunction.Visible || panelFunction.Enabled)
                {
                    panelFunction.Visible = false;
                    panelFunction.Enabled = false;

                    panelData.Visible = true;
                    panelData.Enabled = true;
                }

                // Start loading data asynchronously without blocking the UI thread
                Task<DataTable> loadingTask = Task.Run(() => DatabaseHandler.LoadDataAsync("EnterReady"));

                // Loop to keep the loader animated until the data retrieval completes
                while (!loadingTask.IsCompleted)
                {
                    // Allow the UI thread to handle other tasks while waiting for data to load
                    await Task.Delay(1500);
                    Application.DoEvents();
                }

                // Ensure the data retrieval is completed before attempting to access the result
                DataTable data = await loadingTask;

                dataGridView1.DataSource = data;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Hide loading animation
                Loader.Visible = false;
            }
        }

        public static void CheckAndConvertToCheckBoxColumn(DataGridView dataGridView)
        {
            // Find the first column whose name contains "Match"
            DataGridViewColumn column = dataGridView.Columns
                .Cast<DataGridViewColumn>()
                .FirstOrDefault(c => c.Name.IndexOf("Match", StringComparison.OrdinalIgnoreCase) >= 0);

            if (column != null)
            {
                // Check if the column is not already a CheckBox column
                if (!(column is DataGridViewCheckBoxColumn))
                {
                    // Convert the column into a CheckBox column
                    DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                    checkBoxColumn.HeaderText = column.HeaderText;
                    checkBoxColumn.Name = column.Name;
                    checkBoxColumn.DataPropertyName = column.DataPropertyName;
                    checkBoxColumn.ReadOnly = column.ReadOnly;
                    checkBoxColumn.Visible = column.Visible;

                    int columnIndex = column.Index;

                    // Remove the existing column
                    dataGridView.Columns.RemoveAt(columnIndex);

                    // Insert the CheckBox column in the same position
                    dataGridView.Columns.Insert(columnIndex, checkBoxColumn);
                }
            }
            else
            {
                MessageBox.Show("No column containing 'Match' found.");
            }
        }
        //private void ConfigureDataGridViewColumns(DataTable dataTable)
        //{
        //    dataGridView1.AutoGenerateColumns = false;

        //    foreach (DataColumn column in dataTable.Columns)
        //    {
        //        if (column.DataType == typeof(bool))
        //        {
        //            // For boolean columns, add a DataGridViewCheckBoxColumn
        //            DataGridViewCheckBoxColumn checkboxColumn = new DataGridViewCheckBoxColumn();
        //            checkboxColumn.DataPropertyName = column.ColumnName;
        //            checkboxColumn.HeaderText = column.ColumnName;
        //            dataGridView1.Columns.Add(checkboxColumn);
        //        }
        //        else
        //        {
        //            // For other columns, add a regular column
        //            dataGridView1.Columns.Add(column.ColumnName, column.ColumnName);
        //        }
        //    }

        //    dataGridView1.DataSource = dataTable;
        //}

        private void ConfigureDataGridViewColumnsAndData(DataTable data)
        {
            try
            {
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.Columns.Clear();

                foreach (DataColumn column in data.Columns)
                {
                    if (column.ColumnName.Contains("Match") && column.DataType == typeof(int))
                    {
                        // For int columns with names containing "Match", add a DataGridViewCheckBoxColumn
                        DataGridViewCheckBoxColumn checkboxColumn = new DataGridViewCheckBoxColumn();
                        checkboxColumn.DataPropertyName = column.ColumnName;
                        checkboxColumn.HeaderText = column.ColumnName;
                        dataGridView1.Columns.Add(checkboxColumn);
                    }
                    else
                    {
                        // For other columns or non-int columns with names not containing "Match", add a regular column
                        dataGridView1.Columns.Add(column.ColumnName, column.ColumnName);
                    }
                }

                // Set the DataSource after configuring columns
                dataGridView1.DataSource = data;
            }
            catch (Exception ex)
            {
                // Handle exceptions, show error message, etc.
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button4_Click(object sender, EventArgs e)
        {
            panel3.Location = new Point(0, button4.Location.Y);
            label1.Text = "Взаємодія з БД";
            panelData.Visible = false;
            panelData.Enabled = false;

            panelFunction.Visible = true;
            panelFunction.Enabled = true;

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            // Show loading animation
            Loader.Visible = true;
            Loader.Image = Properties.Resources.loading;

            try
            {
                label1.Text = "Перегляд навчальних закладів";
                panel3.Location = new Point(0, button1.Location.Y);

                if (panelFunction.Visible || panelFunction.Enabled)
                {
                    panelFunction.Visible = false;
                    panelFunction.Enabled = false;

                    panelData.Visible = true;
                    panelData.Enabled = true;
                }

                // Start loading data asynchronously without blocking the UI thread
                Task<DataTable> loadingTask = Task.Run(() => DatabaseHandler.LoadDataAsync("EduReady"));

                // Loop to keep the loader animated until the data retrieval completes
                while (!loadingTask.IsCompleted)
                {
                    // Allow the UI thread to handle other tasks while waiting for data to load
                    await Task.Delay(1500);
                    Application.DoEvents();
                }

                // Ensure the data retrieval is completed before attempting to access the result
                DataTable data = await loadingTask;
                dataGridView1.DataSource = data;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Hide loading animation
                Loader.Visible = false;
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            // Show loading animation
            Loader.Visible = true;
            Loader.Image = Properties.Resources.loading;

            try
            {
                label1.Text = "Перегляд навчальних закладів";
                panel3.Location = new Point(0, button2.Location.Y);

                if (panelFunction.Visible || panelFunction.Enabled)
                {
                    panelFunction.Visible = false;
                    panelFunction.Enabled = false;

                    panelData.Visible = true;
                    panelData.Enabled = true;
                }

                // Start loading data asynchronously without blocking the UI thread
                Task<DataTable> loadingTask = Task.Run(() => DatabaseHandler.LoadDataAsync("CompReady"));

                // Loop to keep the loader animated until the data retrieval completes
                while (!loadingTask.IsCompleted)
                {
                    // Allow the UI thread to handle other tasks while waiting for data to load
                    await Task.Delay(1500);
                    Application.DoEvents();
                }

                // Ensure the data retrieval is completed before attempting to access the result
                DataTable data = await loadingTask;

                dataGridView1.DataSource = data;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Hide loading animation
                Loader.Visible = false;
            }
        }


        private async void button5_Click(object sender, EventArgs e)
        {
            // Show loading animation
            Loader.Visible = true;
            Loader.Image = Properties.Resources.loading;

            try
            {
                label1.Text = "Перегляд веб орієнтирів";
                panel3.Location = new Point(0, button5.Location.Y);

                if (panelFunction.Visible || panelFunction.Enabled)
                {
                    panelFunction.Visible = false;
                    panelFunction.Enabled = false;

                    panelData.Visible = true;
                    panelData.Enabled = true;
                }

                // Start loading data asynchronously without blocking the UI thread
                Task<DataTable> loadingTask = Task.Run(() => DatabaseHandler.LoadDataAsync("GeoIpData"));

                // Loop to keep the loader animated until the data retrieval completes
                while (!loadingTask.IsCompleted)
                {
                    // Allow the UI thread to handle other tasks while waiting for data to load
                    await Task.Delay(1500);
                    Application.DoEvents();
                }

                // Ensure the data retrieval is completed before attempting to access the result
                DataTable data = await loadingTask;

                dataGridView1.DataSource = data;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Hide loading animation
                Loader.Visible = false;
            }
        }



        
    }
}

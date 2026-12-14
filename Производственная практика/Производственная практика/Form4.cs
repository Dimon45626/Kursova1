using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Производственная_практика
{
    public partial class Form4 : Form
    {
        private int выбранныйКодЗаказа = -1;

        public Form4()
        {
            InitializeComponent();

            this.Load += Form4_Load;

            btnSaveDate.Click -= btnSaveDate_Click;
            btnSaveDate.Click += btnSaveDate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnClose.Click -= btnClose_Click;
            btnClose.Click += btnClose_Click;

            dgvOrders.SelectionChanged -= dgvOrders_SelectionChanged;
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
        }

        // =========================================
        // ЗАГРУЗКА ФОРМЫ
        // =========================================
        private void Form4_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "Список заказов";
            dtpDate.Format = DateTimePickerFormat.Long;

            НастроитьТаблицу();
            ЗагрузитьЗаказы();
        }

        // =========================================
        // НАСТРОЙКА ТАБЛИЦЫ
        // =========================================
        private void НастроитьТаблицу()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();

            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToDeleteRows = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.MultiSelect = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OrderID",
                DataPropertyName = "OrderID",
                Visible = false
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OrderNumber",
                HeaderText = "Номер заказа",
                DataPropertyName = "OrderNumber",
                FillWeight = 30
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "OrderDate",
                HeaderText = "Дата",
                DataPropertyName = "OrderDate",
                FillWeight = 30
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ClientName",
                HeaderText = "Клиент",
                DataPropertyName = "ClientName",
                FillWeight = 35
            });

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EmployeeName",
                HeaderText = "Сотрудник",
                DataPropertyName = "EmployeeName",
                FillWeight = 35
            });
        }

        // =========================================
        // ЗАГРУЗКА ЗАКАЗОВ ИЗ ТАБЛИЦЫ Orders
        // =========================================
        private void ЗагрузитьЗаказы()
        {
            try
            {
                using (SqlConnection connection = ПодключениеБД.ПолучитьПодключение())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            o.OrderID,
                            o.OrderNumber,
                            o.OrderDate,

                            LTRIM(RTRIM(
                                ISNULL(c.LastName, '') + ' ' + ISNULL(c.FirstName, '')
                            )) AS ClientName,

                            LTRIM(RTRIM(
                                ISNULL(u.LastName, '') + ' ' + ISNULL(u.FirstName, '')
                            )) AS EmployeeName

                        FROM Orders o
                        LEFT JOIN Clients c ON o.ClientID = c.ClientID
                        LEFT JOIN Users u ON o.UserID = u.UserID
                        ORDER BY o.OrderDate DESC, o.OrderID DESC;
                    ";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable таблица = new DataTable();
                    adapter.Fill(таблица);

                    dgvOrders.DataSource = таблица;
                }

                выбранныйКодЗаказа = -1;

                if (dgvOrders.Rows.Count > 0)
                {
                    dgvOrders.Rows[0].Selected = true;
                    dgvOrders.CurrentCell = dgvOrders.Rows[0].Cells["OrderNumber"];
                    ВыбратьЗаказ();
                }
                else
                {
                    dtpDate.Value = DateTime.Today;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить список заказов.\n\n" + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // ВЫБОР ЗАКАЗА
        // =========================================
        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            ВыбратьЗаказ();
        }

        private void ВыбратьЗаказ()
        {
            if (dgvOrders.CurrentRow == null)
            {
                выбранныйКодЗаказа = -1;
                return;
            }

            object значение = dgvOrders.CurrentRow.Cells["OrderID"].Value;
            if (значение == null || значение == DBNull.Value)
            {
                выбранныйКодЗаказа = -1;
                return;
            }

            выбранныйКодЗаказа = Convert.ToInt32(значение);

            object дата = dgvOrders.CurrentRow.Cells["OrderDate"].Value;
            if (дата != null && дата != DBNull.Value)
            {
                dtpDate.Value = Convert.ToDateTime(дата);
            }
        }

        // =========================================
        // СОХРАНЕНИЕ ДАТЫ
        // =========================================
        private void btnSaveDate_Click(object sender, EventArgs e)
        {
            if (выбранныйКодЗаказа == -1)
            {
                MessageBox.Show("Сначала выберите заказ!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult ответ = MessageBox.Show(
                "Изменить дату выбранного заказа?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ответ != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = ПодключениеБД.ПолучитьПодключение())
                {
                    connection.Open();

                    string query = @"
                        UPDATE Orders
                        SET OrderDate = @Дата
                        WHERE OrderID = @КодЗаказа;
                    ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Дата", SqlDbType.Date).Value = dtpDate.Value.Date;
                        command.Parameters.Add("@КодЗаказа", SqlDbType.Int).Value = выбранныйКодЗаказа;

                        int изменено = command.ExecuteNonQuery();
                        if (изменено == 0)
                        {
                            MessageBox.Show("Заказ не найден.", "Внимание",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            ЗагрузитьЗаказы();
                            return;
                        }
                    }
                }

                MessageBox.Show("Дата заказа успешно изменена!", "Успешно",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ЗагрузитьЗаказы();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить дату заказа.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================
        // УДАЛЕНИЕ ЗАКАЗА
        // =========================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (выбранныйКодЗаказа == -1)
            {
                MessageBox.Show("Выберите заказ для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult ответ = MessageBox.Show(
                "Вы действительно хотите удалить выбранный заказ?\n" +
                "Все его товарные позиции также будут удалены.",
                "Удаление заказа",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (ответ != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = ПодключениеБД.ПолучитьПодключение())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Удаляем состав заказа
                            string queryItems = @"
                                DELETE FROM OrderItems
                                WHERE OrderID = @OrderID;
                            ";

                            using (SqlCommand command = new SqlCommand(queryItems, connection, transaction))
                            {
                                command.Parameters.Add("@OrderID", SqlDbType.Int).Value = выбранныйКодЗаказа;
                                command.ExecuteNonQuery();
                            }

                            // Удаляем сам заказ
                            string queryOrder = @"
                                DELETE FROM Orders
                                WHERE OrderID = @OrderID;
                            ";

                            using (SqlCommand command = new SqlCommand(queryOrder, connection, transaction))
                            {
                                command.Parameters.Add("@OrderID", SqlDbType.Int).Value = выбранныйКодЗаказа;

                                int удалено = command.ExecuteNonQuery();
                                if (удалено == 0)
                                    throw new Exception("Заказ не найден в базе данных.");
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Заказ успешно удалён!", "Успешно",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                выбранныйКодЗаказа = -1;
                ЗагрузитьЗаказы();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ.\n\n" + ex.Message,
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =========================================
        // КНОПКА НАЗАД
        // =========================================
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // =========================================
        // ОСТАЛЬНЫЕ СОБЫТИЯ
        // =========================================
        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void dtpDate_ValueChanged(object sender, EventArgs e) { }
        private void Form4_Load_1(object sender, EventArgs e) { }
    }
}
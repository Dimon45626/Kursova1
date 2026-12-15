
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Производственная_практика
{
    public partial class ФормированиеЗаказа : Form
    {
        private string номерЗаказа;
        private bool обновлениеТаблицы = false;

        public ФормированиеЗаказа()
        {
            InitializeComponent();

            номерЗаказа =
                "ЗК-" + DateTime.Now.ToString("yyyyMMddHHmmss");

            НастроитьТаблицу();
            ПодключитьСобытия();
            ОбновитьЗаказ();
        }

        private void НастроитьТаблицу()
        {
            dgvOrder.DataSource = null;
            dgvOrder.Columns.Clear();

            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.AllowUserToDeleteRows = false;
            dgvOrder.ReadOnly = false;
            dgvOrder.MultiSelect = false;
            dgvOrder.RowHeadersVisible = false;

            dgvOrder.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvOrder.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvOrder.RowTemplate.Height = 75;

            dgvOrder.Columns.Add(new DataGridViewImageColumn
            {
                Name = "Фото",
                HeaderText = "Фото",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                FillWeight = 20,
                ReadOnly = true
            });

            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Наименование",
                HeaderText = "Наименование товара",
                FillWeight = 35,
                ReadOnly = true
            });

            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Цена",
                HeaderText = "Цена",
                FillWeight = 20,
                ReadOnly = true
            });

            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Количество",
                HeaderText = "Количество",
                FillWeight = 18,
                ReadOnly = false
            });

            dgvOrder.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Сумма",
                HeaderText = "Сумма",
                FillWeight = 20,
                ReadOnly = true
            });

            dgvOrder.Columns["Фото"].DefaultCellStyle.NullValue = null;
        }

        private void ПодключитьСобытия()
        {
            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            btnConfirm.Click -= btnConfirm_Click;
            btnConfirm.Click += btnConfirm_Click;

            delete_button.Click -= delete_button_Click;
            delete_button.Click += delete_button_Click;

            dgvOrder.CellValueChanged -=
                dgvOrder_CellValueChanged;

            dgvOrder.CellValueChanged +=
                dgvOrder_CellValueChanged;

            dgvOrder.CurrentCellDirtyStateChanged -=
                dgvOrder_CurrentCellDirtyStateChanged;

            dgvOrder.CurrentCellDirtyStateChanged +=
                dgvOrder_CurrentCellDirtyStateChanged;

            dgvOrder.DataError -= dgvOrder_DataError;
            dgvOrder.DataError += dgvOrder_DataError;
        }

        private void ОбновитьЗаказ()
        {
            обновлениеТаблицы = true;

            try
            {
                dgvOrder.Rows.Clear();

                decimal итог = 0;

                foreach (var товар in Каталогтоваров.МойЗаказ)
                {
                    decimal сумма =
                        товар.Цена * товар.Количество;

                    int индекс = dgvOrder.Rows.Add(
                        товар.Фото,
                        товар.Название + " (" + товар.Порода + ")",
                        товар.Цена.ToString("N2") + " руб.",
                        товар.Количество,
                        сумма.ToString("N2") + " руб."
                    );

                    dgvOrder.Rows[индекс].Tag = товар;

                    итог += сумма;
                }

                lblOrderNumber.Text =
                    "Номер заказа: " + номерЗаказа;

                lblTotal.Text =
                    "Итого: " + итог.ToString("N2") + " руб.";

                btnConfirm.Enabled =
                    Каталогтоваров.МойЗаказ.Count > 0;

                delete_button.Enabled =
                    dgvOrder.Rows.Count > 0;
            }
            finally
            {
                обновлениеТаблицы = false;
            }
        }

        private void dgvOrder_CurrentCellDirtyStateChanged(
            object sender, EventArgs e)
        {
            if (dgvOrder.IsCurrentCellDirty)
            {
                dgvOrder.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvOrder_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (обновлениеТаблицы)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvOrder.Columns[e.ColumnIndex].Name != "Количество")
                return;

            DataGridViewRow строка =
                dgvOrder.Rows[e.RowIndex];

            var товар = строка.Tag as
                Каталогтоваров.ПозицияЗаказа;

            if (товар == null)
                return;

            int количество;

            if (!int.TryParse(
                Convert.ToString(
                    строка.Cells["Количество"].Value),
                out количество) || количество <= 0)
            {
                MessageBox.Show(
                    "Введите корректное количество!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                ОбновитьЗаказ();
                return;
            }

            if (количество > товар.Остаток)
            {
                MessageBox.Show(
                    "На складе недостаточно товара!\n" +
                    "Доступно: " + товар.Остаток,
                    "Недостаточно товара",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                ОбновитьЗаказ();
                return;
            }

            товар.Количество = количество;

            decimal сумма =
                товар.Цена * товар.Количество;

            строка.Cells["Сумма"].Value =
                сумма.ToString("N2") + " руб.";

            ПересчитатьИтог();
        }

        private void ПересчитатьИтог()
        {
            decimal итог = 0;

            foreach (var товар in Каталогтоваров.МойЗаказ)
            {
                итог += товар.Цена * товар.Количество;
            }

            lblTotal.Text =
                "Итого: " + итог.ToString("N2") + " руб.";
        }

        // Удаление выбранного товара отдельной кнопкой
        private void delete_button_Click(
            object sender, EventArgs e)
        {
            if (dgvOrder.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Сначала выберите товар в таблице!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DataGridViewRow строка =
                dgvOrder.SelectedRows[0];

            var товар = строка.Tag as
                Каталогтоваров.ПозицияЗаказа;

            if (товар == null)
                return;

            DialogResult ответ = MessageBox.Show(
                "Удалить выбранный товар из заказа?",
                "Удаление товара",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ответ == DialogResult.Yes)
            {
                Каталогтоваров.МойЗаказ.Remove(товар);

                ОбновитьЗаказ();
            }
        }

        private void btnConfirm_Click(
            object sender, EventArgs e)
        {
            if (Каталогтоваров.МойЗаказ.Count == 0)
            {
                MessageBox.Show(
                    "Ваш заказ пуст!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            decimal итог = 0;

            foreach (var товар in Каталогтоваров.МойЗаказ)
            {
                итог += товар.Цена * товар.Количество;
            }

            DialogResult ответ = MessageBox.Show(
                "Вы действительно хотите оформить заказ?\n\n" +
                "Номер заказа: " + номерЗаказа + "\n" +
                "Итоговая сумма: " +
                итог.ToString("N2") + " руб.",
                "Подтверждение заказа",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ответ != DialogResult.Yes)
                return;

            MessageBox.Show(
                "Заказ оформлен!\n\n" +
                "Номер заказа: " + номерЗаказа + "\n" +
                "Итоговая сумма: " +
                итог.ToString("N2") + " руб.",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Каталогтоваров.МойЗаказ.Clear();

            Close();
        }

        private void btnBack_Click(
            object sender, EventArgs e)
        {
            Close();
        }

        private void dgvOrder_DataError(
            object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void lblOrderNumber_Click(object sender, EventArgs e)
        {
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
        }

        private void ФормированиеЗаказа_Load(
            object sender, EventArgs e)
        {
        }
        private void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Обработчик больше не используется
        }
    }
}

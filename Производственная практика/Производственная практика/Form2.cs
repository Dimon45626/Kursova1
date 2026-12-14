using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Производственная_практика
{
    public partial class Каталогтоваров : Form
    {
        private DataTable таблицаТоваров;
        private Image изображениеЗаглушка;

        public static List<ПозицияЗаказа> МойЗаказ = new List<ПозицияЗаказа>();

        // =========================================
        // ПОЗИЦИЯ ЗАКАЗА
        // =========================================

        public class ПозицияЗаказа
        {
            public string Название { get; set; }
            public string Порода { get; set; }
            public string Категория { get; set; }
            public decimal Цена { get; set; }
            public int Количество { get; set; }
            public int Остаток { get; set; }
            public Image Фото { get; set; }
        }

        // =========================================
        // КОНСТРУКТОР
        // =========================================

        public Каталогтоваров()
        {
            InitializeComponent();
            ПодключитьСобытия();
        }

        private void ПодключитьСобытия()
        {
            Load -= Каталогтоваров_Load;
            Load += Каталогтоваров_Load;

            txtSearch.TextChanged -= txtSearch_TextChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;

            cmbCategory.SelectedIndexChanged -= cmbCategory_SelectedIndexChanged;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

            cmbSort.SelectedIndexChanged -= cmbSort_SelectedIndexChanged;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;

            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            btnMyOrder.Click -= btnMyOrder_Click;
            btnMyOrder.Click += btnMyOrder_Click;

            btnExit.Click -= btnExit_Click;
            btnExit.Click += btnExit_Click;

            dgvProducts.CellDoubleClick -= dgvProducts_CellDoubleClick;
            dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;

            dgvProducts.SelectionChanged -= dgvProducts_SelectionChanged;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
        }

        // =========================================
        // ЗАГРУЗКА ФОРМЫ
        // =========================================

        private void Каталогтоваров_Load(object sender, EventArgs e)
        {
            lblTitle.Text = "Каталог товаров";
            lblUser.Text = "Пользователь: " + Авторизация.ТекущийЛогин;

            numQuantity.Minimum = 1;
            numQuantity.Maximum = 100;
            numQuantity.Value = 1;

            // Создаем картинку-заглушку (или загружаем одну на всех из папки Images)
            изображениеЗаглушка = СоздатьЗаглушку();

            // Загружаем данные из БД
            ЗагрузитьТоварыИзБД();

            // Настраиваем таблицу и фильтры
            НастроитьТаблицу();
            ЗаполнитьФильтры();

            // Применяем фильтры и показываем
            ОбновитьТаблицу();
        }

        // =========================================
        // СОЗДАНИЕ ЗАГЛУШКИ
        // =========================================

        private Image СоздатьЗаглушку()
        {
            string путь = Path.Combine(Application.StartupPath, "Images", "placeholder.png");

            if (File.Exists(путь))
            {
                try
                {
                    using (Image исходное = Image.FromFile(путь))
                    {
                        return new Bitmap(исходное);
                    }
                }
                catch { }
            }

            // Если файла нет, рисуем картинку программно
            Bitmap картинка = new Bitmap(160, 110);
            using (Graphics g = Graphics.FromImage(картинка))
            {
                g.Clear(Color.Gainsboro);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen ручка = new Pen(Color.Gray, 3))
                {
                    g.DrawRectangle(ручка, 53, 20, 54, 42);
                    g.DrawEllipse(ручка, 65, 29, 12, 12);
                    Point[] гора = { new Point(56, 58), new Point(75, 40), new Point(88, 52), new Point(98, 43), new Point(105, 58) };
                    g.DrawLines(ручка, гора);
                }

                using (Font шрифт = new Font("Arial", 11, FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, "Нет фото", шрифт, new Rectangle(0, 72, 160, 25), Color.DimGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
            return картинка;
        }

        // =========================================
        // ЗАГРУЗКА ТОВАРОВ ИЗ БД
        // =========================================

        private void ЗагрузитьТоварыИзБД()
        {
            таблицаТоваров = new DataTable();

            таблицаТоваров.Columns.Add("Фото", typeof(Image));
            таблицаТоваров.Columns.Add("Наименование", typeof(string));
            таблицаТоваров.Columns.Add("Порода дерева", typeof(string));
            таблицаТоваров.Columns.Add("Категория", typeof(string));
            таблицаТоваров.Columns.Add("Цена", typeof(decimal));
            таблицаТоваров.Columns.Add("Остаток", typeof(int));

            // Точные названия столбцов из вашей БД (по скриншоту)
            string запрос = @"
                SELECT
                    p.Name AS Наименование,
                    p.WoodType AS [Порода дерева],
                    c.CategoryName AS Категория,
                    p.Price AS Цена,
                    p.Quantity AS Остаток
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                ORDER BY p.Name;";

            try
            {
                using (SqlConnection соединение = ПодключениеБД.ПолучитьПодключение())
                {
                    соединение.Open();

                    using (SqlCommand команда = new SqlCommand(запрос, соединение))
                    using (SqlDataReader reader = команда.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string наименование = reader["Наименование"] == DBNull.Value ? string.Empty : reader["Наименование"].ToString();
                            string порода = reader["Порода дерева"] == DBNull.Value ? string.Empty : reader["Порода дерева"].ToString();
                            string категория = reader["Категория"] == DBNull.Value ? "Без категории" : reader["Категория"].ToString();
                            decimal цена = reader["Цена"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Цена"]);
                            int остаток = reader["Остаток"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Остаток"]);

                            // Добавляем товар, подставляя единую картинку
                            таблицаТоваров.Rows.Add(
                                изображениеЗаглушка,
                                наименование,
                                порода,
                                категория,
                                цена,
                                остаток);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить товары из базы данных:\n" + ex.Message,
                    "Ошибка БД",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // НАСТРОЙКА ТАБЛИЦЫ
        // =========================================

        private void НастроитьТаблицу()
        {
            dgvProducts.DataSource = null;
            dgvProducts.Columns.Clear();

            dgvProducts.AutoGenerateColumns = true;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.MultiSelect = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.RowTemplate.Height = 85;
            dgvProducts.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
            dgvProducts.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        // =========================================
        // ЗАПОЛНЕНИЕ ФИЛЬТРОВ
        // =========================================

        private void ЗаполнитьФильтры()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Все категории");

            try
            {
                using (SqlConnection соединение = ПодключениеБД.ПолучитьПодключение())
                {
                    соединение.Open();
                    string запрос = "SELECT CategoryName FROM Categories ORDER BY CategoryName;";

                    using (SqlCommand команда = new SqlCommand(запрос, соединение))
                    using (SqlDataReader reader = команда.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader[0] != DBNull.Value)
                            {
                                cmbCategory.Items.Add(reader[0].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить категории:\n" + ex.Message, "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            cmbSort.Items.Clear();
            cmbSort.Items.Add("Без сортировки");
            cmbSort.Items.Add("По названию");
            cmbSort.Items.Add("По возрастанию цены");
            cmbSort.Items.Add("По убыванию цены");

            cmbCategory.SelectedIndex = 0;
            cmbSort.SelectedIndex = 0;
        }

        // =========================================
        // ОБНОВЛЕНИЕ ТАБЛИЦЫ
        // =========================================

        private void ОбновитьТаблицу()
        {
            if (таблицаТоваров == null) return;

            string поиск = txtSearch.Text.Trim();
            string категория = cmbCategory.SelectedItem == null ? "Все категории" : cmbCategory.SelectedItem.ToString();

            IEnumerable<DataRow> товары = таблицаТоваров.AsEnumerable();

            // Поиск
            if (!string.IsNullOrWhiteSpace(поиск))
            {
                товары = товары.Where(row =>
                    row["Наименование"].ToString().IndexOf(поиск, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    row["Порода дерева"].ToString().IndexOf(поиск, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            // Фильтр по категории
            if (категория != "Все категории")
            {
                товары = товары.Where(row => row["Категория"].ToString() == категория);
            }

            // Сортировка
            switch (cmbSort.Text)
            {
                case "По названию":
                    товары = товары.OrderBy(row => row["Наименование"].ToString());
                    break;
                case "По возрастанию цены":
                    товары = товары.OrderBy(row => Convert.ToDecimal(row["Цена"]));
                    break;
                case "По убыванию цены":
                    товары = товары.OrderByDescending(row => Convert.ToDecimal(row["Цена"]));
                    break;
            }

            DataTable результат = таблицаТоваров.Clone();
            foreach (DataRow row in товары)
            {
                результат.ImportRow(row);
            }

            dgvProducts.DataSource = результат;
            НастроитьОтображениеСтолбцов();
            ОбновитьКоличество();
        }

        // =========================================
        // ОТОБРАЖЕНИЕ СТОЛБЦОВ
        // =========================================

        private void НастроитьОтображениеСтолбцов()
        {
            if (dgvProducts.Columns.Contains("Фото"))
            {
                DataGridViewImageColumn фото = dgvProducts.Columns["Фото"] as DataGridViewImageColumn;
                if (фото != null)
                {
                    фото.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    фото.Width = 110;
                    фото.MinimumWidth = 90;
                }
            }

            if (dgvProducts.Columns.Contains("Цена"))
            {
                dgvProducts.Columns["Цена"].DefaultCellStyle.Format = "N2";
            }

            if (dgvProducts.Columns.Contains("Наименование"))
            {
                dgvProducts.Columns["Наименование"].MinimumWidth = 130;
            }

            if (dgvProducts.Columns.Contains("Порода дерева"))
            {
                dgvProducts.Columns["Порода дерева"].MinimumWidth = 100;
            }

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                row.Height = 85;
            }
        }

        // =========================================
        // ОБНОВЛЕНИЕ ДОСТУПНОГО КОЛИЧЕСТВА
        // =========================================

        private void ОбновитьКоличество()
        {
            if (dgvProducts.CurrentRow == null || !dgvProducts.Columns.Contains("Остаток"))
            {
                btnAdd.Enabled = false;
                numQuantity.Enabled = false;
                return;
            }

            object значение = dgvProducts.CurrentRow.Cells["Остаток"].Value;

            if (значение == null || значение == DBNull.Value) return;

            int остаток = Convert.ToInt32(значение);

            if (остаток <= 0)
            {
                numQuantity.Maximum = 1;
                numQuantity.Value = 1;
                btnAdd.Enabled = false;
                numQuantity.Enabled = false;
                return;
            }

            numQuantity.Enabled = true;
            btnAdd.Enabled = true;
            numQuantity.Maximum = остаток;

            if (numQuantity.Value > остаток)
            {
                numQuantity.Value = остаток;
            }
        }

        // =========================================
        // СОБЫТИЯ ФИЛЬТРОВ И ПОИСКА
        // =========================================

        private void txtSearch_TextChanged(object sender, EventArgs e) => ОбновитьТаблицу();
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e) => ОбновитьТаблицу();
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => ОбновитьТаблицу();
        private void dgvProducts_SelectionChanged(object sender, EventArgs e) => ОбновитьКоличество();

        // =========================================
        // ОТКРЫТИЕ КАРТОЧКИ ТОВАРА
        // =========================================

        private void dgvProducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow строка = dgvProducts.Rows[e.RowIndex];

            string название = Convert.ToString(строка.Cells["Наименование"].Value);
            string порода = Convert.ToString(строка.Cells["Порода дерева"].Value);
            string категория = Convert.ToString(строка.Cells["Категория"].Value);
            decimal цена = Convert.ToDecimal(строка.Cells["Цена"].Value);
            int остаток = Convert.ToInt32(строка.Cells["Остаток"].Value);
            Image фото = строка.Cells["Фото"].Value as Image;

            using (Form5 карточка = new Form5(название, порода, категория, цена, остаток, фото))
            {
                карточка.ShowDialog(this);
            }
        }

        // =========================================
        // ДОБАВЛЕНИЕ ТОВАРА В ЗАКАЗ
        // =========================================

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow строка = dgvProducts.CurrentRow;

            string название = Convert.ToString(строка.Cells["Наименование"].Value);
            string порода = Convert.ToString(строка.Cells["Порода дерева"].Value);
            string категория = Convert.ToString(строка.Cells["Категория"].Value);
            decimal цена = Convert.ToDecimal(строка.Cells["Цена"].Value);
            int остаток = Convert.ToInt32(строка.Cells["Остаток"].Value);
            Image фото = строка.Cells["Фото"].Value as Image;

            int количество = (int)numQuantity.Value;

            if (остаток <= 0 || количество > остаток)
            {
                MessageBox.Show("Недостаточно товара на складе!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ПозицияЗаказа позиция = МойЗаказ.FirstOrDefault(x =>
                x.Название == название && x.Порода == порода && x.Категория == категория);

            if (позиция != null)
            {
                if (позиция.Количество + количество > позиция.Остаток)
                {
                    MessageBox.Show("Нельзя добавить больше товара, чем имеется на складе!\nДоступно: " + позиция.Остаток, "Недостаточно товара", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                позиция.Количество += количество;
            }
            else
            {
                МойЗаказ.Add(new ПозицияЗаказа
                {
                    Название = название,
                    Порода = порода,
                    Категория = категория,
                    Цена = цена,
                    Количество = количество,
                    Остаток = остаток,
                    Фото = фото
                });
            }

            MessageBox.Show("Товар добавлен в заказ!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
            numQuantity.Value = 1;
        }

        // =========================================
        // МОЙ ЗАКАЗ
        // =========================================

        private void btnMyOrder_Click(object sender, EventArgs e)
        {
            if (МойЗаказ.Count == 0)
            {
                MessageBox.Show("Ваш заказ пока пуст!", "Мой заказ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (ФормированиеЗаказа форма = new ФормированиеЗаказа())
            {
                форма.ShowDialog(this);
            }
        }

        // =========================================
        // ВЫХОД ИЗ ПРОГРАММЫ
        // =========================================

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult ответ = MessageBox.Show("Вы действительно хотите выйти из программы?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ответ == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // =========================================
        // ПУСТЫЕ ОБРАБОТЧИКИ DESIGNER (нужны, чтобы конструктор не ругался)
        // =========================================

        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblUser_Click(object sender, EventArgs e) { }
        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void lblQuantity_Click(object sender, EventArgs e) { }
        private void numQuantity_ValueChanged(object sender, EventArgs e) { }
    }
}
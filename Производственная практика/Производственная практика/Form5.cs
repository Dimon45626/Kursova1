
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Производственная_практика
{
    public partial class Form5 : Form
    {
        // =====================================
        // ДАННЫЕ ТОВАРА
        // =====================================

        private string названиеТовара;
        private string породаТовара;
        private string категорияТовара;
        private decimal ценаТовара;
        private int остатокТовара;
        private Image фотографияТовара;

        // =====================================
        // ОБЫЧНЫЙ КОНСТРУКТОР
        // =====================================

        public Form5()
        {
            InitializeComponent();

            ПодключитьСобытия();
        }

        // =====================================
        // КОНСТРУКТОР С ДАННЫМИ ТОВАРА
        // =====================================

        public Form5(
            string название,
            string порода,
            string категория,
            decimal цена,
            int остаток,
            Image фото)
        {
            InitializeComponent();

            ПодключитьСобытия();

            названиеТовара = название;
            породаТовара = порода;
            категорияТовара = категория;
            ценаТовара = цена;
            остатокТовара = остаток;
            фотографияТовара = фото;

            ПоказатьИнформациюОТоваре();
        }

        // =====================================
        // ПОДКЛЮЧЕНИЕ СОБЫТИЙ
        // =====================================

        private void ПодключитьСобытия()
        {
            btnBack.Click -= btnBack_Click;
            btnBack.Click += btnBack_Click;

            btnAddToOrder.Click -= btnAddToOrder_Click;
            btnAddToOrder.Click += btnAddToOrder_Click;
        }

        // =====================================
        // ОТОБРАЖЕНИЕ ИНФОРМАЦИИ
        // =====================================

        private void ПоказатьИнформациюОТоваре()
        {
            lblName.Text = названиеТовара;

            lblManufacturer.Text =
                "Производитель: ООО «РСК»";

            lblComposition.Text =
                "Порода дерева: " + породаТовара;

            lblDescription.Text =
                "Категория товара: " + категорияТовара;

            lblPrice.Text =
                "Цена: " + ценаТовара.ToString("N2") + " руб.";

            lblStock.Text =
                "Остаток на складе: " + остатокТовара + " шт.";

            lblSize.Text = "Размер: не указан";

            // Фотография товара
            if (фотографияТовара != null)
            {
                picProduct.Image = фотографияТовара;
                picProduct.SizeMode = PictureBoxSizeMode.Zoom;
            }

            // Настройки выбора количества
            numQuantity.Minimum = 1;
            numQuantity.Maximum = Math.Max(1, остатокТовара);
            numQuantity.Value = 1;

            // Размеры пока не используются
            comboBox1.Items.Clear();
            comboBox1.Enabled = false;

            // Если товара нет на складе
            if (остатокТовара <= 0)
            {
                numQuantity.Enabled = false;
                btnAddToOrder.Enabled = false;
            }
            else
            {
                numQuantity.Enabled = true;
                btnAddToOrder.Enabled = true;
            }
        }

        // =====================================
        // ДОБАВЛЕНИЕ ТОВАРА В ЗАКАЗ
        // =====================================

        private void btnAddToOrder_Click(
            object sender, EventArgs e)
        {
            if (остатокТовара <= 0)
            {
                MessageBox.Show(
                    "Данного товара нет на складе!",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int количество = (int)numQuantity.Value;

            if (количество > остатокТовара)
            {
                MessageBox.Show(
                    "Недостаточно товара на складе!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Ищем товар в текущем заказе
            Каталогтоваров.ПозицияЗаказа позиция =
                Каталогтоваров.МойЗаказ.FirstOrDefault(x =>
                    x.Название == названиеТовара &&
                    x.Порода == породаТовара &&
                    x.Категория == категорияТовара);

            if (позиция != null)
            {
                // Проверяем общее количество
                if (позиция.Количество + количество > остатокТовара)
                {
                    MessageBox.Show(
                        "Вы не можете добавить больше товара, " +
                        "чем имеется на складе!\n\n" +
                        "Доступно: " + остатокТовара +
                        " шт.\nУже в заказе: " +
                        позиция.Количество + " шт.",
                        "Недостаточно товара",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Увеличиваем количество
                позиция.Количество += количество;
            }
            else
            {
                // Создаём новую позицию заказа
                Каталогтоваров.МойЗаказ.Add(
                    new Каталогтоваров.ПозицияЗаказа
                    {
                        Название = названиеТовара,
                        Порода = породаТовара,
                        Категория = категорияТовара,
                        Цена = ценаТовара,
                        Количество = количество
                    });
            }

            MessageBox.Show(
                "Товар успешно добавлен в заказ!",
                "Успешно",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Закрываем карточку
            this.Close();
        }

        // =====================================
        // КНОПКА НАЗАД
        // =====================================

        private void btnBack_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }

        // =====================================
        // СОБЫТИЯ ФОРМЫ И ЭЛЕМЕНТОВ
        // =====================================

        private void Form5_Load(
            object sender, EventArgs e)
        {
        }

        private void picProduct_Click(
            object sender, EventArgs e)
        {
        }

        private void lblName_Click(
            object sender, EventArgs e)
        {
        }

        private void lblManufacturer_Click(
            object sender, EventArgs e)
        {
        }

        private void lblComposition_Click(
            object sender, EventArgs e)
        {
        }

        private void lblPrice_Click(
            object sender, EventArgs e)
        {
        }

        private void lblDescription_Click(
            object sender, EventArgs e)
        {
        }

        private void lblSize_Click(
            object sender, EventArgs e)
        {
        }

        private void comboBox1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
        }

        private void lblQuantity_Click(
            object sender, EventArgs e)
        {
        }

        private void numQuantity_ValueChanged(
            object sender, EventArgs e)
        {
        }

        private void lblStock_Click(
            object sender, EventArgs e)
        {
        }
    }
}

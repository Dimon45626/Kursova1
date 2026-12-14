using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Производственная_практика
{
    public partial class Авторизация : Form
    {
        public static string ТекущийЛогин { get; set; }
        public static string ТекущаяРоль { get; set; }
        public static string ТекущееФИО { get; set; }

        public Авторизация()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.Focus();
                return;
            }

            try
            {
                using (SqlConnection соединение = ПодключениеБД.ПолучитьПодключение())
                {
                    соединение.Open();

                    // Запрос берет Login, LastName, FirstName из Users и RoleName из Roles
                    string запрос = @"
                        SELECT TOP 1
                            u.Login,
                            u.LastName,
                            u.FirstName,
                            r.RoleName
                        FROM Users u
                        INNER JOIN Roles r ON u.RoleID = r.RoleID
                        WHERE u.Login = @Login";

                    using (SqlCommand команда = new SqlCommand(запрос, соединение))
                    {
                        команда.Parameters.AddWithValue("@Login", login);

                        using (SqlDataReader reader = команда.ExecuteReader())
                        {
                            // Если такого логина нет в базе
                            if (!reader.Read())
                            {
                                MessageBox.Show("Пользователь с таким логином не найден!", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtLogin.Clear();
                                txtLogin.Focus();
                                return;
                            }

                            // Формируем ФИО из LastName и FirstName
                            string фамилия = reader["LastName"].ToString().Trim();
                            string имя = reader["FirstName"].ToString().Trim();

                            ТекущееФИО = (фамилия + " " + имя).Trim();
                            ТекущийЛогин = reader["Login"].ToString().Trim();
                            ТекущаяРоль = reader["RoleName"].ToString().Trim();
                        }
                    }
                }

                Form следующаяФорма;

                // Проверяем роль и выбираем нужную форму
                if (ТекущаяРоль == "Авторизованный")
                {
                    // Пользователь -> Форма 2 (каталог)
                    // Примечание: если класс формы называется Каталогтоваров, замените Form2 на Каталогтоваров
                    следующаяФорма = new Каталогтоваров();
                }
                else if (ТекущаяРоль == "Менеджер" || ТекущаяРоль == "Администратор")
                {
                    // Менеджер или Администратор -> Форма 4 (список заказов)
                    следующаяФорма = new Form4();
                }
                else
                {
                    // Остальные роли (например, Неавторизованный, Кладовщик и т.д.)
                    MessageBox.Show("У вас нет доступа к программе!", "Доступ запрещён", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    "Добро пожаловать!\n" +
                    "ФИО: " + ТекущееФИО +
                    "\nЛогин: " + ТекущийЛогин +
                    "\nРоль: " + ТекущаяРоль,
                    "Авторизация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                следующаяФорма.FormClosed += (s, args) => { this.Close(); };
                следующаяФорма.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Пустые методы для конструктора
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblLogin_Click(object sender, EventArgs e) { }
        private void txtLogin_TextChanged(object sender, EventArgs e) { }

        private void Авторизация_Load(object sender, EventArgs e)
        {
            txtLogin.Focus();
        }

        private void Авторизация_Load_1(object sender, EventArgs e)
        {
        }
    }
}
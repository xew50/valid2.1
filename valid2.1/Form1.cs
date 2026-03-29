using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;

namespace Validator2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblAuthor.Text = " работу выполнил Григорьев Илья";
            lblResult.Text = "";
        }

        private void btnApi_Click(object sender, EventArgs e)
        {
            txtFio.Text = "Иванов Иван Иванович";
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            bool result = ValidateFio(txtFio.Text, out string message);

            if (result)
                lblResult.Text = "Успешно: " + message;
            else
                lblResult.Text = "Ошибка: " + message;
        }

        private void btnWord_Click(object sender, EventArgs e)
        {
            try
            {
                bool r1 = ValidateFio("Иванов Иван Иванович", out string m1);
                bool r2 = ValidateFio("Петров Петр", out string m2);
                bool r3 = ValidateFio("", out string m3);
                bool r4 = ValidateFio("иванов Иван Иванович", out string m4);
                bool r5 = ValidateFio("Иванов Иван123 Иванович", out string m5);

                Word.Application wordApp = new Word.Application();
                wordApp.Visible = true;

                Word.Document doc = wordApp.Documents.Add();

                doc.Content.Text =
                    "Отчет по тест-кейсам\n\n" +

                    "Тест-кейс 1: Иванов Иван Иванович\n" +
                    "Результат: " + (r1 ? "Пройден" : "Не пройден") + "\n" +
                    "Сообщение: " + m1 + "\n\n" +

                    "Тест-кейс 2: Петров Петр\n" +
                    "Результат: " + (!r2 ? "Пройден" : "Не пройден") + "\n" +
                    "Сообщение: " + m2 + "\n\n" +

                    "Тест-кейс 3: пустая строка\n" +
                    "Результат: " + (!r3 ? "Пройден" : "Не пройден") + "\n" +
                    "Сообщение: " + m3 + "\n\n" +

                    "Тест-кейс 4: иванов Иван Иванович\n" +
                    "Результат: " + (!r4 ? "Пройден" : "Не пройден") + "\n" +
                    "Сообщение: " + m4 + "\n\n" +

                    "Тест-кейс 5: Иванов Иван123 Иванович\n" +
                    "Результат: " + (!r5 ? "Пройден" : "Не пройден") + "\n" +
                    "Сообщение: " + m5 + "\n\n" +

                    "P.S. работу выполнил Григорьев Илья";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при создании Word: " + ex.Message);
            }
        }

        private bool ValidateFio(string fio, out string message)
        {
            if (string.IsNullOrWhiteSpace(fio))
            {
                message = "ФИО пустое";
                return false;
            }

            string[] parts = fio.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 3)
            {
                message = "ФИО должно состоять из 3 слов";
                return false;
            }

            foreach (string part in parts)
            {
                if (!Regex.IsMatch(part, @"^[А-ЯЁA-Z][а-яёa-zA-Z-]+$"))
                {
                    message = "Ошибка в части: " + part;
                    return false;
                }
            }

            message = "ФИО корректно";
            return true;
        }
    }
}
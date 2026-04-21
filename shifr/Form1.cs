using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace shifr
{
    public partial class Form1 : Form
    {
        private EncryptionAlgorithm selectedAlgorithm = EncryptionAlgorithm.Caesar;

        private enum EncryptionAlgorithm
        {
            Caesar,
            XOR,
            Vigenere,
            Base64,
            SimpleAES
        }

        public Form1()
        {
            InitializeComponent();
            InitializeAlgorithmsComboBox();
            UpdateKeyFieldVisibility();
            UpdateKeyHint();
            ApplyAntiqueStyle(); // применение античного стиля
        }

        private void ApplyAntiqueStyle()
        {
            // Палитра античных цветов
            Color parchment = Color.FromArgb(245, 235, 210);
            Color oldPaper = Color.FromArgb(225, 205, 175);
            Color darkInk = Color.FromArgb(70, 50, 30);
            Color borderColor = Color.FromArgb(150, 120, 90);

            // Фон формы
            this.BackColor = parchment;
            this.ForeColor = darkInk;

            // стиль кнопок
            StyleExistingButtons();
            // 
            // Стилизация  компочей
            foreach (Control control in this.Controls)
            {
                if (control is RichTextBox rtb)
                {
                    rtb.BackColor = oldPaper;
                    rtb.ForeColor = darkInk;
                    rtb.BorderStyle = BorderStyle.FixedSingle;
                    rtb.Font = new Font("Palatino Linotype", 10);
                }
                else if (control is TextBox txt)
                {
                    txt.BackColor = oldPaper;
                    txt.ForeColor = darkInk;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.Font = new Font("Palatino Linotype", 10);
                }
                else if (control is ComboBox cmb)
                {
                    cmb.BackColor = oldPaper;
                    cmb.ForeColor = darkInk;
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.Font = new Font("Palatino Linotype", 10);
                }
                else if (control is System.Windows.Forms.Label lbl) 
                {
                    lbl.ForeColor = darkInk;
                    lbl.BackColor = Color.Transparent;

                    if (lbl.Text.Contains("алгоритм") || lbl.Text.Contains("текст") ||
                        lbl.Text.Contains("результат") || lbl.Text.Contains("ключ"))
                    {
                        lbl.Font = new Font("Garamond", 11, FontStyle.Bold);
                        lbl.ForeColor = Color.FromArgb(205, 170, 100);
                    }
                    else
                    {
                        lbl.Font = new Font("Palatino Linotype", 9, FontStyle.Italic);
                    }
                }
            }
        }

        private void StyleExistingButtons()
        {
            // Настройка стиля для кнопок
            Button[] buttons = { button1, button2, button3, button4 };

            foreach (Button btn in buttons)
            {
                if (btn != null)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = Color.FromArgb(220, 200, 170);
                    btn.ForeColor = Color.FromArgb(70, 50, 30);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(150, 120, 90);
                    btn.FlatAppearance.BorderSize = 2;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 180, 150);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(190, 170, 140);
                    btn.Font = new Font("Garamond", 10, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;

                    // Делает кнопки закругленными
                    btn.Region = CreateRoundedRegion(btn.Width, btn.Height, 15);
                }
            }
        }

      
        private Region CreateRoundedRegion(int width, int height, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(width - radius, 0, radius, radius, 270, 90);
            path.AddArc(width - radius, height - radius, radius, radius, 0, 90);
            path.AddArc(0, height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return new Region(path);
        }

        private void InitializeAlgorithmsComboBox()
        {
      
            comboBox1.Items.AddRange(new string[] {
                "Шифр Цезаря",
                "XOR-шифрование",
                "Шифр Виженера",
                "Base64",
                "Простой AES"
            });
            comboBox1.SelectedIndex = 0;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedAlgorithm = (EncryptionAlgorithm)comboBox1.SelectedIndex;
            UpdateKeyFieldVisibility();
            UpdateKeyHint();
            ApplyKeyRestrictions(); 
        }

        private void UpdateKeyFieldVisibility()
        {
            // Показываем поле для ключа только для тех алгоритмов, где он нужен
            bool showKeyField = selectedAlgorithm != EncryptionAlgorithm.Base64;
            textBox1.Visible = showKeyField;
            label3.Visible = showKeyField; // Label для подсказки
        }
         
        private void UpdateKeyHint()
        {
            // Устанавливаем подсказки для разных алгоритмов в отдельном Label
            string hint = "";
            switch (selectedAlgorithm)
            {
                case EncryptionAlgorithm.Caesar:
                    hint = "Число от 1 до 25 (сдвиг)";
                    break;
                case EncryptionAlgorithm.XOR:
                    hint = "Только латинские буквы, цифры и символы ASCII";
                    break;
                case EncryptionAlgorithm.Vigenere:
                    hint = "Только буквы (латиница и кириллица)";
                    break;
                case EncryptionAlgorithm.SimpleAES:
                    hint = "Пароль любой длины";
                    break;
                default:
                    hint = "Введите ключ";
                    break;
            }
            label3.Text = hint;
        }

        private void ApplyKeyRestrictions()
        {
            
            textBox1.KeyPress -= TextBox1_KeyPress_Digits;
            textBox1.KeyPress -= TextBox1_KeyPress_Latin;
            textBox1.KeyPress -= TextBox1_KeyPress_Letters;

         
            switch (selectedAlgorithm)
            {
                case EncryptionAlgorithm.Caesar:
                    textBox1.KeyPress += TextBox1_KeyPress_Digits;
                    break;
                case EncryptionAlgorithm.XOR:
                    textBox1.KeyPress += TextBox1_KeyPress_Latin;
                    break;
                case EncryptionAlgorithm.Vigenere:
                    textBox1.KeyPress += TextBox1_KeyPress_Letters;
                    break;
                    // Для SimpleAES и Base64 нет ограничений
            }
        }

        // Ограничение: только цифры для Цезаря
        private void TextBox1_KeyPress_Digits(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                ShowTempMessage("Только цифры от 0 до 9");
            }
        }

        // Ограничение: только латиница и ASCII символы для XOR
        private void TextBox1_KeyPress_Latin(object sender, KeyPressEventArgs e)
        {
            // Разрешаем управляющие символы (Backspace, Delete и т.д.)
            if (char.IsControl(e.KeyChar))
                return;

            // Запрещаем кириллицу и другие не-ASCII символы
            if (e.KeyChar > 127)
            {
                e.Handled = true;
                ShowTempMessage("Только латинские буквы и символы ASCII");
            }
        }

        // Ограничение: только буквы для Виженера (без цифр!)
        private void TextBox1_KeyPress_Letters(object sender, KeyPressEventArgs e)
        {
            // Разрешаем управляющие символы (Backspace, Delete и т.д.)
            if (char.IsControl(e.KeyChar))
                return;

           
            if (!char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
                ShowTempMessage("Только буквы (без цифр и символов)");
            }
        }

      
        private void ShowTempMessage(string message)
        {
            label3.Text = message;
            label3.ForeColor = Color.Red;

            
            Timer timer = new Timer();
            timer.Interval = 2000;
            timer.Tick += (s, args) =>
            {
                UpdateKeyHint();
                label3.ForeColor = Color.FromArgb(70, 50, 30);
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private string GetUserKey()
        {
            return textBox1.Text.Trim();
        }

        private int GetCaesarShift()
        {
            if (int.TryParse(GetUserKey(), out int shift) && shift >= 1 && shift <= 25)
            {
                return shift;
            }
            // Если ключ невалидный, используем значение по умолчанию
            MessageBox.Show("Для шифра Цезаря используйте число от 1 до 25. Используется значение по умолчанию: 3");
            return 3;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = richTextBox1.Text.Trim();
                if (string.IsNullOrEmpty(inputText))
                {
                    MessageBox.Show("Введите текст для шифрования!");
                    return;
                }

                string result = "";
                string userKey = GetUserKey();

                switch (selectedAlgorithm)
                {
                    case EncryptionAlgorithm.Caesar:
                        int shift = GetCaesarShift();
                        result = CaesarCipher.Encrypt(inputText, shift);
                        break;
                    case EncryptionAlgorithm.XOR:
                        if (string.IsNullOrEmpty(userKey))
                        {
                            MessageBox.Show("Введите ключ для XOR-шифрования!");
                            return;
                        }
                        
                        if (userKey.Any(c => c > 127))
                        {
                            MessageBox.Show("Для XOR-шифрования используйте только латинские буквы и символы ASCII!", "Ошибка ввода",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        result = XorCipher.EncryptDecrypt(inputText, userKey);
                        break;
                    case EncryptionAlgorithm.Vigenere:
                        if (string.IsNullOrEmpty(userKey))
                        {
                            MessageBox.Show("Введите ключ для шифра Виженера!");
                            return;
                        }
                        // Строгая проверка - только буквы!
                        if (!VigenereCipher.ValidateKey(userKey))
                        {
                            MessageBox.Show("Ключ для шифра Виженера должен содержать ТОЛЬКО буквы (без цифр и символов)!", "Ошибка ввода",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        result = VigenereCipher.Encrypt(inputText, userKey);
                        break;
                    case EncryptionAlgorithm.Base64:
                        result = Base64Cipher.Encode(inputText);
                        break;
                    case EncryptionAlgorithm.SimpleAES:
                        if (string.IsNullOrEmpty(userKey))
                        {
                            MessageBox.Show("Введите пароль для AES шифрования!");
                            return;
                        }
                        result = SimpleAES.Encrypt(inputText, userKey);
                        break;
                }

                richTextBox2.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при шифровании: {ex.Message}\n\nДетали: {ex.InnerException?.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(richTextBox2.Text))
            {
                try
                {
                    Clipboard.SetText(richTextBox2.Text);
                    MessageBox.Show("Текст скопирован в буфер обмена!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при копировании: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Нечего копировать!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            richTextBox2.Clear();
            textBox1.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                string inputText = richTextBox1.Text.Trim();
                if (string.IsNullOrEmpty(inputText))
                {
                    MessageBox.Show("Введите текст для дешифрования!");
                    return;
                }

                string result = "";
                string userKey = GetUserKey();

                switch (selectedAlgorithm)
                {
                    case EncryptionAlgorithm.Caesar:
                        int shift = GetCaesarShift();
                        result = CaesarCipher.Decrypt(inputText, shift);
                        break;
                    case EncryptionAlgorithm.XOR:
                        if (string.IsNullOrEmpty(userKey))
                        {
                            MessageBox.Show("Введите ключ для XOR-дешифрования!");
                            return;
                        }
                        // Дополнительная проверка на сервере
                        if (userKey.Any(c => c > 127))
                        {
                            MessageBox.Show("Для XOR-шифрования используйте только латинские буквы и символы ASCII!", "Ошибка ввода",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        result = XorCipher.EncryptDecrypt(inputText, userKey);
                        break;
                    case EncryptionAlgorithm.Vigenere:
                        if (string.IsNullOrEmpty(userKey))
                        {
                            MessageBox.Show("Введите ключ для шифра Виженера!");
                            return;
                        }
                        // Строгая проверка - только буквы!!
                        if (!VigenereCipher.ValidateKey(userKey))
                        {
                            MessageBox.Show("Ключ для шифра Виженера должен содержать ТОЛЬКО буквы (без цифр и символов)!", "Ошибка ввода",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        result = VigenereCipher.Decrypt(inputText, userKey);
                        break;
                    case EncryptionAlgorithm.Base64:
                        try
                        {
                            result = Base64Cipher.Decode(inputText);
                        }
                        catch (FormatException)
                        {
                            MessageBox.Show("Ошибка: некорректный формат Base64 строки!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        break;
                    case EncryptionAlgorithm.SimpleAES:
                        if (string.IsNullOrEmpty(userKey))
                        {
                            MessageBox.Show("Введите пароль для AES дешифрования!");
                            return;
                        }
                        result = SimpleAES.Decrypt(inputText, userKey);
                        if (result.StartsWith("Ошибка:"))
                        {
                            MessageBox.Show(result, "Ошибка дешифрования",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        break;
                }

                richTextBox2.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при дешифровании: {ex.Message}\n\nДетали: {ex.InnerException?.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // Очистка недопустимых символов при вставке
            if (selectedAlgorithm == EncryptionAlgorithm.XOR)
            {
                string key = textBox1.Text;
                if (!string.IsNullOrEmpty(key) && key.Any(c => c > 127))
                {
                    // Если пользователь ввел кириллицу чмстим поле
                    textBox1.Text = new string(key.Where(c => c <= 127).ToArray());
                    MessageBox.Show("Для XOR-шифрования разрешены только латинские буквы и символы ASCII!",
                        "Ограничение ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (selectedAlgorithm == EncryptionAlgorithm.Vigenere)
            {
                string key = textBox1.Text;
                if (!string.IsNullOrEmpty(key) && key.Any(c => !char.IsLetter(c) && !char.IsControl(c)))
                {
                    // Удаление цифры и символы из ключа Виженера
                    textBox1.Text = new string(key.Where(c => char.IsLetter(c) || char.IsControl(c)).ToArray());
                    MessageBox.Show("Для шифра Виженера разрешены ТОЛЬКО буквы (без цифр и символов)!",
                        "Ограничение ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // МЕНЮ "ФАЙЛ"
        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAboutProgram();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // МЕНЮ "ОПЕРАЦИИ"
        private void шифроватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e); 
        }

        private void дешифроватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button4_Click(sender, e); 
        }

        private void копироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button2_Click(sender, e); 
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            button3_Click(sender, e); 
        }

        // МЕНЮ "СПРАВКА"
        private void руководствоToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowUserGuide();
        }

        private void алгоритмыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowAlgorithmsInfo();
        }

        private void оПрограммеToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ShowAboutProgram();
        }

        // МЕТОДЫ ДЛЯ ОТОБРАЖЕНИЯ ИНФОРМАЦИИ
        private void ShowAboutProgram()
        {
            string aboutText = @"🔐 ШИФРАТОР 2.0

Версия: 2.0.0
Разработчик: Чугаев.М.А

Программа для шифрования и дешифрования 
текстовых данных с использованием классических
и современных алгоритмов шифрования.

© 2025 Все права защищены";

            MessageBox.Show(aboutText, "О программе", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowUserGuide()
        {
            string guideText = @"📖 РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ

1. ВЫБОР АЛГОРИТМА:
   - Выберите алгоритм из выпадающего списка
   - Обратите внимание на подсказки для ключа

2. ВВОД ДАННЫХ:
   - Введите текст в верхнее поле
   - При необходимости введите ключ шифрования

3. ВЫПОЛНЕНИЕ ОПЕРАЦИЙ:
   - Нажмите 'Шифровать' или 'Дешифровать'
   - Используйте 'Копировать' для сохранения результата
   - 'Очистить' - для очистки всех полей

4. ДОСТУПНЫЕ АЛГОРИТМЫ:
   - Цезарь, XOR, Виженер, Base64, AES";

            MessageBox.Show(guideText, "Руководство пользователя", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowAlgorithmsInfo()
        {
            string algorithmsText = @"🔑 ОПИСАНИЕ АЛГОРИТМОВ:

• ШИФР ЦЕЗАРЯ - сдвиг букв на указанное число
  Ключ: число от 1 до 25

• XOR-ШИФРОВАНИЕ - побитовая операция
  Ключ: текст (рекомендуется латиница)

• ШИФР ВИЖЕНЕРА - полиалфавитный шифр
  Ключ: текстовое слово (только буквы)

• BASE64 - кодирование в текстовый формат
  Ключ: не требуется

• AES - современное надежное шифрование
  Ключ: пароль любой длины";

            MessageBox.Show(algorithmsText, "Описание алгоритмов", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    // Классы алгоритмов шифрования
    public static class CaesarCipher
    {
        public static string Encrypt(string text, int shift)
        {
            var result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                char currentChar = text[i];

                // Обработка русских букв
                if (currentChar >= 'А' && currentChar <= 'Я')
                {
                    result[i] = (char)('А' + (currentChar - 'А' + shift) % 32);
                }
                else if (currentChar >= 'а' && currentChar <= 'я')
                {
                    result[i] = (char)('а' + (currentChar - 'а' + shift) % 32);
                }
                // Обработка английских букв
                else if (char.IsLetter(currentChar))
                {
                    char offset = char.IsUpper(currentChar) ? 'A' : 'a';
                    result[i] = (char)(((currentChar + shift - offset) % 26) + offset);
                }
                else
                {
                    result[i] = currentChar;
                }
            }

            return new string(result);
        }

        public static string Decrypt(string text, int shift)
        {
            return Encrypt(text, 26 - shift);
        }
    }

    public static class XorCipher
    {
        public static string EncryptDecrypt(string text, string key)
        {
            if (string.IsNullOrEmpty(key))
                throw new ArgumentException("Ключ не может быть пустым");

            var result = new char[text.Length];

            for (int i = 0; i < text.Length; i++)
            {
                // XOR между символами текста и ключа
                result[i] = (char)(text[i] ^ key[i % key.Length]);
            }

            return new string(result);
        }
    }

    public static class VigenereCipher
    {
        public static bool ValidateKey(string key)
        {
            // Строгая проверка - ключ должен содержать ТОЛЬКО буквы
            return !string.IsNullOrEmpty(key) && key.All(c => char.IsLetter(c));
        }

        public static string Encrypt(string text, string key)
        {
            if (!ValidateKey(key))
                throw new ArgumentException("Ключ должен содержать ТОЛЬКО буквы");

            var result = new char[text.Length];
            key = key.ToUpper();

            for (int i = 0, j = 0; i < text.Length; i++)
            {
                char currentChar = text[i];

                if (char.IsLetter(currentChar))
                {
                    bool isUpper = char.IsUpper(currentChar);
                    bool isRussian = currentChar >= 'А' && currentChar <= 'Я' || currentChar >= 'а' && currentChar <= 'я';

                    char offset, maxChar;
                    if (isRussian)
                    {
                        offset = isUpper ? 'А' : 'а';
                        maxChar = isUpper ? 'Я' : 'я';
                    }
                    else
                    {
                        offset = isUpper ? 'A' : 'a';
                        maxChar = isUpper ? 'Z' : 'z';
                    }

                    int alphabetSize = isRussian ? 32 : 26;
                    int keyShift = char.ToUpper(key[j % key.Length]) - 'А';

                    char encrypted = (char)(((currentChar - offset + keyShift) % alphabetSize) + offset);
                    result[i] = encrypted;
                    j++;
                }
                else
                {
                    result[i] = currentChar;
                }
            }

            return new string(result);
        }

        public static string Decrypt(string text, string key)
        {
            if (!ValidateKey(key))
                throw new ArgumentException("Ключ должен содержать ТОЛЬКО буквы");

            var result = new char[text.Length];
            key = key.ToUpper();

            for (int i = 0, j = 0; i < text.Length; i++)
            {
                char currentChar = text[i];

                if (char.IsLetter(currentChar))
                {
                    bool isUpper = char.IsUpper(currentChar);
                    bool isRussian = currentChar >= 'А' && currentChar <= 'Я' || currentChar >= 'а' && currentChar <= 'я';

                    char offset;
                    int alphabetSize;
                    if (isRussian)
                    {
                        offset = isUpper ? 'А' : 'а';
                        alphabetSize = 32;
                    }
                    else
                    {
                        offset = isUpper ? 'A' : 'a';
                        alphabetSize = 26;
                    }

                    int keyShift = char.ToUpper(key[j % key.Length]) - 'А';

                    char decrypted = (char)(((currentChar - offset - keyShift + alphabetSize) % alphabetSize) + offset);
                    result[i] = decrypted;
                    j++;
                }
                else
                {
                    result[i] = currentChar;
                }
            }

            return new string(result);
        }
    }

    public static class Base64Cipher
    {
        public static string Encode(string text)
        {
            byte[] textBytes = Encoding.UTF8.GetBytes(text);
            return Convert.ToBase64String(textBytes);
        }

        public static string Decode(string base64Text)
        {
            // Проверка на корректность Base64 строки
            if (string.IsNullOrEmpty(base64Text))
                throw new ArgumentException("Base64 строка не может быть пустой");

            if (base64Text.Length % 4 != 0)
                throw new FormatException("Некорректная длина Base64 строки");

            try
            {
                byte[] textBytes = Convert.FromBase64String(base64Text);
                return Encoding.UTF8.GetString(textBytes);
            }
            catch (FormatException)
            {
                throw new FormatException("Некорректный формат Base64 строки");
            }
        }
    }

    public static class SimpleAES
    {
        public static string Encrypt(string plainText, string password)
        {
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentException("Текст для шифрования не может быть пустым");

            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Пароль не может быть пустым");

            using (var aes = System.Security.Cryptography.Aes.Create())
            {
                // Генерируем ключ из пароля
                var key = new System.Security.Cryptography.Rfc2898DeriveBytes(
                    password, new byte[16], 1000);
                aes.Key = key.GetBytes(32);
                aes.IV = key.GetBytes(16);

                using (var encryptor = aes.CreateEncryptor())
                using (var ms = new System.IO.MemoryStream())
                {
                    using (var cs = new System.Security.Cryptography.CryptoStream(
                        ms, encryptor, System.Security.Cryptography.CryptoStreamMode.Write))
                    using (var sw = new System.IO.StreamWriter(cs, Encoding.UTF8))
                    {
                        sw.Write(plainText);
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public static string Decrypt(string encryptedText, string password)
        {
            try
            {
                if (string.IsNullOrEmpty(encryptedText))
                    return "Ошибка: зашифрованный текст не может быть пустым";

                if (string.IsNullOrEmpty(password))
                    return "Ошибка: пароль не может быть пустым";

                using (var aes = System.Security.Cryptography.Aes.Create())
                {
                    var key = new System.Security.Cryptography.Rfc2898DeriveBytes(
                        password, new byte[16], 1000);
                    aes.Key = key.GetBytes(32);
                    aes.IV = key.GetBytes(16);

                    using (var decryptor = aes.CreateDecryptor())
                    using (var ms = new System.IO.MemoryStream(
                        Convert.FromBase64String(encryptedText)))
                    using (var cs = new System.Security.Cryptography.CryptoStream(
                        ms, decryptor, System.Security.Cryptography.CryptoStreamMode.Read))
                    using (var sr = new System.IO.StreamReader(cs, Encoding.UTF8))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
            catch (FormatException)
            {
                return "Ошибка: некорректный формат зашифрованных данных";
            }
            catch (System.Security.Cryptography.CryptographicException)
            {
                return "Ошибка: неверный пароль или поврежденные данные";
            }
            catch (Exception ex)
            {
                return $"Ошибка при дешифровании: {ex.Message}";
            }
        }
    }
}
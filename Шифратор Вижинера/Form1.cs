using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Шифратор_Вижинера
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnEncrypt_Click_1(object sender, EventArgs e)
        {
            string plaintext = txtPlaintext.Text;
            string key = txtKey.Text;

            if (string.IsNullOrEmpty(plaintext) || string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Введите текст и ключ!");
                return;
            }

            string ciphertext = VigenereCipher(plaintext, key, true);
            txtCiphertext.Text = ciphertext;
        }

        private void btnDecrypt_Click_1(object sender, EventArgs e)
        {
            string ciphertext = txtCiphertext.Text;
            string key = txtKey.Text;

            if (string.IsNullOrEmpty(ciphertext) || string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Введите зашифрованный текст и ключ!");
                return;
            }

            string decryptedText = VigenereCipher(ciphertext, key, false);
            lblDecrypt.Text = decryptedText;
        }
        private string VigenereCipher(string text, string key, bool encrypt)
        {
            StringBuilder result = new StringBuilder();
            string alphabet = " абвгдеёжзийклмнопрстуфхцчшщъыьэюяabcdefghijklmnopqrstuvwxyz"; // Общий алфавит

            text = text.ToLower();
            key = key.ToLower();
            int keyIndex = 0;

            for (int i = 0; i < text.Length; i++)
            {
                char currentChar = text[i];

                int charIndex = alphabet.IndexOf(currentChar);

                if (charIndex != -1) // Если символ найден в алфавите
                {
                    int keyCharIndex = alphabet.IndexOf(key[keyIndex % key.Length]);

                    if (keyCharIndex != -1) // Проверка, что символ ключа тоже есть в алфавите
                    {
                        int newIndex;
                        if (encrypt)
                        {
                            newIndex = (charIndex + keyCharIndex) % alphabet.Length; // Шифрование
                        }
                        else
                        {
                            newIndex = (charIndex - keyCharIndex + alphabet.Length) % alphabet.Length; // Дешифрование
                        }

                        result.Append(alphabet[newIndex]);
                        keyIndex++;

                    }
                    else
                    {
                        result.Append(currentChar); // Если нет символа ключа, не шифруем символ.
                    }

                }
                else
                {
                    result.Append(currentChar); // Не изменяем неалфавитные символы
                }
            }

            return result.ToString();
        }
    }
}

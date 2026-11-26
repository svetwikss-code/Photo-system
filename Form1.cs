
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
namespace WinFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog myDialog = new OpenFileDialog())
            {
                // Фільтр форматів у вікні вибору
                myDialog.Filter = "Зображення (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Усі файли (*.*)|*.*";
                myDialog.Title = "Оберіть фото профілю";

                if (myDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = myDialog.FileName;
                    string extension = Path.GetExtension(filePath).ToLower();

                    // Дозволені формати зображень
                    string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };

                    if (!allowedExtensions.Contains(extension))
                    {
                        MessageBox.Show(
                            "Цей формат файлу не підтримується! Оберіть фото у форматі JPG, PNG, BMP або GIF.",
                            "Помилка формату",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                        return;
                    }

                    try
                    {
                        // Записуємо шлях у текстове поле
                        txtFilePath.Text = filePath;

                        // Звільняємо попереднє зображення, якщо воно вже було завантажене
                        if (pictureBox1.Image != null)
                        {
                            pictureBox1.Image.Dispose();
                            pictureBox1.Image = null;
                        }

                        // Завантажуємо фото без блокування файлу на диску
                        using (var tempStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                        {
                            pictureBox1.Image = Image.FromStream(tempStream);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Не вдалося відкрити зображення: " + ex.Message,
                            "Помилка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }
    }
    }


using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicDesktop.Models;
using ClinicDesktop.Services;

namespace ClinicDesktop.Forms
{
    public partial class PatientEditForm : Form
    {
        private readonly ApiService _apiService;
        private readonly Patient? _patient;
        private readonly bool _isNew;

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMiddleName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private DateTimePicker dtpBirthDate;
        private TextBox txtPassport;
        private Button btnSave;
        private Button btnCancel;

        public PatientEditForm(ApiService apiService, Patient? patient, bool isNew)
        {
            _apiService = apiService;
            _patient = patient;
            _isNew = isNew;
            InitializeComponent();
            ApplyStyles();
            LoadPatientData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = _isNew ? "Добавление пациента" : "Редактирование пациента";
            this.Size = new Size(550, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Заголовок
            var headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(550, 60),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            var titleLabel = new Label
            {
                Text = _isNew ? "Добавление нового пациента" : "Редактирование данных пациента",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(titleLabel);

            // Панель полей с прокруткой
            var scrollPanel = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(550, 370),
                AutoScroll = true
            };

            var inputPanel = new Panel
            {
                Size = new Size(520, 400),
                Padding = new Padding(20, 20, 20, 20)
            };

            int yPos = 0;
            int labelWidth = 130;
            int fieldWidth = 320;

            // Фамилия
            var lblLastName = new Label
            {
                Text = "Фамилия*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtLastName = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11)
            };
            yPos += 40;

            // Имя
            var lblFirstName = new Label
            {
                Text = "Имя*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtFirstName = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11)
            };
            yPos += 40;

            // Отчество
            var lblMiddleName = new Label
            {
                Text = "Отчество:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtMiddleName = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11)
            };
            yPos += 40;

            // Телефон
            var lblPhone = new Label
            {
                Text = "Телефон*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtPhone = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                MaxLength = 20
            };
            yPos += 40;

            // Email
            var lblEmail = new Label
            {
                Text = "Email:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtEmail = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11)
            };
            yPos += 40;

            // Дата рождения
            var lblBirthDate = new Label
            {
                Text = "Дата рождения:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpBirthDate = new DateTimePicker
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Short
            };
            yPos += 40;

            // Паспорт
            var lblPassport = new Label
            {
                Text = "Паспорт:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtPassport = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                MaxLength = 10
            };
            yPos += 60;

            inputPanel.Controls.AddRange(new Control[] {
                lblLastName, txtLastName,
                lblFirstName, txtFirstName,
                lblMiddleName, txtMiddleName,
                lblPhone, txtPhone,
                lblEmail, txtEmail,
                lblBirthDate, dtpBirthDate,
                lblPassport, txtPassport
            });

            scrollPanel.Controls.Add(inputPanel);

            // Панель кнопок
            var buttonPanel = new Panel
            {
                Location = new Point(0, 430),
                Size = new Size(550, 50),
                BackColor = Color.White
            };

            btnSave = new Button
            {
                Text = "Сохранить",
                Location = new Point(150, -10),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(280, -10),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => this.Close();

            buttonPanel.Controls.AddRange(new Control[] { btnSave, btnCancel });

            this.Controls.Add(headerPanel);
            this.Controls.Add(scrollPanel);
            this.Controls.Add(buttonPanel);

            this.ResumeLayout(false);
        }

        private void ApplyStyles()
        {
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Cursor = Cursors.Hand;

            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;

            foreach (Control control in this.Controls)
            {
                if (control is TextBox tb)
                {
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
            }
        }

        private void LoadPatientData()
        {
            if (!_isNew && _patient != null)
            {
                txtLastName.Text = _patient.LastName;
                txtFirstName.Text = _patient.FirstName;
                txtMiddleName.Text = _patient.MiddleName;
                txtPhone.Text = _patient.Phone;
                txtEmail.Text = _patient.Email;
                dtpBirthDate.Value = _patient.BirthDate;
                txtPassport.Text = _patient.Passport;
            }
            else
            {
                dtpBirthDate.Value = DateTime.Today.AddYears(-30);
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            btnSave.Enabled = false;
            btnSave.Text = "Сохранение...";

            try
            {
                var request = new CreatePatientRequest
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    MiddleName = txtMiddleName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    BirthDate = dtpBirthDate.Value,
                    Passport = txtPassport.Text.Trim()
                };

                var result = await _apiService.CreatePatientAsync(request);

                if (result != null)
                {
                    MessageBox.Show(_isNew ? "Пациент успешно добавлен!" : "Данные пациента обновлены!",
                        "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении пациента", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Сохранить";
            }
        }
    }
}
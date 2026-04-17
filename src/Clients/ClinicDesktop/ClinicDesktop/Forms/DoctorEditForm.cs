using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicDesktop.Models;
using ClinicDesktop.Services;

namespace ClinicDesktop.Forms
{
    public partial class DoctorEditForm : Form
    {
        private readonly ApiService _apiService;
        private readonly Doctor? _doctor;
        private readonly bool _isNew;

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtMiddleName;
        private TextBox txtSpecialization;
        private TextBox txtLicenseNumber;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

        public DoctorEditForm(ApiService apiService, Doctor? doctor, bool isNew)
        {
            _apiService = apiService;
            _doctor = doctor;
            _isNew = isNew;
            InitializeComponent();
            // В конструкторе после InitializeComponent добавьте:
            if (!_isNew)
            {
                var btnSchedule = new Button
                {
                    Text = "Редактировать расписание",
                    Location = new Point(150, 480),
                    Size = new Size(150, 35),
                    Font = new Font("Segoe UI", 10),
                    BackColor = Color.FromArgb(52, 152, 219),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnSchedule.Click += (s, e) =>
                {
                    var form = new ScheduleEditForm(_apiService, _doctor);
                    form.ShowDialog();
                };
                this.Controls.Add(btnSchedule);
                btnSchedule.BringToFront();
            }
            ApplyStyles();
            LoadDoctorData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = _isNew ? "Добавление врача" : "Редактирование врача";
            this.Size = new Size(550, 550);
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
                Text = _isNew ? "Добавление нового врача" : "Редактирование данных врача",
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
                Size = new Size(550, 420),
                AutoScroll = true
            };

            var inputPanel = new Panel
            {
                Size = new Size(520, 480),
                Padding = new Padding(20, 20, 20, 20)
            };

            int yPos = 0;
            int labelWidth = 150; // Увеличил ширину для "Номер лицензии"
            int fieldWidth = 310;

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

            // Специализация
            var lblSpecialization = new Label
            {
                Text = "Специализация*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtSpecialization = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11)
            };
            yPos += 40;

            // Номер лицензии (полная подпись)
            var lblLicenseNumber = new Label
            {
                Text = "Номер лицензии*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtLicenseNumber = new TextBox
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

            // Активен
            var lblIsActive = new Label
            {
                Text = "Активен:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            chkIsActive = new CheckBox
            {
                Location = new Point(labelWidth + 10, yPos + 5),
                Size = new Size(25, 25),
                Checked = true
            };
            yPos += 50;

            inputPanel.Controls.AddRange(new Control[] {
                lblLastName, txtLastName,
                lblFirstName, txtFirstName,
                lblMiddleName, txtMiddleName,
                lblSpecialization, txtSpecialization,
                lblLicenseNumber, txtLicenseNumber,
                lblPhone, txtPhone,
                lblEmail, txtEmail,
                lblIsActive, chkIsActive
            });

            scrollPanel.Controls.Add(inputPanel);

            // Панель кнопок
            var buttonPanel = new Panel
            {
                Location = new Point(0, 480),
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

        private void LoadDoctorData()
        {
            if (!_isNew && _doctor != null)
            {
                txtLastName.Text = _doctor.LastName;
                txtFirstName.Text = _doctor.FirstName;
                txtMiddleName.Text = _doctor.MiddleName;
                txtSpecialization.Text = _doctor.Specialization;
                txtLicenseNumber.Text = _doctor.LicenseNumber;
                txtPhone.Text = _doctor.Phone;
                txtEmail.Text = _doctor.Email;
                chkIsActive.Checked = _doctor.IsActive;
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

            if (string.IsNullOrWhiteSpace(txtSpecialization.Text))
            {
                MessageBox.Show("Введите специализацию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSpecialization.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLicenseNumber.Text))
            {
                MessageBox.Show("Введите номер лицензии", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLicenseNumber.Focus();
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
                var request = new CreateDoctorRequest
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    MiddleName = txtMiddleName.Text.Trim(),
                    Specialization = txtSpecialization.Text.Trim(),
                    LicenseNumber = txtLicenseNumber.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    IsActive = chkIsActive.Checked
                };

                var result = await _apiService.CreateDoctorAsync(request);

                if (result != null)
                {
                    MessageBox.Show(_isNew ? "Врач успешно добавлен!" : "Данные врача обновлены!",
                        "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении врача", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
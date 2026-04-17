using System;
using System.Drawing;
using System.Windows.Forms;
using ClinicDesktop.Models;
using ClinicDesktop.Services;

namespace ClinicDesktop.Forms
{
    public partial class ServiceEditForm : Form
    {
        private readonly ApiService _apiService;
        private readonly Service? _service;
        private readonly bool _isNew;

        private TextBox txtName;
        private TextBox txtDescription;
        private NumericUpDown nudDuration;
        private NumericUpDown nudPrice;
        private CheckBox chkIsActive;
        private Button btnSave;
        private Button btnCancel;

        public ServiceEditForm(ApiService apiService, Service? service, bool isNew)
        {
            _apiService = apiService;
            _service = service;
            _isNew = isNew;
            InitializeComponent();
            ApplyStyles();
            LoadServiceData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = _isNew ? "Добавление услуги" : "Редактирование услуги";
            this.Size = new Size(550, 520);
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
                Text = _isNew ? "Добавление новой услуги" : "Редактирование услуги",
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
                Size = new Size(520, 350),
                Padding = new Padding(20, 20, 20, 20)
            };

            int yPos = 0;
            int labelWidth = 130;
            int fieldWidth = 320;

            // Название
            var lblName = new Label
            {
                Text = "Название*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtName = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11)
            };
            yPos += 40;

            // Описание
            var lblDescription = new Label
            {
                Text = "Описание:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtDescription = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 70),
                Font = new Font("Segoe UI", 11),
                Multiline = true
            };
            yPos += 80;

            // Длительность
            var lblDuration = new Label
            {
                Text = "Длительность (мин)*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            nudDuration = new NumericUpDown
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                Minimum = 5,
                Maximum = 480,
                Value = 30
            };
            yPos += 40;

            // Цена
            var lblPrice = new Label
            {
                Text = "Цена (руб)*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            nudPrice = new NumericUpDown
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                Minimum = 0,
                Maximum = 100000,
                DecimalPlaces = 2,
                ThousandsSeparator = true,
                Value = 1000
            };
            yPos += 40;

            // Активна
            var lblIsActive = new Label
            {
                Text = "Активна:",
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
                lblName, txtName,
                lblDescription, txtDescription,
                lblDuration, nudDuration,
                lblPrice, nudPrice,
                lblIsActive, chkIsActive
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
                Size = new Size(120, -10),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(280, 8),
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

            txtDescription.BorderStyle = BorderStyle.FixedSingle;
        }

        private void LoadServiceData()
        {
            if (!_isNew && _service != null)
            {
                txtName.Text = _service.Name;
                txtDescription.Text = _service.Description;
                nudDuration.Value = _service.DurationMinutes;
                nudPrice.Value = _service.Price;
                chkIsActive.Checked = _service.IsActive;
            }
        }

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название услуги", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            btnSave.Enabled = false;
            btnSave.Text = "Сохранение...";

            try
            {
                var request = new CreateServiceRequest
                {
                    Name = txtName.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    DurationMinutes = (int)nudDuration.Value,
                    Price = nudPrice.Value,
                    IsActive = chkIsActive.Checked
                };

                var result = await _apiService.CreateServiceAsync(request);

                if (result != null)
                {
                    MessageBox.Show(_isNew ? "Услуга успешно добавлена!" : "Данные услуги обновлены!",
                        "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении услуги", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
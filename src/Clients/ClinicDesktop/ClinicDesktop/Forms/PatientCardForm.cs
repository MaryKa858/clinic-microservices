using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ClinicDesktop.Models;
using ClinicDesktop.Services;

namespace ClinicDesktop.Forms
{
    public partial class PatientCardForm : Form
    {
        private readonly ApiService _apiService;
        private readonly Patient _patient;
        private readonly User _currentUser;
        private readonly Action _onAppointmentStatusChanged;
        private DataGridView _dgvAppointments;

        public PatientCardForm(ApiService apiService, Patient patient, User currentUser, Action onAppointmentStatusChanged)
        {
            _apiService = apiService;
            _patient = patient;
            _currentUser = currentUser;
            _onAppointmentStatusChanged = onAppointmentStatusChanged;
            InitializeComponent();
            ApplyStyles();
            LoadPatientData();
            _ = LoadPatientAppointmentsAsync();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = $"Карточка пациента: {_patient.FullName}";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(800, 500);
            this.BackColor = Color.White;

            // Основной контейнер
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(0)
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Заголовок
            var headerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 80,
                Padding = new Padding(20),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            var titleLabel = new Label
            {
                Text = $"Карточка пациента: {_patient.FullName}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var phoneLabel = new Label
            {
                Text = $"Телефон: {_patient.Phone}",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(200, 220, 255),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(0, 35, 0, 0)
            };

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(phoneLabel);

            // Информационная панель
            var infoPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                BackColor = Color.White,
                AutoScroll = true
            };

            var infoTable = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(0),
                Margin = new Padding(0),
                Width = 850
            };
            infoTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            infoTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var fields = new (string Label, string Value)[]
            {
                ("ФИО:", _patient.FullName),
                ("Дата рождения:", _patient.FormattedBirthDate ?? "не указана"),
                ("Возраст:", $"{_patient.Age} лет"),
                ("Телефон:", _patient.Phone),
                ("Email:", string.IsNullOrEmpty(_patient.Email) ? "не указан" : _patient.Email),
                ("Паспорт:", string.IsNullOrEmpty(_patient.Passport) ? "не указан" : _patient.Passport),
                ("Дата регистрации:", _patient.CreatedAt.ToString("dd.MM.yyyy HH:mm"))
            };

            infoTable.RowCount = fields.Length;
            for (int i = 0; i < fields.Length; i++)
            {
                infoTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));

                var lbl = new Label
                {
                    Text = fields[i].Label,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.FromArgb(80, 80, 80),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(5, 0, 10, 0)
                };

                var val = new Label
                {
                    Text = fields[i].Value,
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.FromArgb(51, 51, 51),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(5, 0, 0, 0)
                };

                infoTable.Controls.Add(lbl, 0, i);
                infoTable.Controls.Add(val, 1, i);
            }

            infoPanel.Controls.Add(infoTable);

            // Заголовок таблицы записей
            var appointmentsTitlePanel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 40,
                Padding = new Padding(20, 10, 20, 0)
            };

            var appointmentsLabel = new Label
            {
                Text = "Записи на прием",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            appointmentsTitlePanel.Controls.Add(appointmentsLabel);

            // Таблица записей пациента
            var appointmentsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 0, 20, 20)
            };

            _dgvAppointments = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            appointmentsPanel.Controls.Add(_dgvAppointments);

            // Кнопки
            var buttonPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 60,
                Padding = new Padding(20, 10, 20, 10),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            var btnComplete = new Button
            {
                Text = "Завершить прием",
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnComplete.Click += async (s, e) => await UpdateAppointmentStatus(btnComplete.Tag as Guid?, "completed");

            var btnNoShow = new Button
            {
                Text = "Отметить неявку",
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(243, 156, 18),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false,
                Location = new Point(150, 0)
            };
            btnNoShow.Click += async (s, e) => await UpdateAppointmentStatus(btnNoShow.Tag as Guid?, "no_show");

            var btnCancel = new Button
            {
                Text = "Отменить запись",
                Size = new Size(140, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Enabled = false,
                Location = new Point(300, 0)
            };
            btnCancel.Click += async (s, e) => await UpdateAppointmentStatus(btnCancel.Tag as Guid?, "cancelled");

            var btnClose = new Button
            {
                Text = "Закрыть",
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(460, 0)
            };
            btnClose.Click += (s, e) => this.Close();

            buttonPanel.Controls.AddRange(new Control[] { btnComplete, btnNoShow, btnCancel, btnClose });

            // Событие выбора строки
            _dgvAppointments.SelectionChanged += (s, e) =>
            {
                if (_dgvAppointments.SelectedRows.Count > 0 && _dgvAppointments.SelectedRows[0].Tag is Guid appointmentId)
                {
                    var status = _dgvAppointments.SelectedRows[0].Cells["Status"].Value?.ToString();

                    btnComplete.Tag = appointmentId;
                    btnNoShow.Tag = appointmentId;
                    btnCancel.Tag = appointmentId;

                    btnComplete.Enabled = status == "Запланирован";
                    btnNoShow.Enabled = status == "Запланирован";
                    btnCancel.Enabled = status == "Запланирован";
                }
                else
                {
                    btnComplete.Enabled = false;
                    btnNoShow.Enabled = false;
                    btnCancel.Enabled = false;
                }
            };

            mainLayout.Controls.Add(headerPanel, 0, 0);
            mainLayout.Controls.Add(infoPanel, 0, 1);
            mainLayout.Controls.Add(appointmentsTitlePanel, 0, 2);
            mainLayout.Controls.Add(appointmentsPanel, 0, 3);
            mainLayout.Controls.Add(buttonPanel, 0, 4);

            this.Controls.Add(mainLayout);

            this.ResumeLayout(false);
        }

        private void ApplyStyles()
        {
            foreach (Control control in this.Controls)
            {
                if (control is Button btn)
                {
                    btn.FlatAppearance.BorderSize = 0;
                }
            }
        }

        private void LoadPatientData()
        {
            // Данные уже загружены в конструкторе
        }

        private async Task LoadPatientAppointmentsAsync()
        {
            try
            {
                var appointments = await _apiService.GetPatientAppointmentsAsync(_patient.Id);

                _dgvAppointments.Invoke((MethodInvoker)delegate
                {
                    _dgvAppointments.Columns.Clear();
                    _dgvAppointments.Columns.Add("DateTime", "Дата и время");
                    _dgvAppointments.Columns.Add("Doctor", "Врач");
                    _dgvAppointments.Columns.Add("Service", "Услуга");
                    _dgvAppointments.Columns.Add("Status", "Статус");
                    _dgvAppointments.Columns["Status"].Width = 100;

                    if (appointments == null || appointments.Count == 0)
                    {
                        _dgvAppointments.Rows.Add("Нет записей", "—", "—", "—");
                        return;
                    }

                    foreach (var app in appointments.OrderByDescending(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime))
                    {
                        int rowIndex = _dgvAppointments.Rows.Add();
                        _dgvAppointments.Rows[rowIndex].Cells["DateTime"].Value = app.FormattedDateTime ?? "—";
                        _dgvAppointments.Rows[rowIndex].Cells["Doctor"].Value = app.DoctorFullName ?? "—";
                        _dgvAppointments.Rows[rowIndex].Cells["Service"].Value = app.ServiceName ?? "—";
                        _dgvAppointments.Rows[rowIndex].Cells["Status"].Value = app.DisplayStatus ?? "—";
                        _dgvAppointments.Rows[rowIndex].Tag = app.Id;

                        // Подсветка строк
                        switch (app.Status)
                        {
                            case "scheduled":
                                _dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(227, 242, 253);
                                break;
                            case "completed":
                                _dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 232);
                                break;
                            case "cancelled":
                                _dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224);
                                break;
                            case "no_show":
                                _dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238);
                                break;
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки записей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _dgvAppointments.Invoke((MethodInvoker)delegate
                {
                    _dgvAppointments.Rows.Clear();
                    _dgvAppointments.Rows.Add("Ошибка загрузки", "—", "—", "—");
                });
            }
        }

        private async Task UpdateAppointmentStatus(Guid? appointmentId, string status)
        {
            if (!appointmentId.HasValue) return;

            string statusText = status switch
            {
                "completed" => "завершен",
                "cancelled" => "отменен",
                "no_show" => "отмечен как неявка",
                _ => status
            };

            var result = MessageBox.Show($"Вы уверены, что хотите отметить прием как {statusText}?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var success = await _apiService.UpdateAppointmentStatusAsync(appointmentId.Value, status);
                    if (success)
                    {
                        MessageBox.Show($"Статус приема успешно изменен на '{statusText}'",
                            "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _onAppointmentStatusChanged?.Invoke();
                        await LoadPatientAppointmentsAsync();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при изменении статуса", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
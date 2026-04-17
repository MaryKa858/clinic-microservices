using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ClinicDesktop.Models;
using ClinicDesktop.Services;

namespace ClinicDesktop.Forms
{
    public partial class AppointmentEditForm : Form
    {
        private readonly ApiService _apiService;

        private ComboBox cmbPatient;
        private ComboBox cmbDoctor;
        private ComboBox cmbService;
        private DateTimePicker dtpDate;
        private ComboBox cmbTime;
        private TextBox txtNotes;
        private Button btnCreate;
        private Button btnCancel;

        private List<Patient> _patients;
        private List<Doctor> _doctors;
        private List<Service> _services;
        private List<TimeSlotResponse> _availableSlots;

        public AppointmentEditForm(ApiService apiService)
        {
            _apiService = apiService;
            _patients = new List<Patient>();
            _doctors = new List<Doctor>();
            _services = new List<Service>();
            _availableSlots = new List<TimeSlotResponse>();
            InitializeComponent();
            ApplyStyles();
            LoadDataAsync();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "Создание новой записи";
            this.Size = new Size(600, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Заголовок
            var headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(600, 60),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            var titleLabel = new Label
            {
                Text = "Создание новой записи на прием",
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
                Size = new Size(600, 420),
                AutoScroll = true
            };

            var inputPanel = new Panel
            {
                Size = new Size(560, 400),
                Padding = new Padding(20, 20, 20, 20)
            };

            int yPos = 0;
            int labelWidth = 130;
            int fieldWidth = 350;

            // Пациент
            var lblPatient = new Label
            {
                Text = "Пациент*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            cmbPatient = new ComboBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            yPos += 45;

            // Врач
            var lblDoctor = new Label
            {
                Text = "Врач*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            cmbDoctor = new ComboBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDoctor.SelectedIndexChanged += async (s, e) => await LoadAvailableTimeSlots();
            yPos += 45;

            // Услуга
            var lblService = new Label
            {
                Text = "Услуга*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            cmbService = new ComboBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbService.SelectedIndexChanged += async (s, e) => await LoadAvailableTimeSlots();
            yPos += 45;

            // Дата
            var lblDate = new Label
            {
                Text = "Дата*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            dtpDate = new DateTimePicker
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today
            };
            dtpDate.ValueChanged += async (s, e) => await LoadAvailableTimeSlots();
            yPos += 45;

            // Время
            var lblTime = new Label
            {
                Text = "Время*:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            cmbTime = new ComboBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 11),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            yPos += 45;

            // Примечания
            var lblNotes = new Label
            {
                Text = "Примечания:",
                Location = new Point(0, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtNotes = new TextBox
            {
                Location = new Point(labelWidth + 10, yPos),
                Size = new Size(fieldWidth, 70),
                Font = new Font("Segoe UI", 11),
                Multiline = true
            };
            yPos += 85;

            inputPanel.Controls.AddRange(new Control[] {
                lblPatient, cmbPatient,
                lblDoctor, cmbDoctor,
                lblService, cmbService,
                lblDate, dtpDate,
                lblTime, cmbTime,
                lblNotes, txtNotes
            });

            scrollPanel.Controls.Add(inputPanel);

            // Панель кнопок
            var buttonPanel = new Panel
            {
                Location = new Point(0, 480),
                Size = new Size(600, 55),
                BackColor = Color.White
            };

            btnCreate = new Button
            {
                Text = "Создать запись",
                Location = new Point(150, -10),
                Size = new Size(140, 38),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCreate.Click += BtnCreate_Click;

            btnCancel = new Button
            {
                Text = "Отмена",
                Location = new Point(310, -10),
                Size = new Size(120, 38),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => this.Close();

            buttonPanel.Controls.AddRange(new Control[] { btnCreate, btnCancel });

            this.Controls.Add(headerPanel);
            this.Controls.Add(scrollPanel);
            this.Controls.Add(buttonPanel);

            // Настройка обработки клавиш
            this.AcceptButton = btnCreate;
            this.CancelButton = btnCancel;

            this.ResumeLayout(false);
        }

        private void ApplyStyles()
        {
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.Cursor = Cursors.Hand;

            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Cursor = Cursors.Hand;
        }

        private async void LoadDataAsync()
        {
            try
            {
                _patients = await _apiService.GetPatientsAsync();
                _doctors = await _apiService.GetDoctorsAsync();
                _services = await _apiService.GetServicesAsync();

                cmbPatient.Items.Clear();
                foreach (var patient in _patients)
                {
                    cmbPatient.Items.Add(new ComboBoxItem { Text = patient.FullName, Value = patient.Id });
                }

                cmbDoctor.Items.Clear();
                foreach (var doctor in _doctors.Where(d => d.IsActive))
                {
                    cmbDoctor.Items.Add(new ComboBoxItem { Text = $"{doctor.FullName} - {doctor.Specialization}", Value = doctor.Id });
                }

                cmbService.Items.Clear();
                foreach (var service in _services.Where(s => s.IsActive))
                {
                    cmbService.Items.Add(new ComboBoxItem { Text = $"{service.Name} - {service.DisplayPrice}", Value = service.Id });
                }

                if (cmbPatient.Items.Count > 0) cmbPatient.SelectedIndex = 0;
                if (cmbDoctor.Items.Count > 0) cmbDoctor.SelectedIndex = 0;
                if (cmbService.Items.Count > 0) cmbService.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadAvailableTimeSlots()
        {
            if (cmbDoctor.SelectedItem is ComboBoxItem doctor && doctor.Value != Guid.Empty &&
                cmbService.SelectedItem is ComboBoxItem service && service.Value != Guid.Empty)
            {
                try
                {
                    var slots = await _apiService.GetAvailableSlotsAsync(doctor.Value, dtpDate.Value, service.Value);
                    _availableSlots = slots;

                    cmbTime.Items.Clear();
                    foreach (var slot in slots)
                    {
                        cmbTime.Items.Add(new TimeSlotItem { Text = slot.FormattedTime, Time = slot.Time });
                    }

                    if (cmbTime.Items.Count > 0)
                        cmbTime.SelectedIndex = 0;
                    else
                        cmbTime.Items.Add(new TimeSlotItem { Text = "Нет доступного времени", Time = TimeSpan.Zero });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка загрузки слотов: {ex.Message}");
                }
            }
        }

        private async void BtnCreate_Click(object sender, EventArgs e)
        {
            if (cmbPatient.SelectedItem is not ComboBoxItem patient || patient.Value == Guid.Empty ||
                cmbDoctor.SelectedItem is not ComboBoxItem doctor || doctor.Value == Guid.Empty ||
                cmbService.SelectedItem is not ComboBoxItem service || service.Value == Guid.Empty ||
                cmbTime.SelectedItem is not TimeSlotItem timeSlot || timeSlot.Time == TimeSpan.Zero)
            {
                MessageBox.Show("Заполните все обязательные поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnCreate.Enabled = false;
            btnCreate.Text = "Создание...";

            try
            {
                var request = new CreateAppointmentRequest
                {
                    PatientId = patient.Value,
                    DoctorId = doctor.Value,
                    ServiceId = service.Value,
                    AppointmentDate = dtpDate.Value.Date,
                    AppointmentTime = timeSlot.Time,
                    Notes = txtNotes.Text.Trim()
                };

                // Исправлено: CreateAppointmentAsync возвращает Appointment?, а не bool
                var result = await _apiService.CreateAppointmentAsync(request);

                if (result != null)
                {
                    MessageBox.Show("Запись успешно создана!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при создании записи. Возможно, выбранное время уже занято.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCreate.Enabled = true;
                btnCreate.Text = "Создать запись";
            }
        }

        private class ComboBoxItem
        {
            public string Text { get; set; } = string.Empty;
            public Guid Value { get; set; }
            public override string ToString() => Text;
        }

        private class TimeSlotItem
        {
            public string Text { get; set; } = string.Empty;
            public TimeSpan Time { get; set; }
            public override string ToString() => Text;
        }
    }
}
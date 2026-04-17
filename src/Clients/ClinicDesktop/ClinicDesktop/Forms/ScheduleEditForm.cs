using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ClinicDesktop.Models;
using ClinicDesktop.Services;

namespace ClinicDesktop.Forms
{
    public partial class ScheduleEditForm : Form
    {
        private readonly ApiService _apiService;
        private readonly Doctor _doctor;
        private List<DoctorSchedule> _schedules;

        private ComboBox cmbDayOfWeek;
        private DateTimePicker dtpStartTime;
        private DateTimePicker dtpEndTime;
        private CheckBox chkIsActive;
        private Button btnAddSchedule;
        private Button btnClearForm;
        private DataGridView dgvSchedules;
        private Button btnEditSchedule;
        private Button btnDeleteSchedule;
        private Button btnRefresh;

        public ScheduleEditForm(ApiService apiService, Doctor doctor)
        {
            _apiService = apiService;
            _doctor = doctor;
            _schedules = new List<DoctorSchedule>();
            InitializeComponent();
            ApplyStyles();
            _ = LoadSchedulesAsync();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = $"Расписание врача: {_doctor.FullName}";
            this.Size = new Size(800, 620); // Увеличил высоту
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Заголовок
            var headerPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(800, 60),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            var titleLabel = new Label
            {
                Text = $"Управление расписанием: {_doctor.FullName}",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            headerPanel.Controls.Add(titleLabel);

            // Верхняя панель с кнопкой "Назад"
            var topPanel = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(800, 45),
                BackColor = Color.FromArgb(240, 240, 240)
            };

            var backButton = new Button
            {
                Text = "← Назад к списку врачей",
                Width = 150,
                Height = 32,
                Location = new Point(10, 6),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            backButton.FlatAppearance.BorderSize = 0;
            backButton.Click += (s, e) => this.Close();

            topPanel.Controls.Add(backButton);

            // Левая панель - форма добавления
            var leftPanel = new Panel
            {
                Location = new Point(10, 115), // Сдвинул вниз из-за верхней панели
                Size = new Size(300, 280),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            var formTitle = new Label
            {
                Text = "Добавление расписания",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            leftPanel.Controls.Add(formTitle);

            int yPos = 50;
            int labelWidth = 100;
            int fieldWidth = 150;

            // День недели
            var lblDay = new Label
            {
                Text = "День недели:",
                Location = new Point(10, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbDayOfWeek = new ComboBox
            {
                Location = new Point(labelWidth + 15, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            var days = new[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };
            foreach (var day in days)
            {
                cmbDayOfWeek.Items.Add(day);
            }
            yPos += 40;

            // Время начала
            var lblStart = new Label
            {
                Text = "Время начала:",
                Location = new Point(10, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpStartTime = new DateTimePicker
            {
                Location = new Point(labelWidth + 15, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(9)
            };
            yPos += 40;

            // Время окончания
            var lblEnd = new Label
            {
                Text = "Время окончания:",
                Location = new Point(10, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpEndTime = new DateTimePicker
            {
                Location = new Point(labelWidth + 15, yPos),
                Size = new Size(fieldWidth, 30),
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(18)
            };
            yPos += 40;

            // Активно
            var lblActive = new Label
            {
                Text = "Активно:",
                Location = new Point(10, yPos),
                Size = new Size(labelWidth, 30),
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleRight
            };

            chkIsActive = new CheckBox
            {
                Location = new Point(labelWidth + 15, yPos + 5),
                Size = new Size(25, 25),
                Checked = true
            };
            yPos += 50;

            // Кнопки
            btnAddSchedule = new Button
            {
                Text = "Добавить",
                Location = new Point(50, yPos),
                Size = new Size(90, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddSchedule.Click += BtnAddSchedule_Click;

            btnClearForm = new Button
            {
                Text = "Очистить",
                Location = new Point(150, yPos),
                Size = new Size(90, 35),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClearForm.Click += (s, e) => ClearForm();

            leftPanel.Controls.AddRange(new Control[] {
        lblDay, cmbDayOfWeek,
        lblStart, dtpStartTime,
        lblEnd, dtpEndTime,
        lblActive, chkIsActive,
        btnAddSchedule, btnClearForm
    });

            // Правая панель - список расписаний
            var rightPanel = new Panel
            {
                Location = new Point(320, 115),
                Size = new Size(460, 430),
                BorderStyle = BorderStyle.FixedSingle
            };

            var listTitle = new Label
            {
                Text = "Существующее расписание",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true,
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            dgvSchedules = new DataGridView
            {
                Location = new Point(10, 45),
                Size = new Size(435, 310),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 10)
            };
            dgvSchedules.SelectionChanged += DgvSchedules_SelectionChanged;

            btnEditSchedule = new Button
            {
                Text = "Редактировать",
                Location = new Point(10, 365),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEditSchedule.Click += BtnEditSchedule_Click;

            btnDeleteSchedule = new Button
            {
                Text = "Удалить",
                Location = new Point(140, 365),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDeleteSchedule.Click += BtnDeleteSchedule_Click;

            btnRefresh = new Button
            {
                Text = "Обновить",
                Location = new Point(270, 365),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.Click += async (s, e) => await LoadSchedulesAsync();

            rightPanel.Controls.AddRange(new Control[] {
        listTitle, dgvSchedules, btnEditSchedule, btnDeleteSchedule, btnRefresh
    });

            this.Controls.Add(headerPanel);
            this.Controls.Add(topPanel);
            this.Controls.Add(leftPanel);
            this.Controls.Add(rightPanel);

            this.ResumeLayout(false);
        }

        private void ApplyStyles()
        {
            btnAddSchedule.FlatAppearance.BorderSize = 0;
            btnAddSchedule.Cursor = Cursors.Hand;

            btnClearForm.FlatAppearance.BorderSize = 0;
            btnClearForm.Cursor = Cursors.Hand;

            btnEditSchedule.FlatAppearance.BorderSize = 0;
            btnEditSchedule.Cursor = Cursors.Hand;

            btnDeleteSchedule.FlatAppearance.BorderSize = 0;
            btnDeleteSchedule.Cursor = Cursors.Hand;

            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Cursor = Cursors.Hand;
        }

        private async Task LoadSchedulesAsync()
        {
            try
            {
                _schedules = await _apiService.GetDoctorSchedulesAsync(_doctor.Id);
                UpdateScheduleGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки расписания: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateScheduleGrid()
        {
            dgvSchedules.DataSource = null;
            dgvSchedules.Rows.Clear();
            dgvSchedules.Columns.Clear();

            dgvSchedules.Columns.Add("Id", "ID");
            dgvSchedules.Columns["Id"].Visible = false;
            dgvSchedules.Columns.Add("Day", "День недели");
            dgvSchedules.Columns.Add("Time", "Время работы");
            dgvSchedules.Columns.Add("Status", "Статус");

            var dayNames = new[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };

            foreach (var schedule in _schedules.OrderBy(s => s.DayOfWeek))
            {
                dgvSchedules.Rows.Add(
                    schedule.Id,
                    dayNames[schedule.DayOfWeek - 1],
                    schedule.TimeRange,
                    schedule.IsActive ? "Активно" : "Не активно"
                );
            }

            if (_schedules.Count == 0)
            {
                dgvSchedules.Rows.Add("", "Расписание не задано", "", "");
            }
        }

        private void ClearForm()
        {
            cmbDayOfWeek.SelectedIndex = -1;
            dtpStartTime.Value = DateTime.Today.AddHours(9);
            dtpEndTime.Value = DateTime.Today.AddHours(18);
            chkIsActive.Checked = true;
        }

        private DoctorSchedule? GetSelectedSchedule()
        {
            if (dgvSchedules.SelectedRows.Count > 0 && dgvSchedules.SelectedRows[0].Cells["Id"].Value != null)
            {
                var idValue = dgvSchedules.SelectedRows[0].Cells["Id"].Value;
                if (idValue is Guid id)
                {
                    return _schedules.FirstOrDefault(s => s.Id == id);
                }
                // Если значение пришло как строка, пробуем преобразовать
                if (idValue is string strId && Guid.TryParse(strId, out var parsedId))
                {
                    return _schedules.FirstOrDefault(s => s.Id == parsedId);
                }
            }
            return null;
        }

        private void DgvSchedules_SelectionChanged(object sender, EventArgs e)
        {
            var schedule = GetSelectedSchedule();
            if (schedule != null)
            {
                cmbDayOfWeek.SelectedIndex = schedule.DayOfWeek - 1;
                dtpStartTime.Value = DateTime.Today.Add(schedule.StartTime);
                dtpEndTime.Value = DateTime.Today.Add(schedule.EndTime);
                chkIsActive.Checked = schedule.IsActive;
                btnAddSchedule.Text = "Обновить";
                btnAddSchedule.Tag = schedule.Id;
            }
            else
            {
                btnAddSchedule.Text = "Добавить";
                btnAddSchedule.Tag = null;
            }
        }

        private async void BtnAddSchedule_Click(object sender, EventArgs e)
        {
            if (cmbDayOfWeek.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите день недели", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var startTime = dtpStartTime.Value.TimeOfDay;
            var endTime = dtpEndTime.Value.TimeOfDay;

            if (startTime >= endTime)
            {
                MessageBox.Show("Время начала должно быть меньше времени окончания", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dayOfWeek = cmbDayOfWeek.SelectedIndex + 1;

            // Проверяем, существует ли уже расписание на этот день
            var existingSchedule = _schedules.FirstOrDefault(s => s.DayOfWeek == dayOfWeek);
            if (existingSchedule != null && btnAddSchedule.Tag == null)
            {
                var result = MessageBox.Show(
                    $"Расписание на {cmbDayOfWeek.Text} уже существует.\n\n" +
                    "Хотите заменить существующее расписание?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                // Удаляем существующее расписание
                await _apiService.DeleteScheduleAsync(existingSchedule.Id);
            }

            btnAddSchedule.Enabled = false;
            btnAddSchedule.Text = "Сохранение...";

            try
            {
                var schedule = new CreateScheduleRequest
                {
                    DoctorId = _doctor.Id,
                    DayOfWeek = dayOfWeek,
                    StartTime = startTime,
                    EndTime = endTime,
                    IsActive = chkIsActive.Checked
                };

                // Если редактируем существующее
                if (btnAddSchedule.Tag is Guid scheduleId)
                {
                    await _apiService.DeleteScheduleAsync(scheduleId);
                }

                var result = await _apiService.CreateScheduleAsync(schedule);

                if (result != null)
                {
                    MessageBox.Show("Расписание успешно сохранено!", "Успешно",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    await LoadSchedulesAsync();
                    btnAddSchedule.Text = "Добавить";
                    btnAddSchedule.Tag = null;
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении расписания", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnAddSchedule.Enabled = true;
            }
        }

        private async void BtnEditSchedule_Click(object sender, EventArgs e)
        {
            var schedule = GetSelectedSchedule();
            if (schedule == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            cmbDayOfWeek.SelectedIndex = schedule.DayOfWeek - 1;
            dtpStartTime.Value = DateTime.Today.Add(schedule.StartTime);
            dtpEndTime.Value = DateTime.Today.Add(schedule.EndTime);
            chkIsActive.Checked = schedule.IsActive;
            btnAddSchedule.Text = "Обновить";
            btnAddSchedule.Tag = schedule.Id;
        }

        private async void BtnDeleteSchedule_Click(object sender, EventArgs e)
        {
            var schedule = GetSelectedSchedule();
            if (schedule == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show($"Удалить расписание на {schedule.DayName} ({schedule.TimeRange})?",
                "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var success = await _apiService.DeleteScheduleAsync(schedule.Id);
                    if (success)
                    {
                        MessageBox.Show("Расписание удалено", "Успешно",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        await LoadSchedulesAsync();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при удалении", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
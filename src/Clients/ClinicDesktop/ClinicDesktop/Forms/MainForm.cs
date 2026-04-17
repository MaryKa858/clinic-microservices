using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ClinicDesktop.Models;
using ClinicDesktop.Services;
using Newtonsoft.Json.Linq;

namespace ClinicDesktop.Forms
{
    public partial class MainForm : Form
    {
        private readonly ApiService _apiService;
        private readonly User _currentUser;
        private TabControl _tabControl;
        private Guid? _currentDoctorId;
        private string? _jwtToken;
        public bool IsLogoutRequested { get; private set; } = false;

        public event EventHandler? LogoutRequested;


        public MainForm(ApiService apiService, User currentUser, string jwtToken)
        {

            _apiService = apiService;
            _currentUser = currentUser;
            _currentDoctorId = currentUser.DoctorId;
            _jwtToken = jwtToken;

            // Устанавливаем токен в ApiService
            _apiService.SetToken(jwtToken);




            this.Text = $"Клиника - Управление системой ({_currentUser.DisplayRole}: {_currentUser.FullName})";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);
            this.BackColor = Color.FromArgb(245, 245, 245);

            var menuStrip = CreateMenuStrip();
            var statusStrip = CreateStatusStrip();

            _tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.White
            };

            this.Controls.Add(_tabControl);
            this.Controls.Add(menuStrip);
            this.Controls.Add(statusStrip);

            LoadDashboard();

        }

        private MenuStrip CreateMenuStrip()
        {
            var menuStrip = new MenuStrip();
            menuStrip.BackColor = Color.FromArgb(44, 62, 80);
            menuStrip.ForeColor = Color.White;
            menuStrip.Font = new Font("Segoe UI", 10);

            var fileMenu = new ToolStripMenuItem("Файл");
            fileMenu.DropDownItems.Add("Выход из системы", null, (s, e) => Logout());
            fileMenu.DropDownItems.Add("Закрыть приложение", null, (s, e) => this.Close());
            menuStrip.Items.Add(fileMenu);

            var dashboardMenu = new ToolStripMenuItem("Панель управления");
            dashboardMenu.Click += (s, e) => LoadDashboard();
            menuStrip.Items.Add(dashboardMenu);

            var patientsMenu = new ToolStripMenuItem(_currentUser.Role == "doctor" ? "Мои пациенты" : "Пациенты");
            patientsMenu.DropDownItems.Add("Список пациентов", null, (s, e) => LoadPatientsList());
            if (_currentUser.Role == "admin")
            {
                patientsMenu.DropDownItems.Add("Добавить пациента", null, (s, e) => AddPatient());
            }
            menuStrip.Items.Add(patientsMenu);

            if (_currentUser.Role == "admin")
            {
                var doctorsMenu = new ToolStripMenuItem("Врачи");
                doctorsMenu.DropDownItems.Add("Список врачей", null, (s, e) => LoadDoctorsList());
                doctorsMenu.DropDownItems.Add("Добавить врача", null, (s, e) => AddDoctor());
                doctorsMenu.DropDownItems.Add("Расписание врачей", null, (s, e) => LoadDoctorsSchedule());
                menuStrip.Items.Add(doctorsMenu);

                var servicesMenu = new ToolStripMenuItem("Услуги");
                servicesMenu.DropDownItems.Add("Список услуг", null, (s, e) => LoadServicesList());
                servicesMenu.DropDownItems.Add("Добавить услугу", null, (s, e) => AddService());
                menuStrip.Items.Add(servicesMenu);
            }

            var appointmentsMenu = new ToolStripMenuItem(_currentUser.Role == "doctor" ? "Мои приемы" : "Записи");
            appointmentsMenu.DropDownItems.Add(_currentUser.Role == "doctor" ? "Мои приемы" : "Все записи", null, (s, e) => LoadAppointmentsList());
            appointmentsMenu.DropDownItems.Add(_currentUser.Role == "doctor" ? "Мои приемы на сегодня" : "Записи на сегодня", null, (s, e) => LoadTodayAppointments());
            appointmentsMenu.DropDownItems.Add("Новая запись", null, (s, e) => CreateAppointment());
            menuStrip.Items.Add(appointmentsMenu);

            if (_currentUser.Role == "admin")
            {
                var reportsMenu = new ToolStripMenuItem("Статистика");
                reportsMenu.DropDownItems.Add("Статистика записей", null, (s, e) => LoadStatistics());
                menuStrip.Items.Add(reportsMenu);
            }

            var helpMenu = new ToolStripMenuItem("Справка");
            helpMenu.DropDownItems.Add("О программе", null, (s, e) => ShowAbout());
            menuStrip.Items.Add(helpMenu);

            return menuStrip;
        }

        private StatusStrip CreateStatusStrip()
        {
            var statusStrip = new StatusStrip();
            var lblStatus = new ToolStripStatusLabel("Готов");
            var lblUser = new ToolStripStatusLabel($"Пользователь: {_currentUser.FullName} ({_currentUser.DisplayRole})");
            lblUser.Alignment = ToolStripItemAlignment.Right;
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, lblUser });
            return statusStrip;
        }



        private async void LoadDashboard()
        {
            _tabControl.TabPages.Clear();

            var dashboardPage = new TabPage("Панель управления");
            dashboardPage.BackColor = Color.White;

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                AutoScroll = true,
                BackColor = Color.White
            };

            var welcomeLabel = new Label
            {
                Text = $"Добро пожаловать, {_currentUser.FullName}!",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(0, 0),
                AutoSize = true
            };

            var statsPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 50),
                Width = 1100,
                Height = 140,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0),
                WrapContents = false
            };

            try
            {
                if (_currentUser.Role == "admin")
                {
                    var patients = await _apiService.GetPatientsAsync();
                    AddStatCard(statsPanel, "👥", "Всего пациентов", patients.Count.ToString(), Color.FromArgb(52, 152, 219));

                    var doctors = await _apiService.GetDoctorsAsync();
                    AddStatCard(statsPanel, "👨‍⚕️", "Активных врачей", doctors.Count(d => d.IsActive).ToString(), Color.FromArgb(46, 204, 113));

                    var appointments = await _apiService.GetAppointmentsAsync();
                    var todayAppointments = appointments.Count(a => a.AppointmentDate.Date == DateTime.Today);
                    AddStatCard(statsPanel, "📅", "Записей на сегодня", todayAppointments.ToString(), Color.FromArgb(155, 89, 182));

                    var services = await _apiService.GetServicesAsync();
                    var activeServices = services.Count(s => s.IsActive);
                    AddStatCard(statsPanel, "💊", "Активных услуг", activeServices.ToString(), Color.FromArgb(241, 196, 15));
                }
                else if (_currentUser.Role == "doctor" && _currentDoctorId.HasValue)
                {
                    var appointments = await _apiService.GetDoctorAppointmentsAsync(_currentDoctorId.Value);
                    var todayAppointments = appointments.Count(a => a.AppointmentDate.Date == DateTime.Today && a.Status == "scheduled");
                    var upcomingAppointments = appointments.Count(a => a.AppointmentDate >= DateTime.Today && a.Status == "scheduled");
                    var completedAppointments = appointments.Count(a => a.Status == "completed");

                    AddStatCard(statsPanel, "📅", "Приемов на сегодня", todayAppointments.ToString(), Color.FromArgb(52, 152, 219));
                    AddStatCard(statsPanel, "⏰", "Предстоящих приемов", upcomingAppointments.ToString(), Color.FromArgb(46, 204, 113));
                    AddStatCard(statsPanel, "✅", "Завершенных приемов", completedAppointments.ToString(), Color.FromArgb(155, 89, 182));

                    var patients = appointments.Select(a => a.PatientId).Distinct().Count();
                    AddStatCard(statsPanel, "👥", "Всего пациентов", patients.ToString(), Color.FromArgb(241, 196, 15));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки статистики: {ex.Message}");
            }

            var actionsPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 200),
                Width = 1100,
                Height = 80,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0)
            };

            AddActionButton(actionsPanel, "📝 Новая запись", Color.FromArgb(46, 204, 113), (s, e) => CreateAppointment());
            AddActionButton(actionsPanel, _currentUser.Role == "doctor" ? "📅 Мои приемы на сегодня" : "📅 Сегодня", Color.FromArgb(155, 89, 182), (s, e) => LoadTodayAppointments());

            if (_currentUser.Role == "admin")
            {
                AddActionButton(actionsPanel, "➕ Новый пациент", Color.FromArgb(52, 152, 219), (s, e) => AddPatient());
                AddActionButton(actionsPanel, "📊 Статистика", Color.FromArgb(241, 196, 15), (s, e) => LoadStatistics());
            }

            panel.Controls.Add(welcomeLabel);
            panel.Controls.Add(statsPanel);
            panel.Controls.Add(actionsPanel);

            dashboardPage.Controls.Add(panel);
            _tabControl.TabPages.Add(dashboardPage);
        }

        private void AddStatCard(FlowLayoutPanel panel, string icon, string title, string value, Color color)
        {
            var card = new Panel
            {
                Width = 200,
                Height = 100,
                Margin = new Padding(10, 0, 10, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var iconLabel = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 20),
                Location = new Point(12, 10),
                AutoSize = true
            };

            var valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = color,
                Location = new Point(12, 45),
                AutoSize = true
            };

            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                Location = new Point(12, 75),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { iconLabel, valueLabel, titleLabel });
            panel.Controls.Add(card);
        }

        private void AddActionButton(FlowLayoutPanel panel, string text, Color color, EventHandler clickHandler)
        {
            var button = new Button
            {
                Text = text,
                Width = 180,
                Height = 50,
                Margin = new Padding(10, 0, 10, 0),
                BackColor = color,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.Click += clickHandler;
            panel.Controls.Add(button);
        }

        // ==================== ПАЦИЕНТЫ ====================

        private async void LoadPatientsList()
        {
            var dgvPatients = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };

            var pageTitle = _currentUser.Role == "doctor" ? "Мои пациенты" : "Пациенты";
            var existingPage = _tabControl.TabPages.Cast<TabPage>().FirstOrDefault(p => p.Text == pageTitle);
            if (existingPage != null)
            {
                _tabControl.SelectedTab = existingPage;
                return;
            }

            var patientsPage = new TabPage(pageTitle);
            patientsPage.BackColor = Color.White;
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var searchPanel = new Panel { Height = 40, Dock = DockStyle.Top };
            var txtSearch = new TextBox { Width = 300, Location = new Point(0, 5), Font = new Font("Segoe UI", 11) };
            txtSearch.TextChanged += async (s, e) => await RefreshGrid();
            searchPanel.Controls.Add(txtSearch);



            dgvPatients.CellDoubleClick += async (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvPatients.Rows[e.RowIndex].Tag is Patient patient)
                {
                    var cardForm = new PatientCardForm(_apiService, patient, _currentUser, async () => await RefreshGrid());
                    cardForm.ShowDialog();
                    await RefreshGrid();
                }
            };

            panel.Controls.Add(dgvPatients);
            panel.Controls.Add(searchPanel);
            patientsPage.Controls.Add(panel);
            _tabControl.TabPages.Add(patientsPage);
            _tabControl.SelectedTab = patientsPage;

            async Task RefreshGrid()
            {
                List<Patient> patients;

                if (_currentUser.Role == "doctor" && _currentDoctorId.HasValue)
                {
                    var appointments = await _apiService.GetDoctorAppointmentsAsync(_currentDoctorId.Value);
                    var patientIds = appointments.Select(a => a.PatientId).Distinct();
                    var allPatients = await _apiService.GetPatientsAsync();
                    patients = allPatients.Where(p => patientIds.Contains(p.Id)).ToList();
                }
                else
                {
                    patients = await _apiService.GetPatientsAsync();
                }

                var searchTerm = txtSearch.Text.Trim();
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    patients = patients.Where(p => p.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                                    p.Phone.Contains(searchTerm)).ToList();
                }

                dgvPatients.DataSource = null;
                dgvPatients.Columns.Clear();

                dgvPatients.Columns.Add("Id", "ID");
                dgvPatients.Columns["Id"].Visible = false;
                dgvPatients.Columns.Add("FullName", "ФИО");
                dgvPatients.Columns.Add("Phone", "Телефон");
                dgvPatients.Columns.Add("Email", "Email");
                dgvPatients.Columns.Add("Age", "Возраст");

                foreach (var patient in patients)
                {
                    int rowIndex = dgvPatients.Rows.Add();
                    dgvPatients.Rows[rowIndex].Cells["Id"].Value = patient.Id;
                    dgvPatients.Rows[rowIndex].Cells["FullName"].Value = patient.FullName;
                    dgvPatients.Rows[rowIndex].Cells["Phone"].Value = patient.Phone;
                    dgvPatients.Rows[rowIndex].Cells["Email"].Value = patient.Email;
                    dgvPatients.Rows[rowIndex].Cells["Age"].Value = patient.Age;
                    dgvPatients.Rows[rowIndex].Tag = patient;
                }

                if (_currentUser.Role == "admin")
                {
                    var deleteButton = panel.Controls.OfType<Button>().FirstOrDefault(b => b.Text == "Удалить");
                    if (deleteButton != null) panel.Controls.Remove(deleteButton);

                    deleteButton = new Button
                    {
                        Text = "Удалить",
                        Dock = DockStyle.Bottom,
                        Height = 40,
                        BackColor = Color.FromArgb(231, 76, 60),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat
                    };
                    deleteButton.Click += async (s, e) =>
                    {
                        if (dgvPatients.SelectedRows.Count > 0 && dgvPatients.SelectedRows[0].Tag is Patient patient)
                        {
                            if (MessageBox.Show($"Удалить пациента {patient.FullName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                            {
                                await _apiService.DeletePatientAsync(patient.Id);
                                await RefreshGrid();
                            }
                        }
                    };
                    panel.Controls.Add(deleteButton);
                    deleteButton.BringToFront();
                }
            }

            await RefreshGrid();
        }

        private void AddPatient()
        {
            var form = new PatientEditForm(_apiService, null, true);
            form.ShowDialog();
            LoadPatientsList();
        }

        // ==================== ВРАЧИ (только для админа) ====================

        private async void LoadDoctorsList()
        {
            if (_currentUser.Role != "admin") return;

            var existingPage = _tabControl.TabPages.Cast<TabPage>().FirstOrDefault(p => p.Text == "Врачи");
            if (existingPage != null)
            {
                _tabControl.SelectedTab = existingPage;
                return;
            }

            var doctorsPage = new TabPage("Врачи");
            doctorsPage.BackColor = Color.White;
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var dgvDoctors = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };

            var buttonPanel = new Panel { Height = 50, Dock = DockStyle.Bottom };
            var btnSchedule = new Button { Text = "Расписание", Width = 120, Height = 35, Location = new Point(10, 8), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnDelete = new Button { Text = "Удалить", Width = 120, Height = 35, Location = new Point(140, 8), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            buttonPanel.Controls.Add(btnSchedule);
            buttonPanel.Controls.Add(btnDelete);

            panel.Controls.Add(dgvDoctors);
            panel.Controls.Add(buttonPanel);
            doctorsPage.Controls.Add(panel);
            _tabControl.TabPages.Add(doctorsPage);
            _tabControl.SelectedTab = doctorsPage;

            var doctors = await _apiService.GetDoctorsAsync();
            dgvDoctors.Columns.Add("Id", "ID");
            dgvDoctors.Columns["Id"].Visible = false;
            dgvDoctors.Columns.Add("FullName", "ФИО");
            dgvDoctors.Columns.Add("Specialization", "Специализация");
            dgvDoctors.Columns.Add("Phone", "Телефон");
            dgvDoctors.Columns.Add("Email", "Email");
            dgvDoctors.Columns.Add("Status", "Статус");

            foreach (var doctor in doctors)
            {
                dgvDoctors.Rows.Add(doctor.Id, doctor.FullName, doctor.Specialization, doctor.Phone, doctor.Email, doctor.IsActive ? "Активен" : "Не активен");
            }

            btnSchedule.Click += (s, e) =>
            {
                if (dgvDoctors.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvDoctors.SelectedRows[0].Cells["Id"].Value;
                    LoadDoctorSchedule(id);
                }
            };

            btnDelete.Click += async (s, e) =>
            {
                if (dgvDoctors.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvDoctors.SelectedRows[0].Cells["Id"].Value;
                    var name = dgvDoctors.SelectedRows[0].Cells["FullName"].Value?.ToString();
                    if (MessageBox.Show($"Удалить врача {name}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        await _apiService.DeleteDoctorAsync(id);
                        doctorsPage.Dispose();
                        LoadDoctorsList();
                    }
                }
            };
        }

        private async void LoadDoctorSchedule(Guid doctorId)
        {
            var pageTitle = $"Расписание врача";
            var existingPage = _tabControl.TabPages.Cast<TabPage>().FirstOrDefault(p => p.Text == pageTitle);
            if (existingPage != null)
            {
                _tabControl.SelectedTab = existingPage;
                return;
            }

            var schedulePage = new TabPage(pageTitle);
            schedulePage.BackColor = Color.White;
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var dgvSchedule = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };

            var schedules = await _apiService.GetDoctorSchedulesAsync(doctorId);

            dgvSchedule.Columns.Add("Day", "День недели");
            dgvSchedule.Columns.Add("Time", "Время работы");
            dgvSchedule.Columns.Add("Status", "Статус");

            var dayNames = new[] { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота", "Воскресенье" };

            foreach (var schedule in schedules.OrderBy(s => s.DayOfWeek))
            {
                dgvSchedule.Rows.Add(dayNames[schedule.DayOfWeek - 1], schedule.TimeRange, schedule.IsActive ? "Активно" : "Не активно");
            }

            if (schedules.Count == 0)
            {
                dgvSchedule.Rows.Add("Расписание не установлено", "-", "-");
            }

            panel.Controls.Add(dgvSchedule);
            schedulePage.Controls.Add(panel);
            _tabControl.TabPages.Add(schedulePage);
            _tabControl.SelectedTab = schedulePage;
        }

        private async void LoadDoctorsSchedule()
        {
            if (_currentUser.Role != "admin") return;

            var doctors = await _apiService.GetDoctorsAsync();
            if (doctors.Any())
            {
                LoadDoctorSchedule(doctors.First().Id);
            }
            else
            {
                MessageBox.Show("Нет зарегистрированных врачей", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddDoctor()
        {
            if (_currentUser.Role != "admin") return;
            var form = new DoctorEditForm(_apiService, null, true);
            form.ShowDialog();
            LoadDoctorsList();
        }

        // ==================== УСЛУГИ (только для админа) ====================

        private async void LoadServicesList()
        {
            if (_currentUser.Role != "admin") return;

            var existingPage = _tabControl.TabPages.Cast<TabPage>().FirstOrDefault(p => p.Text == "Услуги");
            if (existingPage != null)
            {
                _tabControl.SelectedTab = existingPage;
                return;
            }

            var servicesPage = new TabPage("Услуги");
            servicesPage.BackColor = Color.White;
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var dgvServices = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };

            var buttonPanel = new Panel { Height = 50, Dock = DockStyle.Bottom };
            var btnDelete = new Button { Text = "Удалить", Width = 120, Height = 35, Location = new Point(10, 8), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            buttonPanel.Controls.Add(btnDelete);
            panel.Controls.Add(dgvServices);
            panel.Controls.Add(buttonPanel);
            servicesPage.Controls.Add(panel);
            _tabControl.TabPages.Add(servicesPage);
            _tabControl.SelectedTab = servicesPage;

            var services = await _apiService.GetServicesAsync();

            dgvServices.Columns.Add("Id", "ID");
            dgvServices.Columns["Id"].Visible = false;
            dgvServices.Columns.Add("Name", "Название");
            dgvServices.Columns.Add("Duration", "Длительность");
            dgvServices.Columns.Add("Price", "Цена");
            dgvServices.Columns.Add("Status", "Статус");

            foreach (var service in services)
            {
                dgvServices.Rows.Add(service.Id, service.Name, service.DurationFormatted, service.DisplayPrice, service.IsActive ? "Активна" : "Не активна");
            }

            btnDelete.Click += async (s, e) =>
            {
                if (dgvServices.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvServices.SelectedRows[0].Cells["Id"].Value;
                    var name = dgvServices.SelectedRows[0].Cells["Name"].Value?.ToString();
                    if (MessageBox.Show($"Удалить услугу '{name}'?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        await _apiService.DeleteServiceAsync(id);
                        servicesPage.Dispose();
                        LoadServicesList();
                    }
                }
            };
        }

        private void AddService()
        {
            if (_currentUser.Role != "admin") return;
            var form = new ServiceEditForm(_apiService, null, true);
            form.ShowDialog();
            LoadServicesList();
        }

        // ==================== ЗАПИСИ ====================

        private async void LoadAppointmentsList()
        {
            var pageTitle = _currentUser.Role == "doctor" ? "Мои приемы" : "Все записи";
            var existingPage = _tabControl.TabPages.Cast<TabPage>().FirstOrDefault(p => p.Text == pageTitle);
            if (existingPage != null)
            {
                _tabControl.SelectedTab = existingPage;
                return;
            }

            var appointmentsPage = new TabPage(pageTitle);
            appointmentsPage.BackColor = Color.White;
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var filterPanel = new Panel { Height = 50, Dock = DockStyle.Top };
            var dtpStart = new DateTimePicker { Width = 150, Location = new Point(0, 10) };
            var dtpEnd = new DateTimePicker { Width = 150, Location = new Point(160, 10) };
            var btnFilter = new Button { Text = "Фильтр", Width = 80, Height = 30, Location = new Point(320, 8), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            dtpStart.Value = DateTime.Today.AddDays(-30);
            dtpEnd.Value = DateTime.Today.AddDays(30);

            filterPanel.Controls.AddRange(new Control[] { dtpStart, dtpEnd, btnFilter });

            var dgvAppointments = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };

            dgvAppointments.CellDoubleClick += async (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvAppointments.Rows[e.RowIndex].Cells["PatientId"].Value is Guid patientId)
                {
                    var patient = await _apiService.GetPatientByIdAsync(patientId);
                    if (patient != null)
                    {
                        var cardForm = new PatientCardForm(_apiService, patient, _currentUser, () =>
                        {
                            LoadAppointments(dtpStart.Value, dtpEnd.Value);
                        });
                        cardForm.ShowDialog();
                        await LoadAppointments(dtpStart.Value, dtpEnd.Value);
                    }
                }
            };

            var buttonPanel = new Panel { Height = 50, Dock = DockStyle.Bottom };
            var btnComplete = new Button { Text = "Завершить", Width = 100, Height = 35, Location = new Point(10, 8), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnNoShow = new Button { Text = "Неявка", Width = 100, Height = 35, Location = new Point(120, 8), BackColor = Color.FromArgb(243, 156, 18), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnCancel = new Button { Text = "Отменить", Width = 100, Height = 35, Location = new Point(230, 8), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnCard = new Button { Text = "Карточка пациента", Width = 140, Height = 35, Location = new Point(340, 8), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            buttonPanel.Controls.AddRange(new Control[] { btnComplete, btnNoShow, btnCancel, btnCard });

            panel.Controls.Add(dgvAppointments);
            panel.Controls.Add(filterPanel);
            panel.Controls.Add(buttonPanel);
            appointmentsPage.Controls.Add(panel);
            _tabControl.TabPages.Add(appointmentsPage);
            _tabControl.SelectedTab = appointmentsPage;

            async Task LoadAppointments(DateTime start, DateTime end)
            {
                List<Appointment> appointments;

                if (_currentUser.Role == "doctor" && _currentDoctorId.HasValue)
                {
                    var allAppointments = await _apiService.GetDoctorAppointmentsAsync(_currentDoctorId.Value);
                    appointments = allAppointments.Where(a => a.AppointmentDate >= start && a.AppointmentDate <= end).OrderByDescending(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime).ToList();
                }
                else
                {
                    var allAppointments = await _apiService.GetAppointmentsAsync();
                    appointments = allAppointments.Where(a => a.AppointmentDate >= start && a.AppointmentDate <= end).OrderByDescending(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime).ToList();
                }

                dgvAppointments.DataSource = null;
                dgvAppointments.Columns.Clear();

                dgvAppointments.Columns.Add("Id", "ID");
                dgvAppointments.Columns["Id"].Visible = false;
                dgvAppointments.Columns.Add("DateTime", "Дата и время");
                dgvAppointments.Columns.Add("Patient", "Пациент");
                dgvAppointments.Columns.Add("PatientId", "PatientId");
                dgvAppointments.Columns["PatientId"].Visible = false;
                dgvAppointments.Columns.Add("Doctor", "Врач");
                dgvAppointments.Columns.Add("Service", "Услуга");
                dgvAppointments.Columns.Add("Status", "Статус");

                foreach (var app in appointments)
                {
                    int rowIndex = dgvAppointments.Rows.Add();
                    dgvAppointments.Rows[rowIndex].Cells["Id"].Value = app.Id;
                    dgvAppointments.Rows[rowIndex].Cells["DateTime"].Value = app.FormattedDateTime;
                    dgvAppointments.Rows[rowIndex].Cells["Patient"].Value = app.PatientFullName;
                    dgvAppointments.Rows[rowIndex].Cells["PatientId"].Value = app.PatientId;
                    dgvAppointments.Rows[rowIndex].Cells["Doctor"].Value = app.DoctorFullName;
                    dgvAppointments.Rows[rowIndex].Cells["Service"].Value = app.ServiceName;
                    dgvAppointments.Rows[rowIndex].Cells["Status"].Value = app.DisplayStatus;

                    switch (app.Status)
                    {
                        case "scheduled":
                            dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(227, 242, 253);
                            break;
                        case "completed":
                            dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 232);
                            break;
                        case "cancelled":
                            dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224);
                            break;
                        case "no_show":
                            dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238);
                            break;
                    }
                }
            }

            btnFilter.Click += async (s, e) => await LoadAppointments(dtpStart.Value, dtpEnd.Value);

            btnComplete.Click += async (s, e) =>
            {
                if (dgvAppointments.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvAppointments.SelectedRows[0].Cells["Id"].Value;
                    await _apiService.UpdateAppointmentStatusAsync(id, "completed");
                    await LoadAppointments(dtpStart.Value, dtpEnd.Value);
                }
            };

            btnNoShow.Click += async (s, e) =>
            {
                if (dgvAppointments.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvAppointments.SelectedRows[0].Cells["Id"].Value;
                    await _apiService.UpdateAppointmentStatusAsync(id, "no_show");
                    await LoadAppointments(dtpStart.Value, dtpEnd.Value);
                }
            };

            btnCancel.Click += async (s, e) =>
            {
                if (dgvAppointments.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvAppointments.SelectedRows[0].Cells["Id"].Value;
                    await _apiService.CancelAppointmentAsync(id);
                    await LoadAppointments(dtpStart.Value, dtpEnd.Value);
                }
            };

            btnCard.Click += async (s, e) =>
            {
                if (dgvAppointments.SelectedRows.Count > 0)
                {
                    var patientId = (Guid)dgvAppointments.SelectedRows[0].Cells["PatientId"].Value;
                    var patient = await _apiService.GetPatientByIdAsync(patientId);
                    if (patient != null)
                    {
                        var cardForm = new PatientCardForm(_apiService, patient, _currentUser, () =>
                        {
                            LoadAppointments(dtpStart.Value, dtpEnd.Value);
                        });
                        cardForm.ShowDialog();
                        await LoadAppointments(dtpStart.Value, dtpEnd.Value);
                    }
                }
            };

            await LoadAppointments(dtpStart.Value, dtpEnd.Value);
        }

        private async void LoadTodayAppointments()
        {
            var pageTitle = _currentUser.Role == "doctor" ? "Мои приемы на сегодня" : "Записи на сегодня";
            var existingPage = _tabControl.TabPages.Cast<TabPage>().FirstOrDefault(p => p.Text == pageTitle);
            if (existingPage != null)
            {
                _tabControl.SelectedTab = existingPage;
                return;
            }

            var todayPage = new TabPage(pageTitle);
            todayPage.BackColor = Color.White;
            var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            var dgvAppointments = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                Font = new Font("Segoe UI", 10)
            };

            dgvAppointments.CellDoubleClick += async (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvAppointments.Rows[e.RowIndex].Cells["PatientId"].Value is Guid patientId)
                {
                    var patient = await _apiService.GetPatientByIdAsync(patientId);
                    if (patient != null)
                    {
                        var cardForm = new PatientCardForm(_apiService, patient, _currentUser, () =>
                        {
                            LoadToday();
                        });
                        cardForm.ShowDialog();
                        await LoadToday();
                    }
                }
            };

            var buttonPanel = new Panel { Height = 50, Dock = DockStyle.Bottom };
            var btnComplete = new Button { Text = "Завершить", Width = 100, Height = 35, Location = new Point(10, 8), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnNoShow = new Button { Text = "Неявка", Width = 100, Height = 35, Location = new Point(120, 8), BackColor = Color.FromArgb(243, 156, 18), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnCancel = new Button { Text = "Отменить", Width = 100, Height = 35, Location = new Point(230, 8), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnCard = new Button { Text = "Карточка пациента", Width = 140, Height = 35, Location = new Point(340, 8), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            buttonPanel.Controls.AddRange(new Control[] { btnComplete, btnNoShow, btnCancel, btnCard });

            panel.Controls.Add(dgvAppointments);
            panel.Controls.Add(buttonPanel);
            todayPage.Controls.Add(panel);
            _tabControl.TabPages.Add(todayPage);
            _tabControl.SelectedTab = todayPage;

            async Task LoadToday()
            {
                List<Appointment> appointments;

                if (_currentUser.Role == "doctor" && _currentDoctorId.HasValue)
                {
                    var allAppointments = await _apiService.GetDoctorAppointmentsAsync(_currentDoctorId.Value);
                    appointments = allAppointments.Where(a => a.AppointmentDate.Date == DateTime.Today).OrderBy(a => a.AppointmentTime).ToList();
                }
                else
                {
                    var allAppointments = await _apiService.GetAppointmentsAsync();
                    appointments = allAppointments.Where(a => a.AppointmentDate.Date == DateTime.Today).OrderBy(a => a.AppointmentTime).ToList();
                }

                dgvAppointments.DataSource = null;
                dgvAppointments.Columns.Clear();

                dgvAppointments.Columns.Add("Id", "ID");
                dgvAppointments.Columns["Id"].Visible = false;
                dgvAppointments.Columns.Add("Time", "Время");
                dgvAppointments.Columns.Add("Patient", "Пациент");
                dgvAppointments.Columns.Add("PatientId", "PatientId");
                dgvAppointments.Columns["PatientId"].Visible = false;
                dgvAppointments.Columns.Add("Doctor", "Врач");
                dgvAppointments.Columns.Add("Service", "Услуга");
                dgvAppointments.Columns.Add("Status", "Статус");

                foreach (var app in appointments)
                {
                    int rowIndex = dgvAppointments.Rows.Add();
                    dgvAppointments.Rows[rowIndex].Cells["Id"].Value = app.Id;
                    dgvAppointments.Rows[rowIndex].Cells["Time"].Value = app.AppointmentTime.ToString(@"hh\:mm");
                    dgvAppointments.Rows[rowIndex].Cells["Patient"].Value = app.PatientFullName;
                    dgvAppointments.Rows[rowIndex].Cells["PatientId"].Value = app.PatientId;
                    dgvAppointments.Rows[rowIndex].Cells["Doctor"].Value = app.DoctorFullName;
                    dgvAppointments.Rows[rowIndex].Cells["Service"].Value = app.ServiceName;
                    dgvAppointments.Rows[rowIndex].Cells["Status"].Value = app.DisplayStatus;

                    switch (app.Status)
                    {
                        case "scheduled":
                            dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(227, 242, 253);
                            break;
                        case "completed":
                            dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(232, 245, 232);
                            break;
                        case "cancelled":
                            dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 224);
                            break;
                        case "no_show":
                            dgvAppointments.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 238);
                            break;
                    }
                }
            }

            btnComplete.Click += async (s, e) =>
            {
                if (dgvAppointments.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvAppointments.SelectedRows[0].Cells["Id"].Value;
                    await _apiService.UpdateAppointmentStatusAsync(id, "completed");
                    await LoadToday();
                }
            };

            btnNoShow.Click += async (s, e) =>
            {
                if (dgvAppointments.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvAppointments.SelectedRows[0].Cells["Id"].Value;
                    await _apiService.UpdateAppointmentStatusAsync(id, "no_show");
                    await LoadToday();
                }
            };

            btnCancel.Click += async (s, e) =>
            {
                if (dgvAppointments.SelectedRows.Count > 0)
                {
                    var id = (Guid)dgvAppointments.SelectedRows[0].Cells["Id"].Value;
                    await _apiService.CancelAppointmentAsync(id);
                    await LoadToday();
                }
            };

            btnCard.Click += async (s, e) =>
            {
                if (dgvAppointments.SelectedRows.Count > 0)
                {
                    var patientId = (Guid)dgvAppointments.SelectedRows[0].Cells["PatientId"].Value;
                    var patient = await _apiService.GetPatientByIdAsync(patientId);
                    if (patient != null)
                    {
                        var cardForm = new PatientCardForm(_apiService, patient, _currentUser, () =>
                        {
                            LoadToday();
                        });
                        cardForm.ShowDialog();
                        await LoadToday();
                    }
                }
            };

            await LoadToday();
        }

        private void CreateAppointment()
        {
            var form = new AppointmentEditForm(_apiService);
            form.ShowDialog();
            if (_tabControl.SelectedTab?.Text.Contains("приемы") == true || _tabControl.SelectedTab?.Text.Contains("Записи") == true)
            {
                if (_tabControl.SelectedTab.Text.Contains("сегодня"))
                    LoadTodayAppointments();
                else
                    LoadAppointmentsList();
            }
        }

        // ==================== СТАТИСТИКА ====================

        private async void LoadStatistics()
        {
            if (_currentUser.Role != "admin") return;

            var existingPage = _tabControl.TabPages.Cast<TabPage>().FirstOrDefault(p => p.Text == "Статистика");
            if (existingPage != null)
            {
                _tabControl.SelectedTab = existingPage;
                return;
            }

            var statsPage = new TabPage("Статистика");
            statsPage.BackColor = Color.White;

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(20),
                BackColor = Color.White
            };
            mainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 0, 0, 15),
                Height = 40
            };

            var lblPeriod = new Label
            {
                Text = "Период:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Size = new Size(60, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var dtpStart = new DateTimePicker
            {
                Width = 150,
                Height = 30,
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short
            };
            dtpStart.Value = DateTime.Today.AddDays(-30);

            var lblTo = new Label
            {
                Text = "по",
                Font = new Font("Segoe UI", 10),
                Size = new Size(30, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var dtpEnd = new DateTimePicker
            {
                Width = 150,
                Height = 30,
                Font = new Font("Segoe UI", 10),
                Format = DateTimePickerFormat.Short
            };
            dtpEnd.Value = DateTime.Today;

            var btnLoad = new Button
            {
                Text = "Показать",
                Width = 100,
                Height = 32,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLoad.FlatAppearance.BorderSize = 0;

            filterPanel.Controls.AddRange(new Control[] { lblPeriod, dtpStart, lblTo, dtpEnd, btnLoad });

            var cardsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 10, 0, 20),
                Height = 120,
                WrapContents = false
            };

            var detailsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            mainPanel.Controls.Add(filterPanel, 0, 0);
            mainPanel.Controls.Add(cardsPanel, 0, 1);
            mainPanel.Controls.Add(detailsPanel, 0, 2);
            statsPage.Controls.Add(mainPanel);
            _tabControl.TabPages.Add(statsPage);
            _tabControl.SelectedTab = statsPage;

            async Task LoadStatisticsData(DateTime start, DateTime end)
            {
                cardsPanel.Controls.Clear();
                detailsPanel.Controls.Clear();

                try
                {
                    var stats = await _apiService.GetStatisticsAsync(start, end);

                    if (stats == null)
                    {
                        var errorLabel = new Label
                        {
                            Text = "Не удалось загрузить статистику",
                            ForeColor = Color.Red,
                            Dock = DockStyle.Fill,
                            TextAlign = ContentAlignment.MiddleCenter
                        };
                        detailsPanel.Controls.Add(errorLabel);
                        return;
                    }

                    var statsJson = stats.ToString();
                    var statsObj = JObject.Parse(statsJson);

                    int totalAppointments = statsObj["totalAppointments"]?.Value<int>() ?? 0;
                    int uniquePatients = statsObj["uniquePatients"]?.Value<int>() ?? 0;
                    int uniqueDoctors = statsObj["uniqueDoctors"]?.Value<int>() ?? 0;

                    AddStatCardSimple(cardsPanel, "📊", "Всего записей", totalAppointments.ToString());
                    AddStatCardSimple(cardsPanel, "👥", "Уникальных пациентов", uniquePatients.ToString());
                    AddStatCardSimple(cardsPanel, "👨‍⚕️", "Уникальных врачей", uniqueDoctors.ToString());

                    var periodLabel = new Label
                    {
                        Text = $"Статистика за период: {start:dd.MM.yyyy} - {end:dd.MM.yyyy}",
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        Dock = DockStyle.Top,
                        Padding = new Padding(0, 0, 0, 15),
                        Height = 35
                    };
                    detailsPanel.Controls.Add(periodLabel);

                    var statusStats = statsObj["byStatus"] as JObject;

                    if (statusStats != null && statusStats.HasValues)
                    {
                        int yPos = 50;
                        var statusNames = new Dictionary<string, string>
                        {
                            { "scheduled", "Запланированы" },
                            { "completed", "Завершены" },
                            { "cancelled", "Отменены" },
                            { "no_show", "Неявки" }
                        };

                        int total = 0;
                        foreach (var prop in statusStats.Properties())
                        {
                            total += prop.Value.Value<int>();
                        }

                        foreach (var prop in statusStats.Properties())
                        {
                            var displayName = statusNames.ContainsKey(prop.Name) ? statusNames[prop.Name] : prop.Name;
                            int count = prop.Value.Value<int>();
                            int percentage = total > 0 ? (count * 100 / total) : 0;

                            var statusLabel = new Label
                            {
                                Text = $"{displayName}: {count} записей ({percentage}%)",
                                Location = new Point(0, yPos),
                                AutoSize = true,
                                Font = new Font("Segoe UI", 11),
                                ForeColor = Color.FromArgb(80, 80, 80)
                            };

                            var progressPanel = new Panel
                            {
                                Location = new Point(0, yPos + 25),
                                Width = 500,
                                Height = 20,
                                BackColor = Color.FromArgb(240, 240, 240)
                            };

                            var progressBar = new Panel
                            {
                                Width = (int)(500 * percentage / 100.0),
                                Height = 20,
                                BackColor = prop.Name switch
                                {
                                    "scheduled" => Color.FromArgb(52, 152, 219),
                                    "completed" => Color.FromArgb(46, 204, 113),
                                    "cancelled" => Color.FromArgb(243, 156, 18),
                                    "no_show" => Color.FromArgb(231, 76, 60),
                                    _ => Color.Gray
                                }
                            };

                            progressPanel.Controls.Add(progressBar);
                            detailsPanel.Controls.Add(statusLabel);
                            detailsPanel.Controls.Add(progressPanel);
                            yPos += 55;
                        }
                    }
                    else
                    {
                        var noDataLabel = new Label
                        {
                            Text = "Нет данных о статусах за выбранный период",
                            ForeColor = Color.Gray,
                            Location = new Point(0, 50),
                            AutoSize = true
                        };
                        detailsPanel.Controls.Add(noDataLabel);
                    }
                }
                catch (Exception ex)
                {
                    detailsPanel.Controls.Clear();
                    var errorLabel = new Label
                    {
                        Text = $"Ошибка загрузки статистики: {ex.Message}",
                        ForeColor = Color.Red,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    detailsPanel.Controls.Add(errorLabel);
                }
            }

            btnLoad.Click += async (s, e) => await LoadStatisticsData(dtpStart.Value, dtpEnd.Value);
            await LoadStatisticsData(dtpStart.Value, dtpEnd.Value);
        }

        private void AddStatCardSimple(FlowLayoutPanel panel, string icon, string title, string value)
        {
            var card = new Panel
            {
                Width = 180,
                Height = 90,
                Margin = new Padding(10, 0, 10, 0),
                BackColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var iconLabel = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 20),
                Location = new Point(12, 10),
                AutoSize = true
            };

            var valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 152, 219),
                Location = new Point(12, 45),
                AutoSize = true
            };

            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Location = new Point(12, 70),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { iconLabel, valueLabel, titleLabel });
            panel.Controls.Add(card);
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                "Клиника - Система управления\n" +
                "Версия 2.0.0\n\n" +
                "Микросервисная архитектура\n" +
                "© 2024 Все права защищены",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /*protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!IsLogoutRequested)
            {
                if (MessageBox.Show("Вы уверены, что хотите выйти из приложения?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
            base.OnFormClosing(e);
        }*/

        private void Logout()
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                IsLogoutRequested = true;
                LogoutRequested?.Invoke(this, EventArgs.Empty);  // Вызываем событие
                this.Close();  // Закрываем форму
            }
        }
    }
}
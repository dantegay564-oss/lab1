using BusinessLayer;
using ServiceLayer;

namespace PresentationLayer;

public class MainForm : Form
{
    private readonly HospitalService _service = new();
    private readonly ListBox _patients = new() { Dock = DockStyle.Fill };
    private readonly TextBox _card = new() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private readonly ListBox _appointments = new() { Dock = DockStyle.Fill };
    private readonly Label _status = new() { Dock = DockStyle.Bottom, Height = 28, TextAlign = ContentAlignment.MiddleLeft };
    private readonly TextBox _name = new() { Width = 220 };
    private readonly NumericUpDown _age = new() { Width = 80, Minimum = 0, Maximum = 120 };
    private readonly TextBox _phone = new() { Width = 160 };
    private readonly TextBox _diagnosis = new() { Width = 220 };
    private readonly ComboBox _department = new() { Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _doctor = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _appointmentType = new() { Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _appointmentName = new() { Width = 220 };
    private readonly TextBox _appointmentDetails = new() { Width = 220 };
    private readonly ComboBox _executor = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };

    private Patient? SelectedPatient => _patients.SelectedItem as Patient;
    public MainForm()
    {
        Text = "Информационная система больницы"; Width = 1100; Height = 720; StartPosition = FormStartPosition.CenterScreen;
        BuildInterface(); RefreshAll();
    }
    private void BuildInterface()
    {
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var patientsTab = new TabPage("Пациенты и ЭМК");
        var staffTab = new TabPage("Персонал и отделения");
        tabs.TabPages.Add(patientsTab); tabs.TabPages.Add(staffTab); Controls.Add(tabs); Controls.Add(_status);

        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 300 };
        patientsTab.Controls.Add(split);
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) }; split.Panel1.Controls.Add(left);
        left.Controls.Add(new Label { Text = "Список пациентов", Dock = DockStyle.Top, Height = 28, Font = new Font(Font, FontStyle.Bold) });
        _patients.Dock = DockStyle.Fill; left.Controls.Add(_patients);
        var addButton = new Button { Text = "Добавить пациента", Dock = DockStyle.Bottom, Height = 36 }; addButton.Click += (_, _) => AddPatient(); left.Controls.Add(addButton);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(8) };
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 35)); right.RowStyles.Add(new RowStyle(SizeType.Percent, 30)); right.RowStyles.Add(new RowStyle(SizeType.Percent, 25)); right.RowStyles.Add(new RowStyle(SizeType.Percent, 10)); split.Panel2.Controls.Add(right);
        right.Controls.Add(Group("Электронная медицинская карта", _card), 0, 0);
        right.Controls.Add(Group("Назначения пациента", _appointments), 0, 1);
        right.Controls.Add(BuildAppointmentPanel(), 0, 2);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill };
        var complete = new Button { Text = "Выполнить выбранное назначение", AutoSize = true }; complete.Click += (_, _) => CompleteAppointment();
        var discharge = new Button { Text = "Выписать и создать эпикриз", AutoSize = true }; discharge.Click += (_, _) => DischargePatient();
        actions.Controls.Add(complete); actions.Controls.Add(discharge); right.Controls.Add(actions, 0, 3);
        _patients.SelectedIndexChanged += (_, _) => RefreshPatientDetails();

        var staffGrid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true, AllowUserToAddRows = false, DataSource = _service.Data.Staff };
        var departments = new ListBox { Dock = DockStyle.Fill, DataSource = _service.Data.Departments };
        var staffLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        staffLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65)); staffLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        staffLayout.Controls.Add(Group("Сотрудники", staffGrid), 0, 0); staffLayout.Controls.Add(Group("Отделения", departments), 1, 0); staffTab.Controls.Add(staffLayout);
    }
    private static GroupBox Group(string title, Control content)
    {
        var group = new GroupBox { Text = title, Dock = DockStyle.Fill, Padding = new Padding(8) }; content.Dock = DockStyle.Fill; group.Controls.Add(content); return group;
    }
    private Control BuildAppointmentPanel()
    {
        var panel = new GroupBox { Text = "Добавить назначение", Dock = DockStyle.Fill, Padding = new Padding(8) };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true };
        _appointmentType.Items.AddRange(new object[] { "Медикаментозное", "Диагностическое", "Профилактическое" }); _appointmentType.SelectedIndex = 0;
        flow.Controls.Add(new Label { Text = "Тип:", AutoSize = true }); flow.Controls.Add(_appointmentType);
        flow.Controls.Add(new Label { Text = "Название:", AutoSize = true }); flow.Controls.Add(_appointmentName);
        flow.Controls.Add(new Label { Text = "Дозировка / количество / описание:", AutoSize = true }); flow.Controls.Add(_appointmentDetails);
        var add = new Button { Text = "Добавить назначение", AutoSize = true }; add.Click += (_, _) => AddAppointment(); flow.Controls.Add(add);
        panel.Controls.Add(flow); return panel;
    }
    private void AddPatient()
    {
        using var dialog = new Form { Text = "Новый пациент", Width = 500, Height = 390, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 7 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));

        var name = new TextBox();
        var age = new NumericUpDown { Minimum = 0, Maximum = 120 };
        var phone = new TextBox();
        var diagnosis = new TextBox();
        var dept = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = _service.Data.Departments.ToList() };
        var doctors = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DataSource = _service.Data.Staff.Where(s => s.Position == "Врач").Select(s => s.FullName).ToList() };

        AddRow(layout, 0, "ФИО:", name);
        AddRow(layout, 1, "Возраст:", age);
        AddRow(layout, 2, "Телефон:", phone);
        AddRow(layout, 3, "Диагноз:", diagnosis);
        AddRow(layout, 4, "Отделение:", dept);
        AddRow(layout, 5, "Лечащий врач:", doctors);

        var save = new Button { Text = "Сохранить", DialogResult = DialogResult.OK, Dock = DockStyle.Right, Width = 110 };
        layout.Controls.Add(save, 1, 6);
        dialog.Controls.Add(layout);
        dialog.AcceptButton = save;

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _service.AddPatient(new Patient { FullName = name.Text.Trim(), Age = (int)age.Value, Phone = phone.Text.Trim(), Diagnosis = diagnosis.Text.Trim(), Department = dept.Text, Doctor = doctors.Text });
            RefreshAll(); _status.Text = "Пациент успешно добавлен.";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    private static void AddRow(TableLayoutPanel layout, int row, string label, Control control)
    {
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43)); layout.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row); control.Dock = DockStyle.Fill; layout.Controls.Add(control, 1, row);
    }
    private void AddAppointment()
    {
        if (SelectedPatient == null) { MessageBox.Show("Сначала выберите пациента."); return; }
        try
        {
            _service.AddAppointment(SelectedPatient, new Appointment { Type = _appointmentType.Text, Name = _appointmentName.Text.Trim(), Details = _appointmentDetails.Text.Trim() });
            _appointmentName.Clear(); _appointmentDetails.Clear(); RefreshPatientDetails(); _status.Text = "Назначение добавлено.";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void CompleteAppointment()
    {
        if (SelectedPatient == null || _appointments.SelectedItem is not Appointment appointment) { MessageBox.Show("Выберите пациента и назначение."); return; }
        var requiredPosition = appointment.Type == "Медикаментозное" ? "Медсестра" : "Врач";
        var workers = _service.Data.Staff.Where(s => s.Position == requiredPosition).Select(s => s.FullName).ToArray();
        if (workers.Length == 0) { MessageBox.Show("В списке нет сотрудников нужной должности."); return; }
        using var dialog = new Form { Text = "Выбор исполнителя", Width = 380, Height = 150, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog };
        var combo = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList }; combo.Items.AddRange(workers); combo.SelectedIndex = 0;
        var ok = new Button { Text = "Подтвердить", Dock = DockStyle.Bottom, DialogResult = DialogResult.OK }; dialog.Controls.Add(combo); dialog.Controls.Add(ok); dialog.AcceptButton = ok;
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { _service.CompleteAppointment(SelectedPatient, appointment, combo.Text); RefreshPatientDetails(); _status.Text = "Назначение отмечено как выполненное."; }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void DischargePatient()
    {
        if (SelectedPatient == null) { MessageBox.Show("Выберите пациента."); return; }
        try
        {
            var epicrisis = _service.Discharge(SelectedPatient);
            using var dialog = new Form { Text = "Выписной эпикриз", Width = 650, Height = 550, StartPosition = FormStartPosition.CenterParent };
            var text = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Text = epicrisis };
            var save = new Button { Text = "Сохранить в TXT", Dock = DockStyle.Bottom, Height = 36 }; save.Click += (_, _) => { using var sfd = new SaveFileDialog { Filter = "Текстовый файл (*.txt)|*.txt", FileName = "Выписной_эпикриз.txt" }; if (sfd.ShowDialog() == DialogResult.OK) File.WriteAllText(sfd.FileName, epicrisis); };
            dialog.Controls.Add(text); dialog.Controls.Add(save); dialog.ShowDialog(this); RefreshAll();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Невозможно выписать", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }
    private void RefreshAll()
    {
        var selectedId = SelectedPatient?.Id;
        _patients.DataSource = null; _patients.DataSource = _service.Data.Patients.ToList();
        if (selectedId.HasValue) _patients.SelectedItem = _service.Data.Patients.FirstOrDefault(p => p.Id == selectedId.Value);
        if (_patients.SelectedIndex < 0 && _patients.Items.Count > 0) _patients.SelectedIndex = 0;
        RefreshPatientDetails();
    }

    private void RefreshPatientDetails()
    {
        var patient = SelectedPatient;
        if (patient == null)
        {
            _card.Text = "Выберите пациента.";
        }
        else
        {
            var status = patient.IsDischarged
                ? $"\r\n\r\nСТАТУС: ВЫПИСАН\r\nДата выписки: {patient.DischargeDate:dd.MM.yyyy}"
                : "\r\n\r\nСТАТУС: НАХОДИТСЯ НА ЛЕЧЕНИИ";

            _card.Text = patient.MedicalCard + status;
        }

        _appointments.DataSource = null;
        _appointments.DataSource = patient?.Appointments.ToList();
    }
}

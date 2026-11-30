namespace BusinessLayer;

public abstract class BusinessRule
{
    public string Error { get; }

    protected BusinessRule(string error)
    {
        Error = error;
    }

    public abstract void Validate(BusinessObject item);
}

public abstract class BusinessObject
{
    private readonly List<BusinessRule> _rules = new();

    protected void AddRule(BusinessRule rule)
    {
        _rules.Add(rule);
    }

    public void Validate()
    {
        foreach (var rule in _rules)
        {
            rule.Validate(this);
        }
    }
}

public class RequiredTextRule : BusinessRule
{
    private readonly Func<BusinessObject, string?> _getValue;

    public RequiredTextRule(string error, Func<BusinessObject, string?> getValue)
        : base(error)
    {
        _getValue = getValue;
    }

    public override void Validate(BusinessObject item)
    {
        if (string.IsNullOrWhiteSpace(_getValue(item)))
            throw new Exception(Error);
    }
}

public class RangeRule : BusinessRule
{
    private readonly Func<BusinessObject, int> _getValue;
    private readonly int _min;
    private readonly int _max;

    public RangeRule(string error, Func<BusinessObject, int> getValue, int min, int max)
        : base(error)
    {
        _getValue = getValue;
        _min = min;
        _max = max;
    }

    public override void Validate(BusinessObject item)
    {
        var value = _getValue(item);
        if (value < _min || value > _max)
            throw new Exception(Error);
    }
}

public class Patient : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = "";
    public int Age { get; set; }
    public string Phone { get; set; } = "";
    public string Diagnosis { get; set; } = "";
    public string Department { get; set; } = "";
    public string Doctor { get; set; } = "";
    public DateTime AdmissionDate { get; set; } = DateTime.Today;
    public DateTime? DischargeDate { get; set; }

    public bool IsDischarged => DischargeDate.HasValue;
    public List<Appointment> Appointments { get; set; } = new();

    public string MedicalCard =>
        $"Пациент: {FullName}\r\n" +
        $"Возраст: {Age}\r\n" +
        $"Телефон: {Phone}\r\n" +
        $"Диагноз при поступлении: {Diagnosis}\r\n" +
        $"Отделение: {Department}\r\n" +
        $"Лечащий врач: {Doctor}\r\n" +
        $"Поступление: {AdmissionDate:dd.MM.yyyy}\r\n\r\n" +
        $"Назначений: {Appointments.Count}\r\n" +
        $"Выполнено: {Appointments.Count(a => a.IsCompleted)}";

    public Patient()
    {
       
        AddRule(new RequiredTextRule("Заполните все обязательные поля (ФИО и Диагноз).", x => ((Patient)x).FullName));
        AddRule(new RequiredTextRule("Заполните все обязательные поля (ФИО и Диагноз).", x => ((Patient)x).Diagnosis));
        
        AddRule(new RangeRule("Возраст должен быть от 0 до 100 лет.", x => ((Patient)x).Age, 0, 100));
    }

    public override string ToString() => FullName;
}

public class Appointment : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Type { get; set; } = "Диагностическое";
    public string Name { get; set; } = "";
    public string Details { get; set; } = "";
    public string Executor { get; set; } = "";
    public DateTime? CompletedAt { get; set; }

    public bool IsCompleted => CompletedAt.HasValue;

    public Appointment()
    {
       
        AddRule(new RequiredTextRule("Заполните все обязательные поля (Название и Описание).", x => ((Appointment)x).Name));
        AddRule(new RequiredTextRule("Заполните все обязательные поля (Название и Описание).", x => ((Appointment)x).Details));
    }

    public override string ToString() => $"{Type}: {Name} — {(IsCompleted ? "выполнено" : "ожидает")}";
}

public class StaffMember
{
    public string FullName { get; set; } = "";
    public string Position { get; set; } = "";
    public string Department { get; set; } = "";

    public override string ToString() => FullName;
}

public class HospitalData
{
    public List<Patient> Patients { get; set; } = new();
    public List<StaffMember> Staff { get; set; } = new();

    public List<string> Departments { get; } = new()
    {
        "Кардиологическое",
        "Хирургическое",
        "Неврологическое",
        "Терапевтическое"
    };
}
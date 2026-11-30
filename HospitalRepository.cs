using System.Text.Json;
using BusinessLayer;

namespace DataAccessLayer;

public class HospitalRepository
{
    private readonly string _filePath;

    public HospitalRepository(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hospital-data.json");
    }

    public HospitalData Load()
    {
        if (!File.Exists(_filePath))
        {
            var initial = new HospitalData();
            initial.Staff.AddRange(new[]
            {
                new StaffMember { FullName = "Иванов Иван Иванович", Position = "Врач", Department = "Кардиологическое" },
                new StaffMember { FullName = "Петрова Анна Сергеевна", Position = "Врач", Department = "Хирургическое" },
                new StaffMember { FullName = "Сидорова Мария Олеговна", Position = "Медсестра", Department = "Кардиологическое" },
                new StaffMember { FullName = "Кузнецов Павел Андреевич", Position = "Медсестра", Department = "Хирургическое" }
            });
            Save(initial);
            return initial;
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<HospitalData>(json) ?? new HospitalData();
    }

    public void Save(HospitalData data) => File.WriteAllText(_filePath, JsonSerializer.Serialize(data));
}
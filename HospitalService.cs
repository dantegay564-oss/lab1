using BusinessLayer;
using DataAccessLayer;

namespace ServiceLayer;

public class HospitalService
{
    private readonly HospitalRepository _repository;

    public HospitalData Data { get; private set; }

    public HospitalService()
    {
        _repository = new HospitalRepository();
        Data = _repository.Load();
    }

    private void Save()
    {
        _repository.Save(Data);
    }

    public void AddPatient(Patient patient)
    {
        patient.Validate();

        patient.AdmissionDate = DateTime.Today;
        Data.Patients.Add(patient);
        Save();
    }

    public void AddAppointment(Patient patient, Appointment appointment)
    {
        if (patient.IsDischarged)
            throw new Exception("Нельзя добавлять назначения выписанному пациенту.");

        appointment.Validate();

        patient.Appointments.Add(appointment);
        Save();
    }

    public void CompleteAppointment(Patient patient, Appointment appointment, string executor)
    {
        if (patient.IsDischarged) throw new Exception("Пациент уже выписан.");
        if (appointment.IsCompleted) throw new Exception("Это назначение уже выполнено.");
        if (string.IsNullOrWhiteSpace(executor)) throw new Exception("Укажите исполнителя.");

        if (appointment.Type == "Медикаментозное" &&
            !Data.Staff.Any(s => s.FullName == executor && s.Position == "Медсестра"))
        {
            throw new Exception("Медикаментозные назначения должна выполнять медсестра.");
        }

        if (appointment.Type != "Медикаментозное" &&
            !Data.Staff.Any(s => s.FullName == executor && s.Position == "Врач"))
        {
            throw new Exception("Это назначение должен выполнять врач.");
        }

        appointment.Executor = executor;
        appointment.CompletedAt = DateTime.Now;
        Save();
    }

    public string Discharge(Patient patient)
    {
        if (patient.IsDischarged) throw new Exception("Пациент уже выписан.");

        if (patient.Appointments.Any(a => !a.IsCompleted))
            throw new Exception("Нельзя выписать пациента: есть невыполненные назначения.");

        patient.DischargeDate = DateTime.Today;
        Save();

        return BuildEpicrisis(patient);
    }

    public string BuildEpicrisis(Patient patient)
    {
        return
            $"ВЫПИСНОЙ ЭПИКРИЗ\n\n" +
            $"{patient.MedicalCard}\n" +
            $"Выписка: {patient.DischargeDate:dd.MM.yyyy}\n" +
            $"Период пребывания: {(patient.DischargeDate!.Value - patient.AdmissionDate).Days + 1} дн.\n\n" +
            $"ВЫПОЛНЕННЫЕ НАЗНАЧЕНИЯ\n" +
            string.Join("\n", patient.Appointments
                .Where(a => a.IsCompleted)
                .Select(a => $"• {a.Type}: {a.Name}. {a.Details}. Исполнитель: {a.Executor}. Дата: {a.CompletedAt:dd.MM.yyyy HH:mm}"));
    }
}
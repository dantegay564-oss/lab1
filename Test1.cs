using Microsoft.VisualStudio.TestTools.UnitTesting;
using BusinessLayer;
using System;

namespace HospitalApp.Tests
{
    [TestClass]
    public class HospitalTests
    {
        [TestMethod]
        public void Patient_EmptyName_ShouldThrow()
        {
            // 1. Создаем пациента без ФИО
            var patient = new Patient { FullName = "", Diagnosis = "Грипп", Age = 20 };

            // 2. Ожидаем, что метод Validate() выкинет ошибку
            Assert.ThrowsException<Exception>(() => patient.Validate());
        }

        [TestMethod]
        public void Patient_ValidData_ShouldNotThrow()
        {
            // 1. Создаем нормального пациента
            var patient = new Patient { FullName = "Иванов Иван", Diagnosis = "Грипп", Age = 20 };

            // 2. Ожидаем, что ошибки НЕ будет (если вылетит - тест упадет)
            patient.Validate();
        }

        [TestMethod]
        public void Patient_InvalidAge_ShouldThrow()
        {
            // 1. Возраст 150 (больше 100)
            var patient = new Patient { FullName = "Иванов Иван", Diagnosis = "Грипп", Age = 150 };

            // 2. Ожидаем ошибку
            Assert.ThrowsException<Exception>(() => patient.Validate());
        }

        [TestMethod]
        public void Appointment_EmptyName_ShouldThrow()
        {
            // 1. Назначение без названия
            var appointment = new Appointment { Name = "", Details = "2 таблетки" };

            // 2. Ожидаем ошибку
            Assert.ThrowsException<Exception>(() => appointment.Validate());
        }

        [TestMethod]
        public void Appointment_ValidData_ShouldNotThrow()
        {
            // 1. Нормальное назначение
            var appointment = new Appointment { Name = "Анальгин", Details = "2 таблетки" };

            // 2. Ожидаем, что ошибки нет
            appointment.Validate();
        }
    }
}
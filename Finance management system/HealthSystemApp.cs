using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Finance_management_system
{
    public class HealthSystemApp
    {
        private readonly Repository<Patient> _patientRepo = new();
        private readonly Repository<Prescription> _prescriptionRepo = new();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void SeedData()
        {
            Console.WriteLine("\n==== QUESTION 2: Seeding Patients & Prescriptions ====");
            _patientRepo.Add(new Patient(1, "Alice Mensah", 28, "F"));
            _patientRepo.Add(new Patient(2, "Kojo Owusu", 35, "M"));
            _patientRepo.Add(new Patient(3, "Ama Boateng", 42, "F"));

            _prescriptionRepo.Add(new Prescription(1, 1, "Amoxicillin", DateTime.Today.AddDays(-10)));
            _prescriptionRepo.Add(new Prescription(2, 1, "Paracetamol", DateTime.Today.AddDays(-5)));
            _prescriptionRepo.Add(new Prescription(3, 2, "Ibuprofen", DateTime.Today.AddDays(-3)));
            _prescriptionRepo.Add(new Prescription(4, 3, "Vitamin C", DateTime.Today));
            _prescriptionRepo.Add(new Prescription(5, 2, "Cough Syrup", DateTime.Today.AddDays(-1)));
        }

        public void BuildPrescriptionMap()
        {
            _prescriptionMap = _prescriptionRepo
                .GetAll()
                .GroupBy(p => p.PatientId)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        public void PrintAllPatients()
        {
            Console.WriteLine("All Patients:");
            foreach (var p in _patientRepo.GetAll())
                Console.WriteLine("  - " + p);
        }

        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            return _prescriptionMap.TryGetValue(patientId, out var list) ? list : new List<Prescription>();
        }

        public void PrintPrescriptionsForPatient(int id)
        {
            Console.WriteLine($"Prescriptions for PatientId={id}:");
            var list = GetPrescriptionsByPatientId(id);
            if (list.Count == 0) Console.WriteLine("  (none)");
            foreach (var pr in list)
                Console.WriteLine("  - " + pr);
        }

        public void Run()
        {
            SeedData();
            BuildPrescriptionMap();
            PrintAllPatients();
            PrintPrescriptionsForPatient(2); // example selection
        }
    }
}

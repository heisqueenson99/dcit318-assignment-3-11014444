class Program
{
    static void Main()
    {
        var app = new HealthSystemApp();

        app.SeedData();
        app.BuildPrescriptionMap();
        app.PrintAllPatients();

        // Example: Show prescriptions for patient with ID 1
        app.PrintPrescriptionsForPatient(1);
    }
}

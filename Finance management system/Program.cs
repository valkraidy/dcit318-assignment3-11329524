using Finance_management_system;

public static class Program
{
    public static void Main()
    {
        // Q1
        var finance = new FinanceApp();
        finance.Run();

        // Q2
        var health = new HealthSystemApp();
        health.Run();

        // Q3
        var warehouse = new WareHouseManager();
        warehouse.Run();

        // Q4
        var grading = new StudentGradingApp();
        grading.Run();

        // Q5
        var inventory = new InventoryApp();
        inventory.Run();

        Console.WriteLine("\nAll demos completed.");
    }
}
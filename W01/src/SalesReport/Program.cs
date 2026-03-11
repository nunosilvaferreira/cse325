using System.Globalization;
using System.Text;

string repoRoot = Directory.GetCurrentDirectory();
string salesDirectory = Path.Combine(repoRoot, "data", "sales");

if (!Directory.Exists(salesDirectory))
{
    string fallbackRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
    salesDirectory = Path.Combine(fallbackRoot, "data", "sales");
}

string reportPath = Path.Combine(salesDirectory, "sales-summary.txt");

WriteSalesSummaryReport(salesDirectory, reportPath);

Console.WriteLine($"Sales summary written to: {reportPath}");
Console.WriteLine();
Console.WriteLine(File.ReadAllText(reportPath));

static void WriteSalesSummaryReport(string salesDirectory, string reportPath)
{
    if (!Directory.Exists(salesDirectory))
    {
        throw new DirectoryNotFoundException($"Sales directory not found: {salesDirectory}");
    }

    string[] files = Directory.GetFiles(salesDirectory, "*.txt")
        .Where(file => !Path.GetFullPath(file).Equals(Path.GetFullPath(reportPath), StringComparison.OrdinalIgnoreCase))
        .ToArray();

    if (files.Length == 0)
    {
        throw new FileNotFoundException($"No sales files found in {salesDirectory}");
    }

    var totals = new List<(string FileName, decimal Total)>();
    decimal grandTotal = 0m;

    foreach (string file in files)
    {
        decimal fileTotal = 0m;
        foreach (string line in File.ReadLines(file))
        {
            if (decimal.TryParse(line.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
            {
                fileTotal += value;
            }
        }

        totals.Add((Path.GetFileName(file), fileTotal));
        grandTotal += fileTotal;
    }

    CultureInfo reportCulture = CultureInfo.GetCultureInfo("en-US");

    var report = new StringBuilder();
    report.AppendLine("Sales Summary");
    report.AppendLine(new string('-', 28));
    report.AppendLine($" Total Sales: {grandTotal.ToString("C", reportCulture)}");
    report.AppendLine(" Details:");

    foreach (var item in totals.OrderBy(t => t.FileName, StringComparer.OrdinalIgnoreCase))
    {
        report.AppendLine($"  {item.FileName}: {item.Total.ToString("C", reportCulture)}");
    }

    File.WriteAllText(reportPath, report.ToString());
}
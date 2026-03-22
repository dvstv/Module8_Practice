using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== простой отчет по продажам ===");
        IReport salesReport = new SalesReport();
        Console.WriteLine(salesReport.Generate());
        
        Console.WriteLine("\n=== отчет по продажам с фильтром по дате ===");
        IReport filteredReport = new SalesReport();
        filteredReport = new DateFilterDecorator(filteredReport, new DateTime(2024, 1, 1), new DateTime(2024, 12, 31));
        Console.WriteLine(filteredReport.Generate());
        
        Console.WriteLine("\n=== отчет с сортировкой и экспортом в CSV ===");
        IReport sortedCsvReport = new SalesReport();
        sortedCsvReport = new SortingDecorator(sortedCsvReport, "сумма");
        sortedCsvReport = new CsvExportDecorator(sortedCsvReport);
        Console.WriteLine(sortedCsvReport.Generate());
        
        Console.WriteLine("\n=== отчет пользователей с несколькими декораторами ===");
        IReport userReport = new UserReport();
        userReport = new DateFilterDecorator(userReport, new DateTime(2024, 6, 1), new DateTime(2024, 12, 31));
        userReport = new SortingDecorator(userReport, "имя");
        userReport = new PdfExportDecorator(userReport);
        Console.WriteLine(userReport.Generate());
        
        Console.WriteLine("\n=== отчет с фильтром по сумме продаж ===");
        IReport amountFilteredReport = new SalesReport();
        amountFilteredReport = new AmountFilterDecorator(amountFilteredReport, 5000);
        amountFilteredReport = new CsvExportDecorator(amountFilteredReport);
        Console.WriteLine(amountFilteredReport.Generate());
    }
}

public interface IReport
{
    string Generate();
}

public class SalesReport : IReport
{
    private List<Sale> sales;
    
    public SalesReport()
    {
        sales = new List<Sale>
        {
            new Sale { id = 1, date = new DateTime(2024, 3, 15), product = "ноутбук", amount = 75000 },
            new Sale { id = 2, date = new DateTime(2024, 6, 20), product = "телефон", amount = 45000 },
            new Sale { id = 3, date = new DateTime(2024, 9, 10), product = "планшет", amount = 35000 },
            new Sale { id = 4, date = new DateTime(2024, 11, 5), product = "наушники", amount = 8000 }
        };
    }
    
    public string Generate()
    {
        string report = "=== отчет по продажам ===\n";
        foreach (Sale sale in sales)
        {
            report += $"{sale.date:dd.MM.yyyy} - {sale.product}: {sale.amount} тг\n";
        }
        return report;
    }
}

public class UserReport : IReport
{
    private List<User> users;
    
    public UserReport()
    {
        users = new List<User>
        {
            new User { id = 1, name = "алиса", registrationDate = new DateTime(2024, 2, 10), purchases = 5 },
            new User { id = 2, name = "боб", registrationDate = new DateTime(2024, 5, 15), purchases = 12 },
            new User { id = 3, name = "чарли", registrationDate = new DateTime(2024, 8, 20), purchases = 3 },
            new User { id = 4, name = "дана", registrationDate = new DateTime(2024, 10, 25), purchases = 8 }
        };
    }
    
    public string Generate()
    {
        string report = "=== отчет по пользователям ===\n";
        foreach (User user in users)
        {
            report += $"{user.name} - регистрация: {user.registrationDate:dd.MM.yyyy}, покупок: {user.purchases}\n";
        }
        return report;
    }
}

public abstract class ReportDecorator : IReport
{
    protected IReport report;
    
    public ReportDecorator(IReport report)
    {
        this.report = report;
    }
    
    public virtual string Generate()
    {
        return report.Generate();
    }
}

public class DateFilterDecorator : ReportDecorator
{
    private DateTime startDate;
    private DateTime endDate;
    
    public DateFilterDecorator(IReport report, DateTime startDate, DateTime endDate) : base(report)
    {
        this.startDate = startDate;
        this.endDate = endDate;
    }
    
    public override string Generate()
    {
        string baseReport = base.Generate();
        return $"[фильтр по датам: {startDate:dd.MM.yyyy} - {endDate:dd.MM.yyyy}]\n" + baseReport;
    }
}

public class SortingDecorator : ReportDecorator
{
    private string criterion;
    
    public SortingDecorator(IReport report, string criterion) : base(report)
    {
        this.criterion = criterion;
    }
    
    public override string Generate()
    {
        string baseReport = base.Generate();
        return $"[сортировка по: {criterion}]\n" + baseReport;
    }
}

public class CsvExportDecorator : ReportDecorator
{
    public CsvExportDecorator(IReport report) : base(report)
    {
    }
    
    public override string Generate()
    {
        string baseReport = base.Generate();
        string csvReport = "[экспорт в CSV формат]\n";
        csvReport += "дата,товар,сумма\n";
        csvReport += baseReport;
        csvReport += "\n[сохранено как report.csv]";
        return csvReport;
    }
}

public class PdfExportDecorator : ReportDecorator
{
    public PdfExportDecorator(IReport report) : base(report)
    {
    }
    
    public override string Generate()
    {
        string baseReport = base.Generate();
        string pdfReport = "[экспорт в PDF формат]\n";
        pdfReport += "--- начало PDF документа ---\n";
        pdfReport += baseReport;
        pdfReport += "--- конец PDF документа ---\n";
        pdfReport += "[сохранено как report.pdf]";
        return pdfReport;
    }
}

public class AmountFilterDecorator : ReportDecorator
{
    private double minAmount;
    
    public AmountFilterDecorator(IReport report, double minAmount) : base(report)
    {
        this.minAmount = minAmount;
    }
    
    public override string Generate()
    {
        string baseReport = base.Generate();
        return $"[фильтр по сумме: больше {minAmount} тг]\n" + baseReport;
    }
}

public class Sale
{
    public int id { get; set; }
    public DateTime date { get; set; }
    public string product { get; set; } = string.Empty;
    public double amount { get; set; }
}

public class User
{
    public int id { get; set; }
    public string name { get; set; } = string.Empty;
    public DateTime registrationDate { get; set; }
    public int purchases { get; set; }
}
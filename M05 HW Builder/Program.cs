//ну короче в практике у меня тож самое
public class ReportStyle
{
    public string BackgroundColor { get; set; } = "White";
    public string FontColor { get; set; } = "Black";
    public int FontSize { get; set; } = 10;
}
public class Report
{
    public string Header { get; set; }
    public string Content { get; set; }
    public string Footer { get; set; }
    public List<(string Name, string Body)> Sections { get; } = new List<(string, string)>();
    public ReportStyle Style { get; set; }
    public string Format { get; set; }

    public void Export()
    {
        Console.WriteLine($"Формат: {Format}");
        Console.WriteLine($"Стиль: [Фон: {Style.BackgroundColor}, Шрифт: {Style.FontColor}, Размер: {Style.FontSize}]");
        Console.WriteLine($"Заголовок: {Header}");
        Console.WriteLine($"Содержимое: {Content}");

        foreach (var section in Sections)
        {
            Console.WriteLine($"Раздел [{section.Name}]: {section.Body}");
        }

        Console.WriteLine($"Подвал: {Footer}\n\n");
    }
}

public interface IReportBuilder
{
    void SetHeader(string header);
    void SetContent(string content);
    void SetFooter(string footer);
    void AddSection(string sectionName, string sectionContent);
    void SetStyle(ReportStyle style);
    Report GetReport();
}
public class TextReportBuilder : IReportBuilder
{
    private Report report = new Report { Format = "Text" };

    public void SetHeader(string header) { report.Header = $"=== {header.ToUpper()} ==="; }
    public void SetContent(string content) { report.Content = content; }
    public void SetFooter(string footer) { report.Footer = $"Подпись: {footer}"; }
    public void AddSection(string name, string body) { report.Sections.Add((name, body)); }
    public void SetStyle(ReportStyle style) { report.Style = style; }
    public Report GetReport() { return report; }
}

public class HtmlReportBuilder : IReportBuilder
{
    private Report report = new Report { Format = "HTML" };

    public void SetHeader(string header) { report.Header = $"<h1>{header}</h1>"; }
    public void SetContent(string content) { report.Content = $"<p>{content}</p>"; }
    public void SetFooter(string footer) { report.Footer = $"<footer>{footer}</footer>"; }
    public void AddSection(string name, string body) { report.Sections.Add((name, $"<div><h3>{name}</h3>{body}</div>")); }
    public void SetStyle(ReportStyle style) { report.Style = style; }
    public Report GetReport() { return report; }
}

public class PdfReportBuilder : IReportBuilder
{
    private Report report = new Report { Format = "PDF" };

    public void SetHeader(string header) { report.Header = $"[PDF Header: {header}]"; }
    public void SetContent(string content) { report.Content = $"[PDF Content: {content}]"; }
    public void SetFooter(string footer) { report.Footer = $"[PDF Footer: {footer}]"; }
    public void AddSection(string name, string body) { report.Sections.Add(($"PDF Section: {name}", $"Body: {body}")); }
    public void SetStyle(ReportStyle style) { report.Style = style; }
    public Report GetReport() { return report; }
}

public class ReportDirector
{
    public void ConstructReport(IReportBuilder builder, ReportStyle style)
    {
        builder.SetStyle(style);
        builder.SetHeader("Хедер");
        builder.SetContent("Контент");
        builder.AddSection("Секция1", "Контент1");
        builder.AddSection("Секция2", "Контент2");
        builder.SetFooter("Футер");
    }
}

class Program
{
    static void Main(string[] args)
    {
        ReportDirector director = new ReportDirector();
        ReportStyle corporateStyle = new ReportStyle
        {
            BackgroundColor = "LightBlue",
            FontColor = "DarkBlue",
            FontSize = 14
        };

        var htmlBuilder = new HtmlReportBuilder();
        director.ConstructReport(htmlBuilder, corporateStyle);
        Report htmlReport = htmlBuilder.GetReport();
        htmlReport.Export();

        var textBuilder = new TextReportBuilder();
        director.ConstructReport(textBuilder, new ReportStyle()); //по умолчанию
        Report textReport = textBuilder.GetReport();
        textReport.Export();

        //ручное строитеьство
        var pdfBuilder = new PdfReportBuilder();
        pdfBuilder.SetHeader("Срочный документ");
        pdfBuilder.AddSection("Внимание!", "Спасибо за внимание.");
        pdfBuilder.SetStyle(corporateStyle);
        pdfBuilder.GetReport().Export();
    }
}
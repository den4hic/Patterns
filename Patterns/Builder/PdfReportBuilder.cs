namespace Patterns.Builder;

public class PdfReportBuilder : ReportBuilder
{
    public override void BuildHeader() => _report.Header = "PDF Corporate Header v2.1";
    public override void BuildContent() => _report.Content = "Encrypted PDF Data Stream...";
    public override void BuildFooter() => _report.Footer = "Page 1 of 1. Digital Signature: 0x88AF";
    public override void AddGraphics() => _report.Attachments.Add("Vector Chart (PDF Format)");

    public PdfReportBuilder() { _report.Format = "PDF"; }
}

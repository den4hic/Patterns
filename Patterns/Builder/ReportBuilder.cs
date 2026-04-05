namespace Patterns.Builder;

public abstract class ReportBuilder
{
    protected Report _report = new Report();

    public abstract void BuildHeader();
    public abstract void BuildContent();
    public abstract void BuildFooter();
    public abstract void AddGraphics();

    public Report GetReport() => _report;
}

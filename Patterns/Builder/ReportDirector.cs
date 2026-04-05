namespace Patterns.Builder;

public class ReportDirector
{
    public void CreateFullReport(ReportBuilder builder)
    {
        builder.BuildHeader();
        builder.BuildContent();
        builder.AddGraphics();
        builder.BuildFooter();
    }

    public void CreateSimpleReport(ReportBuilder builder)
    {
        builder.BuildHeader();
        builder.BuildContent();
    }
}

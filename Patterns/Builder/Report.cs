namespace Patterns.Builder
{
    public class Report
    {
        public string Header { get; set; }
        public string Content { get; set; }
        public string Footer { get; set; }
        public List<string> Attachments { get; } = new List<string>();
        public string Format { get; set; }

        public void Print()
        {
            Console.WriteLine($"--- Report [{Format}] ---");
            Console.WriteLine($"Header: {Header}");
            Console.WriteLine($"Body: {Content}");
            Console.WriteLine($"Footer: {Footer}");
            Console.WriteLine($"Attachments: {string.Join(", ", Attachments)}");
            Console.WriteLine(new string('-', 20));
        }
    }
}

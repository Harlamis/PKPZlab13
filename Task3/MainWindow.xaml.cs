using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Recognizers.Text;
using Microsoft.Recognizers.Text.NumberWithUnit;
using Microsoft.Recognizers.Text.Sequence;
using Microsoft.Recognizers.Text.DateTime;

namespace Task3
{
    public partial class MainWindow : Window
    {
        private string inFile = "input_multi.txt";
        private string outFile = "output_multi.txt";

        public MainWindow()
        {
            InitializeComponent();
            if (!File.Exists(inFile))
                File.WriteAllText(inFile, "Price 10 dollars. Temp 30 degrees. IP 192.168.1.1. Email test@test.com.");
        }

        private void ProcessBtn_Click(object sender, RoutedEventArgs e)
        {
            string text = File.ReadAllText(inFile);
            InputTxt.Text = text;
            StringBuilder sb = new StringBuilder();

            RunModel(NumberWithUnitRecognizer.RecognizeCurrency(text, Culture.English), "Currency", sb);
            RunModel(NumberWithUnitRecognizer.RecognizeTemperature(text, Culture.English), "Temperature", sb);
            RunModel(NumberWithUnitRecognizer.RecognizeDimension(text, Culture.English), "Dimension", sb);
            RunModel(DateTimeRecognizer.RecognizeDateTime(text, Culture.English), "DateTime", sb);
            RunModel(SequenceRecognizer.RecognizePhoneNumber(text, Culture.English), "Phone", sb);
            RunModel(SequenceRecognizer.RecognizeIpAddress(text, Culture.English), "IP", sb);
            RunModel(SequenceRecognizer.RecognizeEmail(text, Culture.English), "Email", sb);
            RunModel(SequenceRecognizer.RecognizeURL(text, Culture.English), "URL", sb);

            LogTxt.Text = sb.ToString();
            File.WriteAllText(outFile, sb.ToString());
        }

        private void RunModel(List<ModelResult> results, string type, StringBuilder sb)
        {
            sb.AppendLine($"--- {type} --- Count: {results.Count}");
            foreach (var r in results)
            {
                sb.AppendLine($"Text: {r.Text}");
                if (r.Resolution != null)
                {
                    foreach (var kvp in r.Resolution)
                        sb.AppendLine($"{kvp.Key}: {kvp.Value}");
                }
            }
        }
    }
}
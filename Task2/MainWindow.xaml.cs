using Microsoft.Recognizers.Text;
using Microsoft.Recognizers.Text.Number;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace Task2
{
    public partial class MainWindow : Window
    {
        private string inFile = "input_ord.txt";
        private string outFile = "output_ord.txt";

        public MainWindow()
        {
            InitializeComponent();
            if (!File.Exists(inFile))
                File.WriteAllText(inFile, "The fourteenth book, the seventh ruler and the forty-second pencil.");
        }

        private void ProcessBtn_Click(object sender, RoutedEventArgs e)
        {
            string text = File.ReadAllText(inFile);
            InputTxt.Text = text;

            var results = NumberRecognizer.RecognizeOrdinal(text, Culture.English);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Count: {results.Count}");

            foreach (var r in results)
            {
                if (r.Resolution.TryGetValue("value", out object val))
                {
                    sb.AppendLine($"{r.Text} - {val}");
                }
            }

            LogTxt.Text = sb.ToString();
            File.WriteAllText(outFile, sb.ToString());
        }
    }
}
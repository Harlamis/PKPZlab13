using Microsoft.Recognizers.Text;
using Microsoft.Recognizers.Text.Number;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace Task1
{
    public partial class MainWindow : Window
    {
        private string inFile = "input.txt";
        private string outFile = "output.txt";

        public MainWindow()
        {
            InitializeComponent();
            if (!File.Exists(inFile))
                File.WriteAllText(inFile, "I have four oranges, seventeen pineapples and fifty-three coconuts.");
        }

        private void ProcessBtn_Click(object sender, RoutedEventArgs e)
        {
            string text = File.ReadAllText(inFile);
            InputTxt.Text = text;

            var results = NumberRecognizer.RecognizeNumber(text, Culture.English);

            StringBuilder log = new StringBuilder();
            StringBuilder newText = new StringBuilder(text);
            int offset = 0;

            foreach (var r in results)
            {
                log.AppendLine($"Text: {r.Text}");
                log.AppendLine($"Start: {r.Start}, End: {r.End}");

                if (r.Resolution.TryGetValue("value", out object val))
                {
                    log.AppendLine($"Value: {val}");

                    string vStr = val.ToString();
                    int s = r.Start + offset;
                    int l = r.End - r.Start + 1;

                    newText.Remove(s, l);
                    newText.Insert(s, vStr);

                    offset += vStr.Length - l;
                }
            }

            OutputTxt.Text = newText.ToString();
            LogTxt.Text = log.ToString();
            File.WriteAllText(outFile, newText.ToString());
        }
    }
}
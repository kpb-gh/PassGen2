using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace KPBi_PassGen2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<string> memorableDictionary = [];
        public MainWindow()
        {
            InitializeComponent();
        }

        private void buttonGenerate_Click(object sender, RoutedEventArgs e)
        {
            int len; int.TryParse(textBoxLength.Text, out len);
            if (len == 0) 
            {
                len = 8;
                textBoxLength.Text = "8";
            }
            string exclude = textBoxExclude.Text;
            string include = textBoxInclude.Text;
            if (checkMemorableMode.IsChecked == false)
            {
                string valid_characters = GetValidCharacters(include, exclude);
                textBoxOutput.Text = GeneratePass(len, valid_characters);
            }
            else
            {
                if (memorableDictionary.Count == 0)
                {
                    UpdateMemorableDictionary();
                }
                textBoxOutput.Text = GeneratePassMemorable(len);
            }
        }

        private void buttonCopy_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(textBoxOutput.Text);
            if (checkClearOnCopy.IsChecked == true)
            {
                textBoxOutput.Clear();
            }
        }

        private string GetValidCharacters(string include, string exclude)
        {
            string return_result = include;
            if (radioLoLetters.IsChecked == true)
            {
                return_result += "abcdefghijklmnopqrstuvwxyz";
            }
            if (radioUpLetters.IsChecked == true)
            {
                return_result += "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            }
            if (radioSpecial.IsChecked == true)
            {
                return_result += " !£$%^&*()<>,.[]{};'#:@~";
            }
            if (radioNumbers.IsChecked == true)
            {
                return_result += "1234567890";
            }
            foreach (char c in exclude) // exclude overrides include, at least for now
            {
                if (return_result.Contains(c))
                {
                    return_result = return_result.Replace(c.ToString(), "");
                }
            }
            return return_result;
        }

        private string GeneratePass(int len, string valid_chars)
        {
            string output = "";
            char[] whitelist = valid_chars.ToCharArray();
            Random r = new Random();
            for (int i = 0; i < len; i++)
            {
                output += whitelist[r.Next(whitelist.Length)];
            }
            return output;
        }

        private void buttonClear_Click(object sender, RoutedEventArgs e)
        {
            textBoxExclude.Clear();
            textBoxInclude.Clear();
            textBoxLength.Clear();
            textBoxOutput.Clear();
        }

        private void UpdateMemorableDictionary()
        {
            OpenFileDialog getFile = new()
            {
                Filter = "Text File (*.txt)|*.txt|All files (*.*)|*.*",
                CheckFileExists = true,
            };
            if (getFile.ShowDialog() != true)
            {
                MessageBox.Show("No dictionary selected. Aborting.");
            }
            else
            {
                try
                {
                    StreamReader sr = new(getFile.FileName);
                    while (!sr.EndOfStream)
                    {
                        var line = sr.ReadLine();
                        if (line != null && line != string.Empty)
                        {
                            memorableDictionary.Add(line);
                        }
                    }
                    sr.Close();
                }
                catch
                {
                    MessageBox.Show("Error.");
                }
            }
        }

        private string GeneratePassMemorable(int len)
        {
            string output = "";
            Random r = new Random();
            for (int i = 0; i < len; i++)
            {
                output += memorableDictionary[r.Next(0, memorableDictionary.Count)] + " ";
            }
            return output[..^1];
        }
    }
}
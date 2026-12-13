using Newtonsoft.Json;
using System.IO;
using System.Windows;

namespace FormatJson
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void formatButton_Click(object sender, RoutedEventArgs e)
        {
            using (var stringReader = new StringReader(textBox.Text))
            using (var stringWriter = new StringWriter())
            using (var jsonReader = new JsonTextReader(stringReader))
            using (var jsonWriter = new JsonTextWriter(stringWriter) { Formatting = Formatting.Indented })
            {
                jsonWriter.WriteToken(jsonReader);
                textBox.Text = stringWriter.ToString();
            }
        }
    }
}

using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HttpRequests
{
    public partial class HttpRequestsForm : Form
    {
        private static readonly HttpClient httpClient = new HttpClient();

        public HttpRequestsForm()
        {
            InitializeComponent();
        }

        private async void goButton_Click(object sender, EventArgs e)
        {
            var address = addressTextBox.Text;
            using (var response = await httpClient.GetAsync(address))
            {
                response.EnsureSuccessStatusCode(); // Retains old non-success behavior

                var bindingSource = new BindingSource();

                foreach (var header in response.Headers)
                {
                    bindingSource.Add(new HeaderValue(header.Key, string.Join(", ", header.Value)));
                }

                foreach (var header in response.Content.Headers)
                {
                    bindingSource.Add(new HeaderValue(header.Key, string.Join(", ", header.Value)));
                }

                headersDataGridView.DataSource = bindingSource;
                headersDataGridView.AutoSize = true;
            }
        }

        private void HttpRequestsForm_Shown(object sender, EventArgs e)
        {
            addressTextBox.Focus();
        }
    }

    internal class HeaderValue
    {
        public string Header { get; private set; }
        public string Value { get; private set; }

        public HeaderValue(string header, string value)
        {
            Header = header;
            Value = value;
        }
    }
}

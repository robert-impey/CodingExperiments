using System;
using System.Net.Http;
using System.Windows.Forms;

namespace AsyncForms
{
    public partial class UrlFetcher : Form
    {
        private bool _uiState = true;

        public UrlFetcher()
        {
            InitializeComponent();
        }

        private void FetchButton_Click(object sender, EventArgs e)
        {
            statusTextBox.Text = "Fetching...";
            UIState = false;

            try
            {
                using (var httpClient = new HttpClient())
                {
                    urlContentTextBox.Text = httpClient.GetStringAsync(urlTextBox.Text).GetAwaiter().GetResult();
                }

                statusTextBox.Text = string.Empty;
            }
            catch (Exception ex)
            {
                statusTextBox.Text = $"Error: {ex.Message}";
            }
            finally
            {
                UIState = true;
            }
        }

        private async void FetchAsyncButton_Click(object sender, EventArgs e)
        {
            UIState = false;
            statusTextBox.Text = "Fetching...";

            try
            {
                using (var httpClient = new HttpClient())
                {
                    urlContentTextBox.Text = await httpClient.GetStringAsync(urlTextBox.Text);
                }

                statusTextBox.Text = string.Empty;
            }
            catch (Exception ex)
            {
                statusTextBox.Text = $"Error: {ex.Message}";
            }
            finally
            {
                UIState = true;
            }
        }

        private bool UIState
        {
            get => _uiState;
            set
            {
                fetchButton.Enabled = value;
                fetchAsyncButton.Enabled = value;
                urlTextBox.ReadOnly = !value;
            }
        }
    }
}

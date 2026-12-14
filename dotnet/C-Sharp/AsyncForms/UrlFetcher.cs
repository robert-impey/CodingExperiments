using System;
using System.Net.Http;
using Gtk;

namespace AsyncForms
{
    public class UrlFetcher : Window
    {
        private readonly Button fetchButton;
        private readonly Button fetchAsyncButton;
        private readonly Entry urlTextBox;
        private readonly TextView urlContentTextView;
        private readonly Label statusLabel;
        private bool _uiState = true;

        public UrlFetcher() : base(WindowType.Toplevel)
        {
            Title = "Async Forms";
            SetDefaultSize(500, 400);

            var layout = new Box(Orientation.Vertical, 6)
            {
                Margin = 12
            };

            urlTextBox = new Entry
            {
                Text = "http://www.gutenberg.org/ebooks/10.txt.utf-8"
            };
            layout.PackStart(urlTextBox, false, false, 0);

            var buttons = new Box(Orientation.Horizontal, 6);
            fetchButton = new Button("Fetch");
            fetchButton.Clicked += FetchButton_Click;
            buttons.PackStart(fetchButton, false, false, 0);

            fetchAsyncButton = new Button("Fetch Async");
            fetchAsyncButton.Clicked += FetchAsyncButton_Click;
            buttons.PackStart(fetchAsyncButton, false, false, 0);
            layout.PackStart(buttons, false, false, 0);

            urlContentTextView = new TextView
            {
                Editable = false,
                WrapMode = WrapMode.WordChar
            };
            var contentScrollWindow = new ScrolledWindow();
            contentScrollWindow.Add(urlContentTextView);
            layout.PackStart(contentScrollWindow, true, true, 0);

            statusLabel = new Label(string.Empty);
            layout.PackStart(statusLabel, false, false, 0);

            Add(layout);
            DeleteEvent += OnDeleteEvent;
        }

        private void FetchButton_Click(object sender, EventArgs e)
        {
            statusLabel.Text = "Fetching...";
            UIState = false;

            try
            {
                using (var httpClient = new HttpClient())
                {
                    urlContentTextView.Buffer.Text = httpClient.GetStringAsync(urlTextBox.Text).GetAwaiter().GetResult();
                }

                statusLabel.Text = string.Empty;
            }
            catch (Exception ex)
            {
                statusLabel.Text = $"Error: {ex.Message}";
            }
            finally
            {
                UIState = true;
            }
        }

        private async void FetchAsyncButton_Click(object sender, EventArgs e)
        {
            UIState = false;
            statusLabel.Text = "Fetching...";

            string result = null;
            string errorMessage = null;
            try
            {
                using (var httpClient = new HttpClient())
                {
                    result = await httpClient.GetStringAsync(urlTextBox.Text).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            GLib.Idle.Add(() =>
            {
                if (errorMessage == null)
                {
                    urlContentTextView.Buffer.Text = result;
                    statusLabel.Text = string.Empty;
                }
                else
                {
                    statusLabel.Text = errorMessage;
                }

                UIState = true;
                return false;
            });
        }

        private bool UIState
        {
            get => _uiState;
            set
            {
                _uiState = value;
                fetchButton.Sensitive = value;
                fetchAsyncButton.Sensitive = value;
                urlTextBox.Sensitive = value;
            }
        }

        private void OnDeleteEvent(object sender, DeleteEventArgs args)
        {
            Application.Quit();
            args.RetVal = true;
        }
    }
}

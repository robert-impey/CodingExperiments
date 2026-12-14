using System;
using System.Net.Http;
using Gtk;

public class MainWindow : Window
{
    private readonly TextView outputTextView;
    private readonly Entry inputUrlEntry;
    private readonly Button goFetchButton;

    public MainWindow()
        : base(WindowType.Toplevel)
    {
        Title = "URL Fetcher";
        SetDefaultSize(600, 400);

        var layout = new Box(Orientation.Vertical, 6)
        {
            Margin = 20
        };
        layout.PackStart(new Label("Enter URL:"), false, false, 0);

        inputUrlEntry = new Entry
        {
            Text = "https://www.bing.com/"
        };
        layout.PackStart(inputUrlEntry, false, false, 0);

        goFetchButton = new Button("Go Fetch!");
        goFetchButton.Clicked += DisplayWebsiteLength;
        layout.PackStart(goFetchButton, false, false, 0);

        outputTextView = new TextView
        {
            WrapMode = WrapMode.WordChar,
            Editable = false
        };
        outputTextView.Buffer.Text = "Hello, GTK#!";

        var outputScrollWindow = new ScrolledWindow();
        outputScrollWindow.Add(outputTextView);
        layout.PackStart(outputScrollWindow, true, true, 0);

        Add(layout);
        DeleteEvent += OnDeleteEvent;
        ShowAll();
    }

    private async void DisplayWebsiteLength(object? sender, EventArgs e)
    {
        string url = inputUrlEntry.Text.Trim();

        if (string.IsNullOrWhiteSpace(url))
        {
            outputTextView.Buffer.Text = "Please enter a URL.";
            return;
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            outputTextView.Buffer.Text = "Invalid URL format. Please use http:// or https://";
            return;
        }

        goFetchButton.Sensitive = false;
        outputTextView.Buffer.Text = "Fetching...";

        string result;
        try
        {
            using var client = new HttpClient();
            result = await client.GetStringAsync(uri).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            result = $"Failed to fetch URL: {ex.Message}";
        }

        GLib.Idle.Add(() =>
        {
            outputTextView.Buffer.Text = result;
            goFetchButton.Sensitive = true;
            return false;
        });
    }

    protected void OnDeleteEvent(object? sender, DeleteEventArgs a)
    {
        Application.Quit();
        a.RetVal = true;
    }
}

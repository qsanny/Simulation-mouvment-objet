using Microsoft.Web.WebView2.Core;
using SimKinema2D.Models;
using System;
using System.Text.Json;

namespace SimKinema2D.Services;

public class WebViewInteropService : IWebViewInteropService
{
    private CoreWebView2? _coreWebView;

    public event EventHandler<string>? MessageReceived;

    public void Initialize(CoreWebView2 coreWebView)
    {
        _coreWebView = coreWebView;
        
        // Listen to JS -> C# messages
        _coreWebView.WebMessageReceived += CoreWebView_WebMessageReceived;
    }

    private void CoreWebView_WebMessageReceived(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            string message = e.TryGetWebMessageAsString();
            MessageReceived?.Invoke(this, message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WebViewInterop Error] Failed to read message: {ex.Message}");
        }
    }

    public void SendUpdateFunction(string objectId, string newFunction)
    {
        if (_coreWebView == null) return; // Silent skip if WebWindow isn't open yet

        var payload = new InteropMessage
        {
            Type = "UpdateFunction",
            Data = JsonSerializer.SerializeToElement(new UpdateFunctionData
            {
                ObjectId = objectId,
                NewFunction = newFunction
            })
        };

        var json = JsonSerializer.Serialize(payload);
        _coreWebView.PostWebMessageAsJson(json);
        Console.WriteLine($"[WebViewInterop Send] {json}");
    }
}

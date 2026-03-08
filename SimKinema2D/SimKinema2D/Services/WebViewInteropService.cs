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
            string message = e.WebMessageAsJson;
            
            // Try to parse the message
            var interopMsg = JsonSerializer.Deserialize<InteropMessage>(message);
            if (interopMsg != null)
            {
                // In a more complex app, we would use specialized EventArgs. 
                // Here we just pass the raw JSON to the ViewModel.
                MessageReceived?.Invoke(this, message);
            }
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

    public void SendInitializeScene(System.Collections.Generic.IEnumerable<SimObject> objects)
    {
        if (_coreWebView == null) return;

        var payload = new InteropMessage
        {
            Type = "InitializeScene",
            Data = JsonSerializer.SerializeToElement(new InitializeSceneData
            {
                Objects = objects
            })
        };

        var json = JsonSerializer.Serialize(payload);
        _coreWebView.PostWebMessageAsJson(json);
        // Console.WriteLine($"[WebViewInterop InitializeScene] Sent objects count: {System.Linq.Enumerable.Count(objects)}");
    }
}

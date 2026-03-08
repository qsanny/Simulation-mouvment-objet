using System;

namespace SimKinema2D.Services;

public interface IWebViewInteropService
{
    /// <summary>
    /// Attach the CoreWebView2 instance once it has been initialized by the UI window.
    /// </summary>
    void Initialize(Microsoft.Web.WebView2.Core.CoreWebView2 coreWebView);

    /// <summary>
    /// Sends an update function command to the Javascript simulation.
    /// </summary>
    void SendUpdateFunction(string objectId, string newFunction);

    /// <summary>
    /// Event fired when a message is received from WebView2 Javascript context.
    /// </summary>
    event EventHandler<string>? MessageReceived;
}

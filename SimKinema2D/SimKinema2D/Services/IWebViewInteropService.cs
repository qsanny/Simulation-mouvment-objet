using System;
using SimKinema2D.Models;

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

    /// <summary>
    /// Sends the full initial list of simulation objects to replace the JS canvas context.
    /// </summary>
    void SendInitializeScene(System.Collections.Generic.IEnumerable<SimObject> objects);
}

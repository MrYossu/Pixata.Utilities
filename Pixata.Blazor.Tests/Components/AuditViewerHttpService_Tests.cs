using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Pixata.Blazor.Auditing.Extensions;
using Pixata.Extensions.Auditing.Services;

namespace Pixata.Blazor.Tests.Components;

[TestClass]
public class AuditViewerHttpService_Tests {
  private class RecordingHandler : HttpMessageHandler {
    public List<Uri?> Requests { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) {
      Requests.Add(request.RequestUri);
      return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) {
        Content = new StringContent("[]", Encoding.UTF8, "application/json")
      });
    }
  }

  [TestMethod]
  public async Task AddAuditViewerHttpService_UsesTheBaseAddress() {
    RecordingHandler handler = new();
    ServiceCollection services = new();
    services.AddAuditViewerHttpService("https://example.com/api/audit/");
    services.ConfigureHttpClientDefaults(builder => builder.ConfigurePrimaryHttpMessageHandler(() => handler));
    // A WASM app registers a plain HttpClient with no base address, which the service mustn't be given
    services.AddScoped(_ => new HttpClient(handler));
    using ServiceProvider provider = services.BuildServiceProvider();
    using IServiceScope scope = provider.CreateScope();

    AuditViewerServiceInterface service = scope.ServiceProvider.GetRequiredService<AuditViewerServiceInterface>();
    await service.GetEntityTypes();
    await service.GetAllAuditEntries(["Sample.Customer", "Sample.Order"], null, null, null);

    CollectionAssert.AreEqual(new Uri?[] {
      new("https://example.com/api/audit/entity-types"),
      new("https://example.com/api/audit/all-entries?entityType=Sample.Customer&entityType=Sample.Order")
    }, handler.Requests);
  }
}

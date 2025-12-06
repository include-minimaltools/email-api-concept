using NUnit.Framework;
using RestSharp;
using Microsoft.Extensions.DependencyInjection;
using Application.Common.Interfaces;

namespace EmailApiConcept.IntegrationTests.Mails;

[TestFixture]
public class EndToEndEmailTests
{
    private CustomWebApplicationFactory _factory = null!;
    private RestClient _client = null!;
    private FakeEmailSender _fakeSender = null!;

    [SetUp]
    public void Setup()
    {
        _factory = new CustomWebApplicationFactory();

        var httpClient = _factory.CreateClient(); // <-- conectado al TestServer
        _client = new RestClient(httpClient);


        _fakeSender = (FakeEmailSender)_factory.Services.GetRequiredService<IEmailSender>();
    }

    [TearDown]
    public void TearDown()
    {
        _factory.Dispose();
        _client.Dispose();
    }

    [Test]
    public async Task Post_WelcomeEmail_Should_Generate_Correct_Email_Content()
    {
        // Arrange
        var request = new RestRequest("api/email/welcome", Method.Post);
        request.AddJsonBody(new
        {
            name = "Gabriel",
            registeredAt = "2025-01-01",
            loginUrl = "https://prueba.com/login",
            to = "test@domain.com",
            subject = "Bienvenido a Prueba"
        });

        var response = await _client.ExecuteAsync(request);

        Assert.Multiple(() =>
        {
            Assert.That(response.IsSuccessful, Is.True);

            Assert.That(_fakeSender.LastTo, Is.EqualTo("test@domain.com").IgnoreCase);
            Assert.That(_fakeSender.LastSubject, Does.Contain("Bienvenido").IgnoreCase);
        });

        // Validar el BODY del correo generado por Razor
        var body = _fakeSender.LastBody!;

        Assert.Multiple(() =>
        {
            Assert.That(body, Does.Contain("Gabriel"));          // variable del template
            Assert.That(body, Does.Contain("1/1/2025 12:00:00"));            // fecha
            Assert.That(body, Does.Contain("https://facebook.com/yourcompany"));              // layout/footer
        });
    }
}

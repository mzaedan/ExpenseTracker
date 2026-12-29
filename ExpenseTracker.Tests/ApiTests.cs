using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;


namespace coding1.learnExpenseTracker.Tests;

public class ApiTest(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Kategori_TanpaToken_Dibalas401()
    {
        //Arrange: Siapkan
        var client = factory.CreateClient();

        //Act: lakukan
        var response = await client.GetAsync("/api/categories");

        //assert: periksa
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_TanpaData_Dibalas400()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login" ,new {});

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    } 
}

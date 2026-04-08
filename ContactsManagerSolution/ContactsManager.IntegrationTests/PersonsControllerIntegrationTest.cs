using Azure;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Fizzler;
using Fizzler.Systems.HtmlAgilityPack;
using HtmlAgilityPack;

namespace CRUDTest
{
    #region Index
    public class PersonsControllerIntegrationTest : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;


        public PersonsControllerIntegrationTest(CustomWebApplicationFactory factory)
        {
            _client =factory.CreateClient();
        }

        [Fact]
        public async Task Index_ShouldReturnView()
        {
            //Arrange

            //Act
          HttpResponseMessage response = await _client.GetAsync("Persons/Index");
            response.IsSuccessStatusCode.Should().BeTrue();
            string responseBody = await response.Content.ReadAsStringAsync();

            HtmlDocument html = new HtmlDocument();
            html.LoadHtml(responseBody);

            var document = html.DocumentNode;
            document.QuerySelectorAll("table.persons").Should().NotBeNull();
        }
    }

    #endregion
}

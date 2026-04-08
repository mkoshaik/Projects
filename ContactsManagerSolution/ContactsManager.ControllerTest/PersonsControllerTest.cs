using AutoFixture;
using CRUDExample.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CRUDTest
{
    public class PersonsControllerTest
    {
        private readonly IPersonsAdderService _personsAdderService;
        private readonly IPersonsGetterService _personsGetterService;
        private readonly IPersonsSorterService _personsSorterService;
        private readonly IPersonsUpdaterService _personsUpdaterService;
        private readonly IPersonsDeleterService _personsDeleterService;
        private readonly ICountriesService _countriesService;
        private readonly ILogger<PersonsController> _logger;

        private readonly Mock<IPersonsAdderService> _personsAdderServiceMock;
        private readonly Mock<IPersonsGetterService> _personsGetterServiceMock;
        private readonly Mock<IPersonsSorterService> _personsSorterServiceMock;
        private readonly Mock<IPersonsUpdaterService> _personsUpdaterServiceMock;
        private readonly Mock<IPersonsDeleterService> _personsDeleterServiceMock;
        private readonly Mock<ICountriesService> _countriesServiceMock;
        private readonly Mock<ILogger<PersonsController>> _loggerMock;
        private readonly Fixture _fixture;

        public PersonsControllerTest()
        {
            _fixture = new Fixture();
            _personsAdderServiceMock = new Mock<IPersonsAdderService>();
            _personsGetterServiceMock = new Mock<IPersonsGetterService>();
            _personsUpdaterServiceMock = new Mock<IPersonsUpdaterService>();
            _personsSorterServiceMock = new Mock<IPersonsSorterService>();
            _personsDeleterServiceMock = new Mock<IPersonsDeleterService>();
            _countriesServiceMock = new Mock<ICountriesService>();
            _loggerMock = new Mock<ILogger<PersonsController>>();

            _personsAdderService = _personsAdderServiceMock.Object;
            _personsGetterService = _personsGetterServiceMock.Object;
            _personsSorterService = _personsSorterServiceMock.Object;
            _personsUpdaterService = _personsUpdaterServiceMock.Object;
            _personsDeleterService = _personsDeleterServiceMock.Object;
            _countriesService = _countriesServiceMock.Object;
            _logger = _loggerMock.Object;
        }


        #region Index

        [Fact]
        public async Task Index_ReturnViewWithListOfPersons()
        {
            //Arrange
            List<PersonResponse> persons_list = _fixture.Create<List<PersonResponse>>();
            ILogger<PersonsController> logger = Mock.Of<ILogger<PersonsController>>();
            PersonsController personsController = new PersonsController(_personsAdderService ,_personsDeleterService, _personsGetterService, _personsSorterService, _personsUpdaterService, _countriesService, logger);
            _personsGetterServiceMock.Setup(temp => temp.GetFilteredPerson(It.IsAny<string>(),
                It.IsAny<string>()))
                .ReturnsAsync(persons_list);
            _personsSorterServiceMock.Setup(temp => temp.GetSortedPersons(It.IsAny<List<PersonResponse>>(),  It.IsAny<string>(),
                It.IsAny<SortOrderOptions>()))
                .ReturnsAsync(persons_list);

            //Act
            IActionResult result = await personsController.Index(_fixture.Create<string>(), _fixture.Create<string>(),
                _fixture.Create<string>(), _fixture.Create<SortOrderOptions>());
         
            //Assert
          ViewResult viewResult = Assert.IsType<ViewResult>(result);
            viewResult.ViewData.Model.Should().BeAssignableTo<IEnumerable<PersonResponse>>();
            viewResult.ViewData.Model.Should().Be(persons_list);
        }

        #endregion

        #region Create

        [Fact]

        public async Task Create_IfModelErrors_ToReturnToCreateView()
        {
            //Arrange
            PersonAddRequest person_request = _fixture.Create<PersonAddRequest>();
            
            
            PersonResponse person_response = _fixture.Create<PersonResponse>();

            List<CountryResponse> countries_list = _fixture.Create<List<CountryResponse>>();


            List<PersonResponse> persons_list = _fixture.Create<List<PersonResponse>>();
            _countriesServiceMock.Setup(temp => temp.GetAllCountries())
                .ReturnsAsync(countries_list);

            _personsAdderServiceMock.Setup(temp => temp.AddPerson(It.IsAny<PersonAddRequest>()))
                .ReturnsAsync(person_response);


            PersonsController personsController = new PersonsController(_personsAdderService, _personsDeleterService, _personsGetterService, _personsSorterService, _personsUpdaterService, _countriesService, _logger);



            //Act

            personsController.ModelState.AddModelError("Person Name", "Person name is invalid");

            IActionResult result = await personsController.Create(person_request);

            //Assert
            ViewResult viewResult = Assert.IsType<ViewResult>(result);
            viewResult.ViewData.Model.Should().BeAssignableTo<PersonAddRequest>();
            viewResult.ViewData.Model.Should().Be(person_request);
        }

        public async Task Create_IfNoModelErrors_ToReturnRedirectToIndex()
        {
            //Arrange
            PersonAddRequest person_request = _fixture.Create<PersonAddRequest>();


            PersonResponse person_response = _fixture.Create<PersonResponse>();

            List<CountryResponse> countries_list = _fixture.Create<List<CountryResponse>>();


            List<PersonResponse> persons_list = _fixture.Create<List<PersonResponse>>();
            _countriesServiceMock.Setup(temp => temp.GetAllCountries())
                .ReturnsAsync(countries_list);

            _personsAdderServiceMock.Setup(temp => temp.AddPerson(It.IsAny<PersonAddRequest>()))
                .ReturnsAsync(person_response);


            PersonsController personsController = new PersonsController(_personsAdderService,_personsDeleterService, _personsGetterService, _personsSorterService, _personsUpdaterService, _countriesService, _logger);



            //Act


            IActionResult result = await personsController.Create(person_request);

            //Assert
            RedirectToActionResult redirect_result = Assert.IsType<RedirectToActionResult>(result);
            redirect_result.ActionName.Should().Be("Index");
        }

        #endregion


    }
}

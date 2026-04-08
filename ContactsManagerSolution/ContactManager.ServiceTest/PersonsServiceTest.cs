using AutoFixture;
using Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using RespositoryContracts;
using Serilog;
using ServiceContracts;
using ServiceContracts.DTO;
using ServiceContracts.Enums;
using Services;
using System.Linq.Expressions;
using Xunit.Abstractions;
namespace CRUDTest
{
    public class PersonsServiceTest
    {
        //private fields
        private readonly IPersonsGetterService _personsGetterService;
        private readonly IPersonsSorterService _personsSorterService;
        private readonly IPersonsUpdaterService _personsUpdaterService;
        private readonly IPersonsAdderService _personsAdderService;
        private readonly IPersonsDeleterService _personsDeleterService;
        private readonly IPersonsRepository _personsRepository;
        private readonly Mock<IPersonsRepository> _personsRepositoryMock;
        private readonly ITestOutputHelper _testOutputHelper;
        private readonly IFixture _fixture;

        //constructor
        public PersonsServiceTest(ITestOutputHelper testOutputHelper)
        {
            _fixture = new Fixture();
            _personsRepositoryMock= new Mock<IPersonsRepository>();
            _personsRepository = _personsRepositoryMock.Object;
            var countriesInitialData = new List<Country>() { };
            var personsInitialData = new List<Person>() { };
            var loggerMock = new Mock<ILogger<PersonsDeleterService>>();
            var diagnosticContext = new Mock<IDiagnosticContext>();
            _personsGetterService = new PersonsGetterService(_personsRepository, loggerMock.Object, diagnosticContext.Object);
            _personsUpdaterService = new PersonsUpdaterService(_personsRepository, loggerMock.Object, diagnosticContext.Object);
            _personsAdderService = new PersonsAdderService(_personsRepository, loggerMock.Object, diagnosticContext.Object);
            _personsSorterService = new PersonsSorterService(_personsRepository, loggerMock.Object, diagnosticContext.Object);
            _personsDeleterService = new PersonsDeleterService(_personsRepository, loggerMock.Object, diagnosticContext.Object);
            _testOutputHelper = testOutputHelper;
        }

        #region AddPerson 

        //when we supply a null value as add person request
        //it should throw ArgumentNullException

        [Fact]

        public async Task AddPerson_NullPerson_ToBeArgumentNullException()
        {
            //Arrange
            PersonAddRequest? personAddRequest = null;

            //Assert
            Func<Task> action = (async() =>
            await _personsAdderService.AddPerson(personAddRequest)
            );

            await action.Should().ThrowAsync<ArgumentNullException>();

            //await Assert.ThrowsAsync<ArgumentNullException>
        }


        //when we supply a person name as null value
        //it should throw ArgumentException

        [Fact]

        public async Task AddPerson_PersonNameNull_ToBeArgumentException()
        {
            //Arrange
            PersonAddRequest? personAddRequest =_fixture.Build<PersonAddRequest>()
                .With(temp=>temp.PersonName, null as string)
                .Create();

            Person person = personAddRequest.ToPerson();

            //when personAddRequest.AddPerson() is called it has to return 
            //the same person "object"
            _personsRepositoryMock.Setup(temp =>temp.AddPerson(It.IsAny<Person>()))
            .ReturnsAsync(person);

            //Assert
            Func<Task> action =(async() => {
                //act
                await _personsAdderService.AddPerson(personAddRequest);
                });

           await action.Should().ThrowAsync<ArgumentException>();
        }

        //when we supply proper person details it should add the person
        //to the persons list and return the person details with personID
        [Fact]
        public async Task AddPerson_FullPersonDetails_ToBeSuccessful()
        {
            //Arrange
            PersonAddRequest? personAddRequest = _fixture.Build<PersonAddRequest>()
                .With(temp=>temp.Email, "sample@example.com")
                .Create();

            Person person = personAddRequest.ToPerson();
            PersonResponse person_response_expected = person.ToPersonResponse();

            //if you supply any argument value it should return
            //the same value in person response object

            _personsRepositoryMock.Setup(temp => temp.AddPerson(It.IsAny<Person>()))
            .ReturnsAsync(person);

            //Act
            PersonResponse? person_from_add_request =
              await  _personsAdderService.AddPerson(personAddRequest);
            
            person_response_expected.PersonID = person_from_add_request.PersonID;

            //Assert
            //Assert.True(person_from_add_request.PersonID != Guid.Empty);

            person_from_add_request.Should().NotBe(Guid.Empty);
            person_from_add_request.Should().Be(person_response_expected);




        }
        #endregion

        #region GetPeronByID

        //when person ID is not we should return null object

        [Fact]

        public async Task GetPeronByID_NullPersonID_ToBeNull()
        {
            //Arrange
            Guid? personID = null;

            //Act
            PersonResponse? person_response_from_get =
                await _personsGetterService.GetPersonByID(personID);

            //Assert
            //Assert.Null(person_response_from_get);

            //fluent assertion
            person_response_from_get.Should().BeNull();


        }

        //if we supplied valid person id it should return person details
        //in person response object type

        [Fact]

        public async Task GetPersonByID_ValidPersonID_ToBeSucceful()
        {


            //Act
            Person person = _fixture.Build<Person>()
                .With(temp=>temp.Email, "sample@exampl.com")
                .With(temp => temp.Country, null as Country)
                .Create();

            PersonResponse person_response_expected = person.ToPersonResponse();

            _personsRepositoryMock.Setup(temp => temp.GetPersonById(It.IsAny<Guid>()))
           .ReturnsAsync(person);

            PersonResponse? person_response_from_get =
            await _personsGetterService.GetPersonByID(person.PersonID);


            //Assert

            //Assert.Equal(person_respose_from_add, person_response_from_get);

            //fluent assertion
            person_response_from_get.Should().Be(person_response_expected);



        }
        #endregion

        #region GetAllPersons
        //get all persons should return empty list by default
        [Fact]
        public async Task GetAllPersons_ToBeEmptyList()
        {
            _personsRepositoryMock.Setup(temp => temp.GetAllPersons())
            .ReturnsAsync(new List<Person>());
            //Act
            List<PersonResponse> list_from_get =
                await _personsGetterService.GetAllPersons();
            //Assert 
            //Assert.Empty(list_from_get);
            list_from_get.Should().BeEmpty();
        }

        //First we will add few persons then we will 
        //call get all persons method it should return all added persons
        [Fact]
        public async Task GetAllPersons_WithFewPersons_ToBeSuccessful()
        {

            List<Person> persons = new List<Person>() {
            _fixture.Build<Person>()
                .With(temp=>temp.Email, "sample1@example.com")
                .With(temp =>temp.Country, null as Country)
                .Create(),

             _fixture.Build<Person>()
                .With(temp => temp.Email, "sample2@example.com")
                   .With(temp =>temp.Country, null as Country)

                .Create(),
           _fixture.Build<Person>()
                .With(temp => temp.Email, "sample3@example.com")
                  .With(temp =>temp.Country, null as Country)

                .Create(),
                };
     

            List<PersonResponse> person_response_list_expected = persons.Select(temp => 
            temp.ToPersonResponse()).ToList();

            _personsRepositoryMock.Setup(temp => temp.GetAllPersons())
                .ReturnsAsync(persons);

            //print person_response_list_from_add for debugging
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response in person_response_list_expected)
            {
                _testOutputHelper.WriteLine(person_response.ToString());
            }


            //Act
            List<PersonResponse> person_list_from_get =
               await _personsGetterService.GetAllPersons();

            //print person_list_from_get for debugging
            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response in person_list_from_get)
            {
                _testOutputHelper.WriteLine(person_response.ToString());
            }

            //Assert
            //foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            //{
            //    Assert.Contains(person_response_from_add, person_list_from_get);
            //}

            person_list_from_get.Should().BeEquivalentTo(person_response_list_expected);




        }


        #endregion

        #region GetFilteredPersons
        //if you supply empty string as argument and search by is person name
        //it should return all persons
        [Fact]
        public async Task GetFilteredPersons_EmptyString()
        {

            List<Person> persons = new List<Person>() {
            _fixture.Build<Person>()
                .With(temp=>temp.Email, "sample1@example.com")
                .With(temp =>temp.Country, null as Country)
                .Create(),

             _fixture.Build<Person>()
                .With(temp => temp.Email, "sample2@example.com")
                   .With(temp =>temp.Country, null as Country)

                .Create(),
           _fixture.Build<Person>()
                .With(temp => temp.Email, "sample3@example.com")
                  .With(temp =>temp.Country, null as Country)

                .Create(),
                };


            List<PersonResponse> person_response_list_expected = persons.Select(temp =>
            temp.ToPersonResponse()).ToList();



            //print person_response_list_from_add for debugging
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response in person_response_list_expected)
            {
                _testOutputHelper.WriteLine(person_response.ToString());
            }


            _personsRepositoryMock.Setup(temp=> temp.GetFilteredPersons(It
                .IsAny<Expression<Func<Person, bool>>>()))
                .ReturnsAsync(persons);

            //Act
            List<PersonResponse> person_list_from_search =
                await _personsGetterService.GetFilteredPerson(nameof(Person.PersonName), "");

            //print person_list_from_get for debugging
            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response in person_list_from_search)
            {
                _testOutputHelper.WriteLine(person_response.ToString());
            }

            //Assert
            //foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            //{
            //    Assert.Contains(person_response_from_add, person_list_from_search);
            //}

            person_list_from_search.Should().BeEquivalentTo(person_response_list_expected);


        }
        //First we will add few persons then we will search
        //based on person name with some search string. it should return
        //the matching persons
        [Fact]
        public async Task GetFilteredPersons_PersonNameSearch_To_Be_Successful()
        {
            List<Person> persons = new List<Person>() {
            _fixture.Build<Person>()
                .With(temp=>temp.Email, "sample1@example.com")
                .With(temp =>temp.Country, null as Country)
                .Create(),

             _fixture.Build<Person>()
                .With(temp => temp.Email, "sample2@example.com")
                   .With(temp =>temp.Country, null as Country)

                .Create(),
           _fixture.Build<Person>()
                .With(temp => temp.Email, "sample3@example.com")
                  .With(temp =>temp.Country, null as Country)

                .Create(),
                };


            List<PersonResponse> person_response_list_expected = persons.Select(temp =>
            temp.ToPersonResponse()).ToList();



            //print person_response_list_from_add for debugging
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response in person_response_list_expected)
            {
                _testOutputHelper.WriteLine(person_response.ToString());
            }


            _personsRepositoryMock.Setup(temp => temp.GetFilteredPersons(It
                .IsAny<Expression<Func<Person, bool>>>()))
                .ReturnsAsync(persons);

            //Act
            List<PersonResponse> person_list_from_search =
                await _personsGetterService.GetFilteredPerson(nameof(Person.PersonName), "sa");

            //print person_list_from_get for debugging
            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response in person_list_from_search)
            {
                _testOutputHelper.WriteLine(person_response.ToString());
            }

            //Assert
            //foreach (PersonResponse person_response_from_add in person_response_list_from_add)
            //{
            //    Assert.Contains(person_response_from_add, person_list_from_search);
            //}

            person_list_from_search.Should().BeEquivalentTo(person_response_list_expected);



        }


        #endregion

        #region GetSortedPersons
        [Fact]

        //when we sort based on person name in DESC order 
        //it should return persons list in descending order of person name
        public async Task GetSortedPersons_ToBeSuccessful()
        {




            List<Person> persons = new List<Person>() {
            _fixture.Build<Person>()
                .With(temp=>temp.Email, "sample1@example.com")
                .With(temp =>temp.Country, null as Country)
                .Create(),

             _fixture.Build<Person>()
                .With(temp => temp.Email, "sample2@example.com")
                   .With(temp =>temp.Country, null as Country)

                .Create(),
           _fixture.Build<Person>()
                .With(temp => temp.Email, "sample3@example.com")
                  .With(temp =>temp.Country, null as Country)

                .Create(),
                };


            List<PersonResponse> person_response_list_expected = persons.Select(temp =>
            temp.ToPersonResponse()).ToList();

            _personsRepositoryMock.Setup(temp => temp.GetAllPersons())
                .ReturnsAsync(persons);


            //print person_response_list_from_add for debugging
            _testOutputHelper.WriteLine("Expected:");
            foreach (PersonResponse person_response_from_add in person_response_list_expected)
            {
                _testOutputHelper.WriteLine(person_response_from_add.ToString());
            }

            List<PersonResponse> allPersons =
             await _personsGetterService.GetAllPersons();

            //Act
            List<PersonResponse> person_list_from_sort =
                await _personsSorterService.GetSortedPersons(allPersons, nameof(Person.PersonName), SortOrderOptions.DESC);

            //print person_list_from_get for debugging
            _testOutputHelper.WriteLine("Actual:");
            foreach (PersonResponse person_response_from_add in person_list_from_sort)
            {
                _testOutputHelper.WriteLine(person_response_from_add.ToString());
            }

           
            ////Assert
           

            person_list_from_sort.Should().BeInDescendingOrder(temp => temp.PersonName);



        }
        #endregion

        #region UpdatePerson
        //when you supply null value as argument it should return
        //argument null exception   
        [Fact]
        public async Task UpdatePerson_NullPerson_ToBeArgumentNullException()
        {
            //Arrange
            PersonUpdateRequest? person_update_request = null;
            //Assert
            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
            //Act
            await _personsUpdaterService.UpdatePerson(person_update_request));
        }

        //if person id is null it should throw argument exception
        [Fact]
        public async Task UpdatePerson_InvalidPersonId_ToBeArgumentException()
        {
            //Arrange 
            PersonUpdateRequest? person_update_request = _fixture.Build<PersonUpdateRequest>()
                .Create();

            //Assert
            Func<Task> action = (async() =>
            {
                await _personsUpdaterService.UpdatePerson(person_update_request);

            });

            await action.Should().ThrowAsync<ArgumentException>();

        }

        //when person name is null it should throws argument exception
        [Fact]
        public async Task UpdatePerson_PersonNameIsNull_ToBeArgumentException()
        {
            
           

            Person person = _fixture.Build<Person>()
                .With(temp => temp.PersonName, null as string)
                 .With(temp => temp.Country, null as Country)
                 .With(temp =>temp.Gender, "Male")
                .With(temp => temp.Email, "sample1@example.com")
                .Create();

           

            PersonResponse person_response_from_add =
               person.ToPersonResponse();   
            PersonUpdateRequest? person_update_request =
                person_response_from_add.ToPersonUpdateRequest();

            Func<Task> action = (async() =>
            {
                await _personsUpdaterService.UpdatePerson(person_update_request);
            });

            await action.Should().ThrowAsync<ArgumentException>();
        }
        //first add a new person and try to update the person name and email
        [Fact]
        public async Task UpdatePerson_PersonFullDetailsUpdation_ToBeSuccessful()
        {
            


            Person person = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "mohamed")
                 .With(temp => temp.Country, null as Country)
                .With(temp => temp.Gender, "Male")
                .With(temp => temp.Email, "sample1@example.com")
                .Create();

            PersonResponse person_response_expected =
               person.ToPersonResponse();
            PersonUpdateRequest? person_update_request =
                person_response_expected.ToPersonUpdateRequest();
            person_update_request.PersonName = "Ahmed";
            person_update_request.Email = "kosha450@gmail.com";

            _personsRepositoryMock.Setup(temp => temp.UpdatePerson(It.IsAny<Person>()))
                .ReturnsAsync(person);
            _personsRepositoryMock.Setup(temp => temp.GetPersonById(It.IsAny<Guid>()))
                .ReturnsAsync(person);

            PersonResponse? person_response_from_update =
             await _personsUpdaterService.UpdatePerson(person_update_request);


            //Assert.Equal(person_response_from_update, person_response_from_get);

            person_response_from_update.Should().BeEquivalentTo(person_update_request, options => options
                   .Including(p => p.PersonName)
                   .Including(p => p.Email));
        }
        #endregion

        #region DeletePerson
        //if user submitted a valid person id it should delete the person
        [Fact]
        public async Task DeletPerson_ValidPersonID()
        {
            


            Person person = _fixture.Build<Person>()
                .With(temp => temp.PersonName, "mohamed")
                 .With(temp => temp.Country, null as Country)
                                  .With(temp => temp.Gender, "Female")

                .With(temp => temp.Email, "sample1@example.com")
                .Create();
          

            _personsRepositoryMock.Setup(temp => temp.DeletePersonById(It.IsAny<Guid>()))
                .ReturnsAsync(true);
            _personsRepositoryMock.Setup(temp => temp.GetPersonById(It.IsAny<Guid>()))
                .ReturnsAsync(person);


            bool isDeleted = 
                await _personsDeleterService.DeletePerson(person.PersonID);

            //Assert.True(isDeleted);
            isDeleted.Should().BeTrue();

        }
        //if user submitted an Invalid person id it return false
        [Fact]
        public async Task DeletPerson_InvalidPersonID()
        {
           //Act
           bool isDeleted =
           await _personsDeleterService.DeletePerson(Guid.NewGuid());

            //Assert
            //Assert.False(isDeleted);
            isDeleted.Should().BeFalse();

        }
        #endregion
    }
}

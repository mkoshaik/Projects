using Entities;
using RespositoryContracts;
using ServiceContracts;
using ServiceContracts.DTO;
using Repositories;
using Services;
using EntityFrameworkCoreMock;
using Microsoft.EntityFrameworkCore;



namespace CRUDTest
{
    public class CountriesServiceTest
    {
        private readonly ICountriesService _countriesService;
        public CountriesServiceTest()
        {


            var countriesInitialData = new List<Country>() { };

            DbContextMock<ApplicationDbContext> dbContextMock =
                new DbContextMock<ApplicationDbContext>(
                new DbContextOptionsBuilder<ApplicationDbContext>().Options);

            ApplicationDbContext dbContext = dbContextMock.Object;

            //creating mock DbSet for Countries
            dbContextMock.CreateDbSetMock(temp=> temp.Countries, countriesInitialData);

            ICountriesRepository countriesRepository = new CountriesRepository(dbContext);
            _countriesService = new CountriesService(countriesRepository);
        }

        #region AddCountry
        //When CountryAddRequest is null, it should throw
        //ArgumentNullException

        [Fact]
        //naming convention
        public async Task AddCountry_NullCountry()
        {
            //Arrange
            CountryAddRequest? request = null;

            //Assert

            await Assert.ThrowsAsync<ArgumentNullException>(async () =>
                  {
                     //Act
                     await _countriesService.AddCountry(request);

                  });



        }

        //When the CountryName is null, it should throw
        //ArgumentException 

        [Fact]
        //naming convention
        public async Task AddCountry_CountryNameIsNull()
        {
            //Arrange
            CountryAddRequest? request = new CountryAddRequest()
            {
                CountryName = null,
            };


            //Assert

            await Assert.ThrowsAsync<ArgumentException>(async() =>
            {
                //Act
               await _countriesService.AddCountry(request);

            });



        }

        //When the Country is duplicate, it should throw 
        //ArgumentException

        [Fact]
        //naming convention
        public async Task AddCountry_DuplicateCountryName()
        {
            //Arrange
            CountryAddRequest? request1 = new CountryAddRequest()
            {
                CountryName = "USA"
            };
            CountryAddRequest? request2 = new CountryAddRequest()
            {
                CountryName = "USA"
            };

            //Assert

            await Assert.ThrowsAsync<ArgumentException>(async() =>
            {
                //Act
                await _countriesService.AddCountry(request1);
                 await _countriesService.AddCountry(request2);

            });



        }

        //When the Country is valid it should insert(add)
        //the country to existing list of countries 

        [Fact]
        //naming convention
        public async Task AddCountry_ProperCountryDetails()
        {
            //Arrange
            CountryAddRequest? request = new CountryAddRequest()
            {
                CountryName = "Japan"
            };


            //Act
            CountryResponse response =
            await _countriesService.AddCountry(request);

            List<CountryResponse> countries_from_GetAllCountries =
              await  _countriesService.GetAllCountries();

            //Assert
            Assert.True(response.CountryID != Guid.Empty);
            Assert.Contains(response, countries_from_GetAllCountries);


        }

        #endregion

        #region GetAllCountries

        //the list of countries should be empty by default
        //before adding any countries
        [Fact]
        public async Task GetAllCountries_Emptylist()
        {

            //Act
            //calling the GetAllCountries method from the
            //CountriesService interface variable
            List<CountryResponse> actual_countries_response_list =
                await _countriesService.GetAllCountries();

            //Assert

            Assert.Empty(actual_countries_response_list);
        }

        public async Task GetAllCountries_AddFewCountries()
        {
            //Arrange 
            List<CountryAddRequest> country_request_list =
                new List<CountryAddRequest>()
                {
                    new CountryAddRequest() { CountryName = "USA" },
                    new CountryAddRequest() { CountryName = "Egypt" }
                };

            //Act
            List<CountryResponse> countries_list_from_add_country =
                new List<CountryResponse>();



            foreach (CountryAddRequest country_request in country_request_list)
            {
                countries_list_from_add_country.Add(await _countriesService.AddCountry(country_request));

            }
            List<CountryResponse> actualResponseFromList =
            await  _countriesService.GetAllCountries();

            //read each element from countries_list_from_add_country

            foreach (CountryResponse expected_country in countries_list_from_add_country)
            {
                Assert.Contains(expected_country, actualResponseFromList);
            }
        }

        #endregion

        #region GetCountryByCountryID

        [Fact]

           //if we supply null as country id we should get null 
           //as country response
            public async Task GetCountryByID_NullCountryID()
            {
               //Arrange
              Guid? countryId = null;
            
               //Act
            CountryResponse country_from_get_method = 
                await _countriesService.GetCountryByID(countryId);

            //Assert
             Assert.Null(country_from_get_method);
            
            }

        [Fact]

        public async Task GetCountryByID_ValidCountryID()
        {
            //Arrange
            CountryAddRequest country_from_add = new CountryAddRequest()
            {
                CountryName = "China"
            };
            CountryResponse country_response_from_add =
            await _countriesService.AddCountry(country_from_add);

            //Act
            CountryResponse? country_from_get = 
            await _countriesService.GetCountryByID(country_response_from_add.CountryID);

            //Assert
            Assert.Equal(country_response_from_add, country_from_get);
        
        }
        


            #endregion

        }


    }

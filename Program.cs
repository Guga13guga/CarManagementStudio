using CarManagementStudio.Interfaces;
using CarManagementStudio.Services;

IPersonManagementService personManagement= new PersonManagementService();
//personManagement.AddPerson(new CarManagementStudio.Models.Person
//{
//    FirstName = "John",
//    LastName = "Doe",
//    Age = 30,
//    Birthday = new DateTime(1993, 1, 1)
//});

//personManagement.AddPerson(new CarManagementStudio.Models.Person
//{
//    FirstName = "Luka",
//    LastName = "Doe",
//    Age = 21,
//    Birthday = new DateTime(1993, 1, 1)
//});



//personManagement.DeletePerson(2);
//var persons = personManagement.GetAllPersons();
//foreach (var person in persons)
//{
//    Console.WriteLine($"{person.Id} - {person.FirstName} {person.LastName} - {person.Age} - {person.Birthday}");
//}

//for (int i = 0; i < 100; i++)
//{

//    personManagement.AddPerson(new CarManagementStudio.Models.Person
//    {
//        FirstName = Faker.Name.First(),
//        LastName = Faker.Name.Last(),
//        Age = Faker.RandomNumber.Next(10,100),
//        Birthday = new DateTime(Faker.RandomNumber.Next(1960,2010), Faker.RandomNumber.Next(1, 12), 1)
//    });
//}

IContactManagementService contactManagement = new ContactManagementService();
//for (int i = 0; i < 100; i++)
//{
//    try
//    {
//    contactManagement.AddContact(new CarManagementStudio.Models.ContactInfo
//    {
//        Address = Faker.Address.StreetAddress(),
//        Email = Faker.Internet.Email(),
//        PhoneNumber = Faker.Phone.Number(),
//        Note = Faker.Lorem.Sentence(10),
//        UserId = Faker.RandomNumber.Next(1, 100)
//    });
//    }
//    catch (Exception)
//    {
//        continue;
//    }

//}

ICarManagementService carManagement = new CarManagementService();

IIdCardService carService = new IdCardService();
var cars = carManagement.GetAllCars();
foreach (var car in cars)
{
    Console.WriteLine($"{car.Id} - {car.Make} {car.Model} - {car.Year} - OwnerId: {car.PersonId}");
    var person = personManagement.GetPersonById(car.PersonId);
    Console.WriteLine($"Owner: {person.FirstName} {person.LastName}");
    var contact = contactManagement.GetAllContacts();
    var ownerContact = contact.Where(i => i.UserId == person.Id);
    foreach (var contactInfo in ownerContact)
    {
        Console.WriteLine($"   Contact - Email: {contactInfo.Email}, Phone: {contactInfo.PhoneNumber}, Address: {contactInfo.Address}");
    }
    var card = carService.GetAllCards();
    var ownerCard = card.FirstOrDefault(i => i.UserId == person.Id);
    if (ownerCard != null)
    {
        Console.WriteLine($"   ID Card - Number: {ownerCard.CardNumber}, Personal Number: {ownerCard.PersonalNumber}, Expiration Date: {ownerCard.ExpirationDate}");
    }
    Console.WriteLine();
}


//for (int i = 0; i < 500; i++)
//{
//    try
//    {
//        carService.AddNewCard(new CarManagementStudio.Models.IdCard
//        {
//            ExpirationDate = DateTime.Now.AddYears(Faker.RandomNumber.Next(1, 10)),
//            CardNumber = Faker.RandomNumber.Next(100000, 999999).ToString(),
//            PersonalNumber = Faker.RandomNumber.Next(100000000, 999999999).ToString(),
//            UserId = Faker.RandomNumber.Next(1, 100)
//        });
//    }
//    catch (Exception)
//    {
//        continue;
//    }

//}

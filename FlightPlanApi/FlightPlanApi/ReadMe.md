#FlightPlanApi

This project is a sample Rest API using the concept of managing flight plans. It is not an exchaustive implementation of a 'flight plan api' but a coding demonstration. In that sense, ignore the flight planning except in the context that, if it were a real API, users would need or expect certain flight planning data and operations. Those, to a degree, have been implemented. In reality, I could have used grocery shopping planning or supply chain planning and accomplished a similar project.

##Goals
1. **Rest API** - Demonstrate a simple Rest API, which is an architectural style. While this project uses C#/.Net and MVC pattern, another language such as node.js could have been used. Overall, a demonstration of Rest API is the key goal.
2. **Security** - Implement security foundations including basic authentication (at least, but read below), real-world security validation such as not trusting data from the datastore in addition to input from API calls.
3. **Software Design Principles** - Implement SOLID/DRY/YAGNI principles in the code. As an example, the database is implemented as an interface with strong encapsulatin. The purpose would be to aid quick and easy swap of datastores in the future. The current implementation is a simple text file datastore, but it could be swapped for a database such as SQL Server or MongoDB with minimal code changes.
4. **Cross-Cutting Standards** - Implement standard industry practices such as global authentication, documentation, centralized validation, SOLID, status/timeout handling, layered architecture.
5. **OWASP Security** - Addition of 'security scan' to Visual Studio project to demonstrate and mitigate security vulnerabilities in the code, specifically flaws that creep into development. OWASP code vulnerabilities and the prevention thereof are a major concern in the industry and this project takes strides in prevention.
6. **API Contract** - An API is a blackbox without documentation and that would not be user friendly. Swagger is implemented to provide a blueprint.
7. **Test-Driven Development** - Unit testing was added to project as it expedited the validation coding. In a full-fledged application, more unit tests would be added to attain 100% code coverage.

##Known 'Ick' Issues

There were a number of implementation matters that I would do differently in a real-world implementation. I will note them below as I would not want to imply to professional developers that I would deploy an actual Rest API with these sub-par features. These are some of the known issues:

1. **Basic Authentication** - I implemented a basic authentication scheme for the API so one would not need to stand-up the project with integrations. In a real-world implementation, I would have used a more robust authentication scheme such as OAuth2 or JWT. I would also have used a more secure password hashing algorithm such as bcrypt or Argon2.
2. **Data Storage** - I implemented a simple text file storage for the flight plans so one could stand-up the project without integrations. In a real-world implementation, I would have used a database such as SQL Server or MongoDB.
3. **Data Storage Change** - The datastore is a json file which traditionally is a read-only artifact but to demonstrate full CRUD operations, I implemented a write operation to the json file. As such, there are additional members which would not be present in a real-world implementation.
4. **Observability** - Logging states is important for troubleshooting but also, in the sense of security, observing in real-time that an attack is underway. This project does not implement observability but would if it were ever destined for production.

##The Core Tech
1. Developed in Microsoft Visual Studio 2026
2. ASP.NET Core Web API
3. C# 10; .NET 7

##Some Particular Tech
1. SecurityCodeScan.VS2019 for OWASP security scanning.
2. Swashbuckle.AspNetCore.SwaggerUI for Swagger documentation and testing.
3. Hybrid Caching

##Design Decisions
Here are some of the design decisions I made in the implementation of this project:
1. **TextDatabase** - The deserialization of the Json file does not trust the data in the file. It is validated against the FlightPlan model and any invalid data is ignored. This is a security measure to prevent malicious data from being injected into the system.
2. **IDatabase Dependency Injection** - The database is implemented as an interface that is injected into the database adapter. This allows for easy swapping of the database implementation in the future. It also demonstrates separation of concerns between the database and adapter.
3. **Async/Await** - All "database" operations are implemented as async/await to prevent blocking of the main thread even though the datastore is a simple json text file internal to the project. Traditional I/O operations on small, internal scripts are synchronous. However, in real world, this application would utilize external databases, and asynchronous calls. That would be best practice in .NET development and is especially important in web applications where blocking the main thread can lead to poor performance and scalability issues.
4. **Sealed** - Concrete implementations of interfaces are sealed to prevent inheritance and potential security vulnerabilities.
5. **HTTP 418 I'm a teapot** - This is a humorous implementation of the HTTP 418 status code. It is not a standard status code and should not be used in production code. It is used here to demonstrate the ability to return custom status codes from the API - not to mention all developers should be familiar with the full set of HTTP status codes, and hopefully have a sense of humor. It's also on the one URL that is anonymous authentication
6. **Validation Service** - Data is validated as all boundaries are crossed even if it is repetetive such as from the controller into the TextDatabase.cs. The repetition is due to TextDatabase.cs having public methods. The service itself is encapsulated in a single static class but future versions may refactor into a more versatile construct. For now, the YAGNA principal is followed.  
7. **Cancellation Token** - Cancellation token structs are required to consume services in a safe, cooperative manner rather than killing and potentially corrupting data or locking resources. In addition to saving server resources and data integrity, enforced timeouts are ensured to prevent DDos attacks.

##Debugging
1. **CancellationToken Timer** - If one debugs the application, note that there is a 5 second default cancellaton token. Pausing in the debugger for more than that period results in a canceled token. Update the value temporarily if debugging.
1. **Verifying Changes** - The Rest API has CRUD operations including, for example, delete. To visually confirm a change in the datastore FlightPlans.json, one needs to access this file in the data folder in the build environment. Also note that each new start of the application restores the original copy of the datastore, wiping out any prior changes.


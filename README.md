Read Me 

Application created to support a product management system.

Architecture 

API - The architecture has been set up following vertical slice - https://www.jimmybogard.com/vertical-slice-architecture/ using clean architecture roles for the main classes e.g. services and repos.

Blazor - UI Frontend communicating with the backend using http client 

Tests - Unit tests for key domain objects including product, pricing and discount 

Shared - This library was designed to share files that would be used across the API and Blazor project such as responses from the API's, common DTO's, Error handling and Constants 

Start up guide 
The launch settings for the api are set up to automatically add the swagger page on start up. The port numbers that were used for testing are below and are defined in the launch settings for the respective app.

Testing Blazor URL - https://localhost:7076/
Testing API URL - https://localhost:7154/

In the case that the API port number cannot be used, the baseurl in the appsettings on the Blazor Application will need to be updated to match the API. A rebuild may be required for the settings to be updated.

To Launch both the API and Blazor at the same time 

1) Select Drop down on new profile 
2) Configure Start Up Projects 
3) Select both the API & blazor project as start up under the action column
4) Run the app

 
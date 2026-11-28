# OnlineStore.ProductService

## Testing

Run tests from the repository root:

```bash
dotnet test OnlineStore.ProductService/tests/OnlineStore.ProductService.UnitTests/OnlineStore.ProductService.UnitTests.csproj
dotnet test OnlineStore.ProductService/tests/OnlineStore.ProductService.IntegrationTests/OnlineStore.ProductService.IntegrationTests.csproj
```

Or run the full solution:

```bash
dotnet test OnlineStore.ProductService/OnlineStore.ProductService.sln
```

Migration DB
<br>
Open Package Manager Console
<br>
Set Default project - OnlineStore.ProductService.DataAccess
<br>
Add-Migration InitialCreate -Context ProductDbContext -o Migrations
<br><br>

Update
<br>
Run app
<br>
or
<br>
Update-Database -Context ProductDbContext
<br>



To create https support into the docker container follow this steps:

dotnet dev-certs https --clean
dotnet dev-certs https -ep "$env:USERPROFILE\.aspnet\https\aspnetapp.pfx"  -p $CREDENTIAL_PLACEHOLDER$
dotnet dev-certs https --trust


In the preceding commands, replace $CREDENTIAL_PLACEHOLDER$ with a password.

This password is used to protect the certificate’s private key. The preceding commands create a self-signed certificate and trust it on the local machine. The certificate is stored in the user profile folder. The certificate is used by the Kestrel web server to enable HTTPS. The certificate is trusted on the local machine to avoid certificate warnings in the browser.
original articles - https://docs.microsoft.com/en-us/aspnet/core/security/enforcing-ssl?view=aspnetcore-5.0&tabs=visual-studio
 - https://learn.micros

<br><br>
Setup Github action to push docker container to ACR (Azure Conainer Registry)
<br>
https://learn.microsoft.com/en-us/azure/container-instances/container-instances-github-action

<br>
Get groupId
<br>
groupId=$(az group show --name <resource-group-name> --query id --output tsv)
<br>
groupId=$(az group show --name online-store-rg --query id --output tsv)
<br>
or just this command:
<br>
az group show --name online-store-rg --query id --output tsv

<br><br>
Then run this command to get the Azure credentials:
<br>
az ad sp create-for-rbac --scope $groupId --role Contributor --sdk-auth
<br>
az ad sp create-for-rbac --scope /subscriptions/xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx/resourceGroups/online-store-rg --role Contributor --sdk-auth
<br>
This command will return a JSON object with the credentials needed to authenticate to Azure. The output will look something like this:
```json
{
  "clientId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
  "clientSecret": "xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx",
  "subscriptionId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
  "tenantId": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
  ...
}
```

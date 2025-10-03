using Azure.Data.Tables;
using AzureTableMVC.Models;

namespace AzureTableMVC.Services
{
    public class TableStorageService
    {
        private readonly TableClient _tableClient;

        public TableStorageService(string accountName, string accountKey, string tableName)
        {
            string uri = $"https://{accountName}.table.core.windows.net";
            var serviceClient = new TableServiceClient(
                new Uri(uri),
                new TableSharedKeyCredential(accountName, accountKey));

            _tableClient = serviceClient.GetTableClient(tableName);
            _tableClient.CreateIfNotExists();
        }

        public async Task AddCustomerAsync(string email, string phone)
        {
            var entity = new Customer
            {
                PartitionKey = "Users",
                RowKey = Guid.NewGuid().ToString(),
                Email = email,
                PhoneNumber = phone
            };

            await _tableClient.AddEntityAsync(entity);
        }
    }
}


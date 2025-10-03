using System;
using Azure;
using Azure.Data.Tables;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace ICETASK3
{
    //Not to sure how to create the Cosmos DB so again just did a template
    public static class Function1
    {
        [FunctionName("Function1")]
        public static async Task Run(
            [QueueTrigger("queue", Connection = "connection")] string myQueueItem,
            ILogger log)
        {
            log.LogInformation($"Queue message received: {myQueueItem}");

            string storageUri = Environment.GetEnvironmentVariable("TableStorageUri");
            string accountName = Environment.GetEnvironmentVariable("TableStorageAccountName");
            string accountKey = Environment.GetEnvironmentVariable("TableStorageAccountKey");

            var serviceClient = new TableServiceClient(
                new Uri(storageUri),
                new TableSharedKeyCredential(accountName, accountKey)
            );

            var tableClient = serviceClient.GetTableClient("Messages");
            await tableClient.CreateIfNotExistsAsync();

            var entity = new MessageEntity
            {
                PartitionKey = "QueueMessages",
                RowKey = Guid.NewGuid().ToString(),
                Content = myQueueItem
            };

            await tableClient.AddEntityAsync(entity);

            log.LogInformation("Message written to Table storage.");
        }
    }
}
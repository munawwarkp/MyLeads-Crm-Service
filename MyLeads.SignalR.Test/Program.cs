using Microsoft.AspNetCore.SignalR.Client;

var connection = new HubConnectionBuilder()
   .WithUrl("https://localhost:7049/hubs/notifications", options =>
   {
       options.AccessTokenProvider = () =>
           Task.FromResult<string?>("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjZkM2VjOGRiLTNhYzMtNGNmYy1iNmVmLTc3MmI4MjllYWE5NSIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL25hbWUiOiJNdW5hd3dhciBLUCIsImh0dHA6Ly9zY2hlbWFzLnhtbHNvYXAub3JnL3dzLzIwMDUvMDUvaWRlbnRpdHkvY2xhaW1zL2VtYWlsYWRkcmVzcyI6InRlc3RAY29tcGFueS5jb20iLCJDb21wYW55SWQiOiJlMTMyNTI2OC02MzZmLTQ0YzMtODdkZi00MzhkNmM1NDA1MzQiLCJSb2xlSWQiOiI2YzRmNmI2Ni03NDE4LTRhYmYtYjAwZi01ZmFhZjMxNTA5ZWIiLCJUb2tlblR5cGUiOiJDb21wYW55QWNjZXNzIiwiZXhwIjoxNzk4MjcyMTk2LCJpc3MiOiJNeUxlYWRzLklkZW50aXR5IiwiYXVkIjoiTXlMZWFkcy5TZXJ2aWNlcyJ9.nPZuoDfsJpCVkwstECck7zs2ypKnxWbqmMCp9CNcUjE");
   })
    .WithAutomaticReconnect()
    .Build();

connection.On<object>("ReceiveNotification", notification =>
{
    Console.WriteLine("New notification received!");
    Console.WriteLine(notification);
});

await connection.StartAsync();


Console.WriteLine("Connected to NotificationsHub.");
Console.WriteLine("Waiting for notifications...");

await Task.Delay(Timeout.Infinite);
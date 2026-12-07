using DotAndGame.Client;

var client = new ClientAsync("127.0.0.1", 8888);
await client.Connect();

// Tcp Chat Server

using NetNetworkTcpChatServerApp;

TcpChatServer server = new TcpChatServer();
await server.ListenAsync();
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net.Sockets;
using System.Threading;

using GTA;

namespace ChaosIV.Twitch
{
	public struct ChatMessage
	{
		public string Username;
		public string Message;
	}

	public class TwitchChatClient : IDisposable
	{
		private Thread _thread;
		private TcpClient _tcpClient;
		private StreamReader _reader;
		private StreamWriter _writer;
		private ConcurrentQueue<ChatMessage> _messageQueue = new ConcurrentQueue<ChatMessage>();
		private volatile bool _running;
		private string _channel;

		public Action<string, string> OnChatMessage;

		public TwitchChatClient(string channel) {
			_channel = channel;
		}

		public void Connect() {
			_running = true;
			_thread = new Thread(_ConnectLoop) {
				IsBackground = true
			};
			_thread.Start();
		}

		private void _ConnectLoop() {
			while (_running) {
				try {
					_tcpClient = new TcpClient("irc.chat.twitch.tv", 6667) {
						ReceiveTimeout = 10000
					};
					_reader = new StreamReader(_tcpClient.GetStream());
					_writer = new StreamWriter(_tcpClient.GetStream()) { AutoFlush = true };

					// Anonymous authentication
					_writer.WriteLine("PASS SCHMOOPIIE");
					_writer.WriteLine("NICK justinfan" + EffectData.R.Next(10000, 99999));
					_writer.WriteLine("JOIN #" + _channel);

					Game.Console.Print("TwitchChat: Connected to #" + _channel);

					_ReadLoop();
				}
				catch (Exception ex) {
					if (_running) {
						Game.Console.Print("TwitchChat: Connection error: " + ex.Message);
						Thread.Sleep(5000);
					}
				}
			}
		}

		private void _ReadLoop() {
			string line;
			while (_running) {
				try {
					line = _reader.ReadLine();
				}
				catch (IOException ex) {
					// ReceiveTimeout expiring is normal — no chat messages in 10s
					// Inner SocketException with TimedOut indicates a read timeout, not a disconnect
					if (ex.InnerException is SocketException sockEx && sockEx.SocketErrorCode == SocketError.TimedOut) {
						continue;
					}
					break;
				}
				catch (SocketException) {
					break;
				}

				if (line == null) {
					break;
				}

				if (line.StartsWith("PING ")) {
					_writer.WriteLine("PONG " + line.Substring(5));
					continue;
				}

				if (line.Contains(" PRIVMSG ")) {
					// Format: :username!username@username.tmi.twitch.tv PRIVMSG #channel :message
					int nameEnd = line.IndexOf('!');
					if (nameEnd < 0) {
						continue;
					}
					string username = line.Substring(1, nameEnd - 1);

					int msgStart = line.IndexOf(" :", 1);
					if (msgStart < 0) {
						continue;
					}
					string message = line.Substring(msgStart + 2);

					_messageQueue.Enqueue(new ChatMessage { Username = username, Message = message });
				}
			}
		}

		public void ProcessPendingMessages() {
			try {
				while (_messageQueue.TryDequeue(out ChatMessage msg)) {
					OnChatMessage?.Invoke(msg.Username, msg.Message);
				}
			}
			catch (Exception ex) {
				Game.Console.Print("TwitchChat: ProcessPendingMessages error: " + ex.Message);
			}
		}

		public void Dispose() {
			_running = false;
			try {
				_tcpClient?.Close();
			}
			catch { }
			_thread?.Join(3000);
		}
	}
}

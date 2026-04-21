using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

using GTA;

using Newtonsoft.Json;

namespace ChaosIV.ObsWidget
{
	public class ObsWidgetServer : IDisposable
	{
		private HttpListener _listener;
		private Thread _thread;
		private volatile bool _running;
		private int _port;

		private readonly List<StreamWriter> _sseClients = new List<StreamWriter>();
		private readonly object _lock = new object();

		private static readonly string _html = @"<!DOCTYPE html>
<html>
<head>
<meta charset=""utf-8"">
<style>
* { margin: 0; padding: 0; box-sizing: border-box; }
body { background: transparent; font-family: Arial, sans-serif; color: white; padding: 10px; }
.poll-container { max-width: 400px; }
.poll-title { font-size: 18px; font-weight: bold; margin-bottom: 8px; text-shadow: 1px 1px 2px rgba(0,0,0,0.8); }
.option { margin-bottom: 6px; }
.option-name { font-size: 14px; margin-bottom: 2px; text-shadow: 1px 1px 2px rgba(0,0,0,0.8); }
.bar-bg { background: rgba(255,255,255,0.15); border-radius: 3px; height: 16px; overflow: hidden; }
.bar-fill { height: 100%; background: rgba(255,200,0,0.8); border-radius: 3px; transition: width 0.3s ease; min-width: 0; }
.votes { font-size: 11px; color: rgba(255,255,255,0.7); text-shadow: 1px 1px 2px rgba(0,0,0,0.8); }
.winner .bar-fill { background: rgba(0,200,80,0.9); }
.winner .option-name { color: #0f0; }
.hidden { display: none; }
</style>
</head>
<body>
<div class=""poll-container"">
<div class=""poll-title hidden"" id=""title"">ChaosIV - Vote!</div>
<div id=""options""></div>
</div>
<script>
var es = new EventSource('/events');
var optionsEl = document.getElementById('options');
var titleEl = document.getElementById('title');

es.onmessage = function(e) {
	var data = JSON.parse(e.data);
	titleEl.classList.remove('hidden');

	var html = '';
	for (var i = 0; i < data.options.length; i++) {
		var pct = data.totalVotes > 0 ? Math.round(data.votes[i] / data.totalVotes * 100) : 0;
		var isWinner = data.ended && data.winnerIndex === i;
		html += '<div class=""option' + (isWinner ? ' winner' : '') + '"">';
		html += '<div class=""option-name"">' + (i+1+data.displayOffset) + '. ' + data.options[i] + '</div>';
		html += '<div class=""bar-bg""><div class=""bar-fill"" style=""width:' + pct + '%""></div></div>';
		html += '<div class=""votes"">' + data.votes[i] + ' votes</div>';
		html += '</div>';
	}
	optionsEl.innerHTML = html;
};
es.onerror = function() {
	optionsEl.innerHTML = '';
	titleEl.classList.add('hidden');
};
</script>
</body>
</html>";

		public ObsWidgetServer(int port) {
			_port = port;
		}

		public void Start() {
			_running = true;
			_thread = new Thread(_ListenerLoop) {
				IsBackground = true
			};
			_thread.Start();
		}

		private void _ListenerLoop() {
			try {
				_listener = new HttpListener();
				_listener.Prefixes.Add("http://localhost:" + _port + "/");
				_listener.Start();
				Game.Console.Print("OBS Widget: Listening on port " + _port);
			}
			catch (Exception ex) {
				Game.Console.Print("OBS Widget: Failed to start: " + ex.Message);
				return;
			}

			while (_running) {
				try {
					var context = _listener.GetContext();
					var response = context.Response;

					if (context.Request.Url.AbsolutePath == "/events") {
						// SSE endpoint — handle on a separate thread so listener loop continues
						var t = new Thread(() => _HandleSseClient(context));
						t.IsBackground = true;
						t.Start();
					}
					else {
						// Serve HTML page
						response.ContentType = "text/html";
						response.Headers.Add("Cache-Control", "no-cache");
						response.AddHeader("Access-Control-Allow-Origin", "*");

						var buffer = Encoding.UTF8.GetBytes(_html);
						response.ContentLength64 = buffer.Length;
						response.OutputStream.Write(buffer, 0, buffer.Length);
						response.OutputStream.Close();
					}
				}
				catch (HttpListenerException) {
					if (!_running) break;
				}
				catch (ObjectDisposedException) {
					break;
				}
				catch (Exception ex) {
					Game.Console.Print("OBS Widget: Error: " + ex.Message);
				}
			}
		}

		private void _HandleSseClient(HttpListenerContext context) {
			var response = context.Response;
			response.ContentType = "text/event-stream";
			response.Headers.Add("Cache-Control", "no-cache");
			response.AddHeader("Access-Control-Allow-Origin", "*");

			var writer = new StreamWriter(response.OutputStream, Encoding.UTF8) { AutoFlush = true };

			lock (_lock) {
				_sseClients.Add(writer);
			}

			try {
				writer.Write(": connected\n\n");

				int lastHeartbeat = ChaosState.Heartbeat;
				int staleCount = 0;

				while (_running) {
					Thread.Sleep(2000);

					// Detect script stop: ChaosLoop heartbeat stops incrementing
					int currentHeartbeat = ChaosState.Heartbeat;
					if (currentHeartbeat == lastHeartbeat) {
						staleCount++;
						if (staleCount >= 5) {
							// No game ticks for ~10s — scripts are stopped
							break;
						}
					}
					else {
						lastHeartbeat = currentHeartbeat;
						staleCount = 0;
					}

					// Send keepalive comment
					try {
						writer.Write(": keepalive\n\n");
					}
					catch (IOException) {
						break;
					}
				}
			}
			catch { }
			finally {
				lock (_lock) {
					_sseClients.Remove(writer);
				}
				try { response.Close(); } catch { }
			}
		}

		public void PushUpdate(string[] options, int[] votes, bool ended, int winnerIndex, int displayOffset) {
			int total = 0;
			if (votes != null) {
				foreach (int v in votes) total += v;
			}

			var payload = new Dictionary<string, object> {
				{ "options", options },
				{ "votes", votes },
				{ "totalVotes", total },
				{ "ended", ended },
				{ "winnerIndex", winnerIndex },
				{ "displayOffset", displayOffset }
			};

			string json = JsonConvert.SerializeObject(payload);
			string message = "data: " + json + "\n\n";

			lock (_lock) {
				for (int i = _sseClients.Count - 1; i >= 0; i--) {
					try {
						_sseClients[i].Write(message);
						_sseClients[i].Flush();
					}
					catch {
						try { _sseClients[i].Close(); } catch { }
						_sseClients.RemoveAt(i);
					}
				}
			}
		}

		public void Dispose() {
			_running = false;
			try {
				_listener?.Stop();
			}
			catch { }
			lock (_lock) {
				foreach (var client in _sseClients) {
					try { client.Close(); } catch { }
				}
				_sseClients.Clear();
			}
		}
	}
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

using ChaosIV.WS.Messages;

using GTA;
using GTA.Native;

namespace ChaosIV
{
	public class ChaosMain : Script {
		int EffectInterval;
		List<Action> Loops = new List<Action>();
		List<Effect> AllEffects = new List<Effect>();
		List<Effect> RecentEffects = new List<Effect>(3);

		private PollProxy _twitchPollProxy;
		private Timer _twitchPollCooldown;
		private bool _isTwitchPollCd = false;
		private int _twitchPollTime;
		private bool _twitchApplyRandomEffectOnCooldown;

		public ChaosMain() {
			Interval = 16;
			ChaosState.Player = Player;
			ChaosState.Wait = (ms) => Wait(ms);
			Tick += new EventHandler(ChaosLoop);
			PerFrameDrawing += new GraphicsEventHandler(ChaosDraw);

			EffectData.AddEpisodeVehicles(Game.CurrentEpisode);

			if (Game.CurrentEpisode == GameEpisode.TLAD) {
				ChaosState.BarColor = Color.Red;
			} else if (Game.CurrentEpisode != GameEpisode.GTAIV) {
				ChaosState.BarColor = Color.Magenta;
			}

			// Register effects by category
			Effects.MiscEffects.Register(AllEffects);
			Effects.PedEffects.Register(AllEffects);
			Effects.PlayerEffects.Register(AllEffects);
			Effects.TimeEffects.Register(AllEffects);
			Effects.VehicleEffects.Register(AllEffects);
			Effects.WeatherEffects.Register(AllEffects);

			// Settings
			var dE = Settings.GetValueString("disabledEffects").Split(',');

			if (dE[0] != "") {
				foreach (string e in dE) {
					AllEffects.Remove(AllEffects.Find(x => x.Name == e));
					Game.Console.Print("Disabled effect \"" + e + "\".");
				}
			}

			EffectInterval = Settings.GetValueInteger("effectInterval", 30) * 1000;

			var ffzTwitchPollsEnabled = Settings.GetValueBool("ffzTwitchPolls", false);
			if (ffzTwitchPollsEnabled) {
				_twitchPollTime = Settings.GetValueInteger("ffzPollTime", 60);
				var pollCooldown = Settings.GetValueInteger("ffzPollCooldown", 60);
				_twitchApplyRandomEffectOnCooldown = Settings.GetValueBool("ffzApplyRandomEffectOnCooldown", true);

				Game.Console.Print($"Starting Twitch polls with interval {_twitchPollTime}");

				ChaosState.EffectTimer = new Timer();
				ChaosState.EffectTimer.Interval = _twitchPollTime * 1000;

				_twitchPollCooldown = new Timer();
				_twitchPollCooldown.Interval = pollCooldown * 1000;
				_twitchPollCooldown.Tick += new EventHandler(OnAfterPollCooldown);

				var port = Settings.GetValueInteger("ffzPort", 8088);
				var ffzPassphrase = Settings.GetValueString("ffzPassphrase");

				var scriptPath = Path.GetDirectoryName(Filename);
				_twitchPollProxy = new PollProxy(port, ffzPassphrase, scriptPath);
				_twitchPollProxy.OnConnect += PollOnConnect;
				_twitchPollProxy.OnDisconnect += PollOnDisconnect;
				_twitchPollProxy.OnError += PollOnError;
				_twitchPollProxy.OnCreate += PollOnCreate;
				_twitchPollProxy.OnEnd += PollOnEnd;
				_twitchPollProxy.OnAuth += PollClientAuth;
			}
			else {
				Game.Console.Print($"Starting random effects with interval {EffectInterval}");
				ChaosState.EffectTimer = new Timer();
				ChaosState.EffectTimer.Tick += new EventHandler(DeployRandomEffect);
				ChaosState.EffectTimer.Interval = EffectInterval;
				ChaosState.EffectTimer.Start();
			}
		}

		public static void ReportException(Exception ex, [CallerMemberName]string location = "(Caller name not set)")
		{
			Game.Console.Print($"\n{location}:\n  Exception {ex.GetType().Name}: {ex.Message}");
			if (ex.InnerException != null) {
				Game.Console.Print($"  Inner Exception {ex.InnerException.GetType().Name}: {ex.InnerException.Message}");
			}
		}

		public void ChaosDraw(object s, GraphicsEventArgs e) {
			e.Graphics.Scaling = FontScaling.ScreenUnits;

			// Blind
			if (ChaosState.IsBlind) {
				e.Graphics.DrawRectangle(new RectangleF(0f, 0f, 1f, 1f), Color.Black);
			}

			// No HUD
			if (ChaosState.IsHUDless) {
				// The radar shows up every few hundred frames, idk why. So draw the rectangle for now
				//Function.Call("HIDE_HUD_AND_RADAR_THIS_FRAME");
				e.Graphics.DrawRectangle(new RectangleF(0.0529f, 0.755f, 0.112f, 0.19f), Color.Black);
				e.Graphics.DrawText("No HUD", new RectangleF(0.0529f, 0.755f, 0.112f, 0.19f), TextAlignment.Center, Color.FromArgb(128, 128, 128), ChaosState.SmallFont);
			}

			// Draw Timer Bar
			e.Graphics.DrawRectangle(new RectangleF(0f, 0f, 1f, 0.02f), Color.FromArgb(70, 10, 10, 10));
			e.Graphics.DrawText("ChaosIV", new RectangleF(0f, 0f, 1f, 0.02f), TextAlignment.Center, Color.FromArgb(128, 128, 128), ChaosState.SmallFont);
			if (_isTwitchPollCd) {
				e.Graphics.DrawRectangle(new RectangleF(0f, 0f, (float)(1 - (double)_twitchPollCooldown.ElapsedTime / _twitchPollCooldown.Interval), 0.02f), Color.FromArgb(128, 255, 255, 0));
			}
			else {
				e.Graphics.DrawRectangle(new RectangleF(0f, 0f, (float)((double)ChaosState.EffectTimer.ElapsedTime / ChaosState.EffectTimer.Interval), 0.02f), ChaosState.BarColor);
			}

			// Draw Recent AllEffects
			if (RecentEffects.Count >= 1) {
				if (RecentEffects[0].Timer != null) DrawRecentEffectBar(e, 0);
				e.Graphics.DrawText(RecentEffects[0].Name, new RectangleF(0f, 0.04f, 1f, 0.02f), TextAlignment.Center, ChaosState.SmallFont);
			}

			if (RecentEffects.Count >= 2) {
				if (RecentEffects[1].Timer != null) DrawRecentEffectBar(e, 1);
				e.Graphics.DrawText(RecentEffects[1].Name, new RectangleF(0f, 0.07f, 1f, 0.02f), TextAlignment.Center, ChaosState.SmallFont);
			}

			if (RecentEffects.Count == 3) {
				if (RecentEffects[2].Timer != null) DrawRecentEffectBar(e, 2);
				e.Graphics.DrawText(RecentEffects[2].Name, new RectangleF(0f, 0.1f, 1f, 0.02f), TextAlignment.Center, ChaosState.SmallFont);
			}
		}

		private void DrawRecentEffectBar(GraphicsEventArgs e, int effectIndex)
		{
			e.Graphics.DrawRectangle(0.5f, 0.05f + effectIndex * 0.03f, (float)((double)(RecentEffects[effectIndex].Timer.Interval - RecentEffects[effectIndex].Timer.ElapsedTime) / RecentEffects[effectIndex].Timer.Interval * 0.4), 0.02f, Color.FromArgb(128, 255, 255, 0));
		}

		public void ChaosLoop(object s, EventArgs e) {
			Function.Call("SET_MAX_WANTED_LEVEL", 6);

			for (int i = RecentEffects.Count - 1; i >= 0; i--) {
				if (RecentEffects[i].Timer != null) {
					if (RecentEffects[i].Timer.ElapsedTime > RecentEffects[i].Timer.Interval) {
						RecentEffects[i].Stop?.Invoke();
						RecentEffects[i].Timer.Stop();
						Loops.Remove(RecentEffects[i].Loop);
						RecentEffects.RemoveAt(i);
					}
				}
			}

			if (Loops.Count > 0) {
				foreach (Action a in Loops) {
					try {
						a();
					} catch (Exception ex) {
						Game.Console.Print(ex.Message + ex.StackTrace);
					}
				}
			}
		}

		public void DeployRandomEffect(object s, EventArgs e) {
			Effect next = AllEffects[EffectData.R.Next(AllEffects.Count)];

			DeployEffect(next);

			ChaosState.EffectTimer.Start();
		}

		public void DeployEffect(Effect nextEffect) {
			if (nextEffect.Timer != null && RecentEffects.Contains(nextEffect)) {
				RecentEffects.Find(x => x.Name == nextEffect.Name).Start();
			}
			else {
				if (nextEffect.Conflicts != null) {
					foreach (string c in nextEffect.Conflicts) {
						Effect conflictEffect = RecentEffects.Find(x => x.Name == c);
						if (conflictEffect.Name != null) {
							Loops.Remove(conflictEffect.Loop);
							conflictEffect.Stop?.Invoke();
							conflictEffect.Timer?.Stop();
							RecentEffects.Remove(conflictEffect);
						}
					}
				}

				if (RecentEffects.Count == 3) {
					foreach (Effect f in RecentEffects) {
						if (f.Timer == null || f.Timer.ElapsedTime > f.Timer.Interval) {
							Loops.Remove(f.Loop);
							f.Stop?.Invoke();
							f.Timer?.Stop();
							RecentEffects.Remove(f);
							break;
						}
					}

					if (RecentEffects.Count == 3) {
						Loops.Remove(RecentEffects[0].Loop);
						RecentEffects[0].Stop?.Invoke();
						RecentEffects[0].Timer?.Stop();
						RecentEffects.Remove(RecentEffects[0]);
					}
				}
				RecentEffects.Add(nextEffect);

				nextEffect.Start();
				nextEffect.Timer?.Start();
				if (nextEffect.Loop != null) {
					Loops.Add(nextEffect.Loop);
				}
			}
		}

		private void PollOnConnect() {
			_twitchPollProxy.SendAuth();
		}

		private void PollOnDisconnect() {
			ChaosState.EffectTimer.Stop();
			_twitchPollCooldown.Stop();
		}

		private void PollOnError(Error error) {
			// Somtetimes this error occurs. Waiting poll cooldown and trying again.
			if (error.id == "cannot_poll" && error.err == "Unable to create poll.") {
				_twitchPollCooldown.Start();
				_isTwitchPollCd = true;
			}
		}

		private void PollClientAuth() {
			Game.Console.Print("FFZ Auth Success.");
			_twitchPollCooldown.Start();
			_isTwitchPollCd = true;
		}

		private void PollOnCreate() {
			ChaosState.EffectTimer.Start();
		}

		public void OnAfterPollCooldown(object s, EventArgs e) {
			_twitchPollCooldown.Stop();
			_isTwitchPollCd = false;

			// deploy random effect on new poll and start effect cooldown
			if (_twitchApplyRandomEffectOnCooldown) {
				DeployRandomEffect(null, null);
			}
			ChaosState.EffectTimer.Stop();

			_twitchPollProxy.CreatePoll(GetRandomEffectNames(), in _twitchPollTime);
		}

		private void PollOnEnd(PollResult pollResult) {
			int maxVote = pollResult.poll.choices.Max((ChoiceResult i) => { return i.votes; });
			var maxChoices = pollResult.poll.choices.Where((ChoiceResult i) => { return i.votes == maxVote; });
			ChoiceResult winner = (maxChoices.Count() > 0)
				? maxChoices.ToArray()[ EffectData.R.Next(maxChoices.Count()) ]
				: maxChoices.First()
			;

			Effect next = AllEffects.Find(x => x.Name == winner.text);

			DeployEffect(next);

			_twitchPollCooldown.Start();
			_isTwitchPollCd = true;
			ChaosState.EffectTimer.Stop();
		}

		protected string[] GetRandomEffectNames() {
			var result = new string[EffectData.R.Next(2, 6)];
			var randIdxs = new int[6];
			int rand;

			for (var i = 0; i < result.Count(); i++) {
				do {
					rand = EffectData.R.Next(AllEffects.Count);
				} while (Array.Exists(randIdxs, v => v == rand));

				randIdxs[i] = rand;
				result[i] = AllEffects[rand].Name;
			}

			return result;
		}
	}
}

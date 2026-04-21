using System;
using System.Collections.Generic;
using System.Linq;

namespace ChaosIV.Twitch
{
	public class VoteManager
	{
		private string[] _options;
		private Dictionary<string, int> _votes = new Dictionary<string, int>();
		private bool _pollActive;
		private int _displayOffset;

		public Action OnPollUpdate;

		public void StartPoll(string[] effectNames) {
			_options = effectNames;
			_votes.Clear();
			_pollActive = true;

			// Alternate offset: 0 for even rounds, N for odd rounds
			if (_displayOffset == 0 && effectNames.Length > 0) {
				_displayOffset = effectNames.Length;
			}
			else {
				_displayOffset = 0;
			}
		}

		public void ProcessVote(string username, string message) {
			if (!_pollActive || _options == null || _options.Length == 0) {
				return;
			}

			string trimmed = message.Trim();
			int index = -1;

			// Try number: "1"-"N" or "N+1"-"2N" depending on round offset
			if (int.TryParse(trimmed, out int num)) {
				int mapped = num - 1 - _displayOffset;
				if (mapped >= 0 && mapped < _options.Length) {
					index = mapped;
				}
			}

			// Try exact effect name match (case-insensitive)
			if (index < 0) {
				for (int i = 0; i < _options.Length; i++) {
					if (string.Equals(_options[i], trimmed, StringComparison.OrdinalIgnoreCase)) {
						index = i;
						break;
					}
				}
			}

			if (index >= 0) {
				_votes[username] = index;
				OnPollUpdate?.Invoke();
			}
		}

		public int EndPoll() {
			_pollActive = false;

			if (_votes.Count == 0) {
				return -1;
			}

			// Count votes per option
			int[] counts = CurrentVoteCounts;
			int maxVotes = counts.Max();

			// Find all options with max votes (tie-break)
			var tied = new List<int>();
			for (int i = 0; i < counts.Length; i++) {
				if (counts[i] == maxVotes) {
					tied.Add(i);
				}
			}

			if (tied.Count == 1) {
				return tied[0];
			}

			// Random tie-break
			return tied[EffectData.R.Next(tied.Count)];
		}

		public string GetOptionName(int index) {
			if (_options == null || index < 0 || index >= _options.Length) {
				return null;
			}
			return _options[index];
		}

		public string[] CurrentOptions {
			get { return _options; }
		}

		public int DisplayOffset {
			get { return _displayOffset; }
		}

		public int[] CurrentVoteCounts {
			get {
				if (_options == null) {
					return new int[0];
				}

				int[] counts = new int[_options.Length];
				foreach (var vote in _votes) {
					if (vote.Value >= 0 && vote.Value < counts.Length) {
						counts[vote.Value]++;
					}
				}
				return counts;
			}
		}
	}
}

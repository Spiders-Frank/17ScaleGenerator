using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace _17ScaleGenerator
{
	static class SoundPlayer
	{
		static bool _playing = false;

		//Play a sequence of notes.
		public static async Task PlaySequenceAsync(Note[] sequence)
		{
			_playing = true;
			
			for (int i = 0; i < sequence.Length; i++)
			{
				await Task.Run(() =>
				{
					if (_playing == true) { PlayNote(sequence[i].Frequency); }
				});
			}
			
			/*
			await Task.Run(() =>
			{
				if (_playing == true) { PlayNoteSequence(sequence); }
			});
			*/
		}

		//Play a note.
		public static void PlayNote( float frequency = 261.63f)
		{
			var playingNote = new SignalGenerator()
			{
				Gain = 0.15,
				Frequency = frequency,
				Type = SignalGeneratorType.SawTooth
			}.Take(TimeSpan.FromSeconds(1.5f));

			/*
			var playingNoteADSR = new AdsrSampleProvider(playingNote.ToMono()){
				AttackSeconds = 0.05f,
				ReleaseSeconds = 0.3f
			};
			using (var wo = new WaveOutEvent())	//using deletes variable once we leave scope.
			{
				wo.Init(playingNoteADSR);
				wo.Play();
				Thread.Sleep(70);               //Sustain
				playingNoteADSR.Stop();         //Release.
				while (wo.PlaybackState == PlaybackState.Playing && _playing == true) { }
			}
			*/

			var playingNoteADSR = new AdsrSampleProvider(playingNote.ToMono())
			{
				AttackSeconds = 0.05f,
				ReleaseSeconds = 0.5f
			};
			var wo = new WaveOutEvent();
			wo.Init(playingNoteADSR);
			wo.Play();
			Thread.Sleep(80);               //Sustain
			playingNoteADSR.Stop();         //Release.
			Thread.Sleep(180);				//Wait before triggering next note.
			//while (wo.PlaybackState == PlaybackState.Playing && _playing == true) { }
		}

		public static void PlayNoteSequence(Note[] sequence)
		{
			WaveOutEvent[] events = new WaveOutEvent[sequence.Length];

			for (int i = 0; i < sequence.Length; i++)
			{
				var playingNote = new SignalGenerator()
				{
					Gain = 0.2,
					Frequency = sequence[i].Frequency,
					Type = SignalGeneratorType.Sin
				}.Take(TimeSpan.FromSeconds(1.5f));

				var playingNoteADSR = new AdsrSampleProvider(playingNote.ToMono())
				{
					AttackSeconds = 0.05f,
					ReleaseSeconds = 0.3f
				};

				events[i] = new WaveOutEvent();
				events[i].Init(playingNoteADSR);
			}

			for (int i = 0; i < sequence.Length; i++)
			{
				events[i].Play();
				Thread.Sleep(500);               //Sustain
				//???;                          //Release.
				if (i > 0)
				{
					events[i-1].Stop();
				}

				//while (events[i].PlaybackState == PlaybackState.Playing && _playing == true) { }
			}
		}

		public static void StopPlaying()
		{
			_playing = false;
		}
	}
}

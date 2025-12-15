using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17ScaleGenerator
{
    static class MusicTheory
    {
        static Note[] _standardNotes =
        {
            new Note("C", 4,    261.63f, 0),
            new Note("Db", 4,   277.02f, 1),
            new Note("C#", 4,   292.41f, 2),
            new Note("D", 4,    307.80f, 3),
            new Note("Eb", 4,   323.19f, 4),
            new Note("D#", 4,   338.58f, 5),
            new Note("E", 4,    353.97f, 6),
            new Note("F", 4,    369.36f, 7),
            new Note("Gb", 4,   384.75f, 8),
            new Note("F#", 4,   400.14f, 9),
            new Note("G", 4,    415.53f, 10),
            new Note("Ab", 4,   430.92f, 11),
            new Note("G#", 4,   446.31f, 12),
            new Note("A", 4,    461.70f, 13),
            new Note("Bb", 4,   477.09f, 14),
            new Note("A#", 4,   492.48f, 15),
            new Note("B", 4,    507.87f, 16)
        };
        // Interval names. Index corresponds with interval steps.
        static string[] _intervals =
        {
            "Unison",
            "Minor 2nd",
            "Neutral 2nd",
            "Major 2nd",
            "Minor 3rd",
            "Diminished 4th",
            "Major 3rd",
            "Perfect 4th",
            "Diminished 5th",
            "Augmented 4th",
            "Perfect 5th",
            "Minor 6th",
            "Augmented 5th",
            "Major 6th",
            "Minor 7th",
            "Diminished 8ve",
            "Major 7th",
            "Octave"
        };

        static List<MosScale> AllMosScales;

        static MusicTheory()
        {
            AllMosScales = GenerateMosScales();
        }

        public static Note[] GetNotes()
        {
            return _standardNotes;
        }

        //Return all MOS classes of a given generator
        public static List<string> GetMosClass(int generator)
        {
            IEnumerable<string> scalesQuery =
                from scale in AllMosScales
                where scale.Generator == generator
                select scale.MOSStr;
            return scalesQuery.ToList();
        }

        //Transpose note by number of steps.
        public static Note Transpose(Note root, int steps)
        {
            // Find root index in _standard notes
            int indexOfRoot;
            int indexOfNote;
            Note newNote;

            for (indexOfRoot = 0; indexOfRoot < 17; indexOfRoot++)
            {
                if (_standardNotes[indexOfRoot] == root)
                {
                    //found it
                    break;
                }
            }

            // Increment root by steps
            indexOfNote = indexOfRoot + steps;

            // Create new note
            newNote = _standardNotes[indexOfNote % 17].NoteDeepCopy();

            // Check if note is in next octave
            if (indexOfNote > 16)
            {
                newNote.Octave++;
                newNote.Frequency *= 2;
            }

            return newNote;
        }

        //Find scale. Convert steps to Notes.
        public static Note[] ScaleNotes( Note root, int generator, int[] mos)
        {
            List<Note> scale = new List<Note>();
            MosScale selectedScale;
            int stepsTotal = 0;

            selectedScale = AllMosScales.Find(x =>
                (x.Generator == generator) &
                (x.MOS[0] == mos[0]) &
                (x.MOS[1] == mos[1]));

            scale.Add(root);
            scale.Last().Degree = 0;
            foreach (int step in selectedScale.Steps)
            {
                stepsTotal += step;
                scale.Add(Transpose(root, stepsTotal));
                scale.Last().Degree = stepsTotal;
            }

            return scale.ToArray();
        }

        //Create and store all MosScales.
        public static List<MosScale> GenerateMosScales()
        {
            List<MosScale> allScales = new List<MosScale>();

            for (int generator = 1; generator < 17; generator++)
            {
                List<int> scaleSteps = new List<int>();
                MosScale tempScale;
                int large, small;
                int remainder = 17 - generator;

                if (generator > remainder)
                {
                    large = generator;
                    small = remainder;
                }
                else
                {
                    large = remainder;
                    small = generator;
                }

                scaleSteps.Add(generator);
                scaleSteps.Add(remainder);

                tempScale = new MosScale(generator, new int[] { 1, 1 }, scaleSteps);

                while (!(large == 1 & small == 1))
                {
                    allScales.Add(tempScale);
                    //System.Diagnostics.Debug.WriteLine(tempScale);

                    tempScale = ScaleIterator(tempScale);
                    large = tempScale.Large;
                    small = tempScale.Small;
                }
            }

            return allScales;
        }

        //Create next scale in hierachy.
        private static MosScale ScaleIterator(MosScale scaleA)
        {
            List<int> scaleStepsA = scaleA.Steps;
            List<int> scaleStepsB = new List<int>();
            int large, small, l, s;

            large = scaleA.Large;
            small = scaleA.Small;

            for (int i = 0; i < scaleStepsA.Count; i++)
            {
                if (scaleStepsA[i] == large)
                {
                    if (scaleA.Generator > 8 ^ scaleA.MOS[0] > 1)
                    {
                        scaleStepsB.Add(large - small);
                        scaleStepsB.Add(small);
                    }
                    else
                    {
                        scaleStepsB.Add(small);
                        scaleStepsB.Add(large - small);
                    }
                }
                else
                {
                    scaleStepsB.Add(small);
                }
            }

            large = large - small;

            if (small > large)
            {
                (large, small) = (small, large);
            }

            l = scaleStepsB.Where(x => x == large).Count();
            s = scaleStepsB.Where(x => x == small).Count();

            return new MosScale(scaleA.Generator, new int[] { l, s }, scaleStepsB);
        }

        public static string IntervalName(int steps)
        {
            return _intervals[steps];
        }

        public static int IntervalStrength(string name)
        {
            int strength = 0;
            string[] strongIntervals = { "Unison", "Perfect 4th", "Perfect 5th", "Octave" };
            if (strongIntervals.Contains(name))
            {
                strength = 9;
            }

            return strength;
        }

        public static List<string> NoteIntervals(Note[] notes)
        {
            Note root = notes[0];
            int rootSteps = root.Degree;
            int intervalSteps = 0;
			List<string> intervalText = new List<string>();

            if (notes.Length > 1)
            {
                for (int i = 1; i < notes.Length; i++)
                {
                    intervalSteps = notes[i].Degree - rootSteps;
                    System.Diagnostics.Debug.WriteLine(IntervalName(intervalSteps));

					intervalText.Add(IntervalName(intervalSteps));
				}
            }
            return intervalText;
        }
    }
}

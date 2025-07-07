using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17ScaleGenerator
{
    class Note
    {
        string _name;
        int _octave;
        float _frequency;

        public Note(string name,  int octave, float frequency)
        {
            _name = name;
            _octave = octave;
            _frequency = frequency;
        }

        public string Name
        {
            get => _name;
            set => _name = value;
        }

        public int Octave
        {
            get => _octave;
            set => _octave = value;
        }

        public float Frequency
        {
            get => _frequency;
            set => _frequency = value;
        }

        public Note NoteDeepCopy()
        {
            Note other = new Note(this._name, this._octave, this._frequency);
            return other;
        }
    }
}

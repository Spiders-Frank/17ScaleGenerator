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
        int _degree;

        public Note(string name,  int octave, float frequency, int degree)
        {
            _name = name;
            _octave = octave;
            _frequency = frequency;
            _degree = degree;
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

        public int Degree
        {
            get => _degree;
            set => _degree = value;
        }

        public Note NoteDeepCopy()
        {
            Note other = new Note(this._name, this._octave, this._frequency, this._degree);
            return other;
        }
    }
}

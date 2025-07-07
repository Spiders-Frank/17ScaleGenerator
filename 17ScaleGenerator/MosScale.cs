using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17ScaleGenerator
{
    struct MosScale : IComparable<MosScale>
    {
        int _generator;
        int[] _MOS;
        List<int> _steps;

        public MosScale(int generator, int[] mos, List<int> steps)
        {
            _generator = generator;
            _MOS = mos;
            _steps = steps;
        }

        public int Generator
        {
            get { return _generator; }
        }
        public int[] MOS
        {
            get { return _MOS; }
        }
        public string MOSStr
        {
            get { return string.Join("+", _MOS); }
        }
        public int Large
        {
            get { return _steps.Max(); }
        }
        public int Small
        {
            get { return _steps.Min(); }
        }
        public List<int> Steps
        {
            get { return _steps; }
        }

        //I think this is for IComparable
        public int CompareTo(MosScale other)
        {
            //return _steps.Length.CompareTo(other.Steps.Length);
            return _steps.Count.CompareTo(other.Steps.Count);
        }

        public override string ToString()
        {
            string scalestr = "";
            scalestr += "MOS scale: " + Generator + " - " + string.Join("+", MOS) + " \n";
            scalestr += "Steps: " + string.Join(", ", Steps) + "---";

            return scalestr;
        }

    }
}

namespace _17ScaleGenerator
{
    public partial class Form1 : Form
    {
        Note[] scaleNotes;
        Note selectedRoot;
        int selectedGenerator;
        int[] selectedMOS;
        public Form1()
        {
            InitializeComponent();
            scaleNotes = MusicTheory.GetNotes();
            selectedRoot = scaleNotes[0];
            selectedGenerator = 1;
            selectedMOS = new int[] { 1, 15 };
        }

        private async void btnPlay_Click(object sender, EventArgs e)
        {
            await SoundPlayer.PlaySequenceAsync(scaleNotes);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            SoundPlayer.StopPlaying();
        }

        private void btnGenerateScales_Click(object sender, EventArgs e)
        {
            string[] strNotes;
            scaleNotes = MusicTheory.ScaleNotes(selectedRoot, selectedGenerator, selectedMOS);
            strNotes = scaleNotes.Select(x => x.Name + ' ' + x.Degree.ToString() + ' ' + MusicTheory.IntervalName(x.Degree)).ToArray();

            //Get all notes.
            //Get index of each selected note.
            //Subtract root
            lbxNotes.DataSource = strNotes;
        }

        private void lbxRoot_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedRoot = MusicTheory.GetNotes()[lbxRoot.SelectedIndex];
        }

        private void lbxGenerator_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedGenerator = lbxGenerator.SelectedIndex + 1;
            List<string> mosList = MusicTheory.GetMosClass(selectedGenerator);
            lbxMOS.DataSource = mosList;
        }

        private void lbxMOS_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] mosStr = lbxMOS.Text.Split("+");
            selectedMOS = Array.ConvertAll(mosStr, x => int.Parse(x));
        }

        private void lbxNotes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int[] selectedIndices = new int[lbxNotes.SelectedIndices.Count];
            Note[] selectedNotes;
            System.Diagnostics.Debug.WriteLine("Num notes selected = " + lbxNotes.SelectedIndices.Count.ToString());
            lbxNotes.SelectedIndices.CopyTo(selectedIndices, 0);
            System.Diagnostics.Debug.WriteLine("Indices selected = " + selectedIndices.ToString());
            selectedNotes = selectedIndices.Select(scaleNotes.ElementAt).ToArray();
            MusicTheory.NoteIntervals(selectedNotes);
        }
    }
}
namespace _17ScaleGenerator
{
    public partial class Form1 : Form
    {
        Note[] selectedNotes;
        Note selectedRoot;
        int selectedGenerator;
        int[] selectedMOS;
        public Form1()
        {
            InitializeComponent();
            selectedNotes = MusicTheory.GetNotes();
            selectedRoot = selectedNotes[0];
            selectedGenerator = 1;
            selectedMOS = new int[] { 1, 15};
        }

        private async void btnPlay_Click(object sender, EventArgs e)
        {
            await SoundPlayer.PlaySequenceAsync(selectedNotes);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            SoundPlayer.StopPlaying();
        }

        private void btnGenerateScales_Click(object sender, EventArgs e)
        {
            string[] strNotes;
            selectedNotes = MusicTheory.ScaleNotes(selectedRoot, selectedGenerator, selectedMOS);
            strNotes = selectedNotes.Select(x => x.Name + ' ' + x.Degree.ToString() + ' ' + MusicTheory.IntervalName(x.Degree)).ToArray();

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
    }
}
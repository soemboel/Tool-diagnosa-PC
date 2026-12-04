namespace ToolDiagnosaPC.Common
{
    public sealed class Finding
    {
        public Finding(string text, string tone)
        {
            Text = text;
            Tone = tone;
        }

        public string Text { get; }

        public string Tone { get; }
    }
}

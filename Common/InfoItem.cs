namespace ToolDiagnosaPC.Common
{
    public sealed class InfoItem
    {
        public InfoItem(string label, string value)
        {
            Label = label;
            Value = value;
        }

        public string Label { get; }

        public string Value { get; }
    }
}

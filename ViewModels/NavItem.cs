using System.Windows.Media;

namespace ToolDiagnosaPC.ViewModels
{
    public sealed class NavItem
    {
        public NavItem(string title, string subtitle, string iconData)
        {
            Title = title;
            Subtitle = subtitle;
            Icon = Geometry.Parse(iconData);
        }

        public string Title { get; }

        public string Subtitle { get; }

        public Geometry Icon { get; }
    }
}

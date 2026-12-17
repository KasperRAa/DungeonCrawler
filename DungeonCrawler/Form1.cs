namespace DungeonCrawler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            SetScreen(new Screens.RoomEditor(Application.Exit));
        }

        public void SetScreen(UserControl screen)
        {
            screenPanel.Controls.Clear();
            screen.Dock = DockStyle.Fill;
            screenPanel.Controls.Add(screen);
        }

    }
}

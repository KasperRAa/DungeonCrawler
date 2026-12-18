using DungeonCrawler.Screens;

namespace DungeonCrawler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            gameButton.Click += (_, _) =>
            {
                SetScreen(new Game());
            };
            roomEditorButton.Click += (_, _) =>
            {
                SetScreen(new RoomEditor());
            };
            helpButton.Click += (_, _) =>
            {

            };
            npcEditorButon.Click += (_, _) =>
            {
                SetScreen(new NPCEditor());
            };
        }

        public void SetScreen(UserControl screen)
        {
            screenPanel.Controls.Clear();
            screen.Dock = DockStyle.Fill;
            screenPanel.Controls.Add(screen);

            screen.Focus();
        }

    }
}

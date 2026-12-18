using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DungeonCrawler.Screens
{
    public partial class Help : UserControl
    {
        private FlowLayoutPanel _helpLayout;

        public Help()
        {
            InitializeComponent();

            _helpLayout = new();
            _helpLayout.FlowDirection = FlowDirection.LeftToRight;
            _helpLayout.WrapContents = false;
            _helpLayout.VerticalScroll.Maximum = 0;
            _helpLayout.AutoScroll = true;
            _helpLayout.VerticalScroll.Visible = false;

            #region Help
            var list = new HelpList("Help", Font);
            list.AddText("Greetings, Player!", false);
            list.AddText("You are currently on the Help page.");
            list.AddText("You change pages by pressing the buttons at the bottom.");
            list.AddText("Please be aware, that by pressing a button,", false);
            list.AddText("you create a new page and abandon the current page.");
            list.AddText("You can, and should, return here if you have any doubts.");
            _helpLayout.Controls.Add(list);
            #endregion

            #region Game
            list = new HelpList("Game", Font);
            list.AddText("So, you want to play?");
            list.AddText("First, press on the \"Play Game\"-Button.");
            list.AddText("This will open up the game.");
            list.AddText("Once the map has been made, you can play.");
            list.AddText("Many events are saved in the log on the right.");
            list.AddText("The log is the big black box,", false);
            list.AddText("which takes up most of the space on the right.");
            list.AddText("You move using [WASD].");
            list.AddText("Weapons are in boxes, which are on the floor.", false);
            list.AddText("If in doubt, remember that Weapons don't move.");
            list.AddText("When you stand on a weapon,", false);
            list.AddText("its stats are displayed in the log.");
            list.AddText("You can pick up weapons by pressing [SPACE] when on it.");
            list.AddText("You see your stats on the left block in the top right.");
            list.AddText("Your MaxHP are the green and red blocks.");
            list.AddText("Your HP is the green block.");
            list.AddText("Don't let ypur HP reach 0.");
            list.AddText("You can select an NPC by clicking on them.");
            list.AddText("The stats of the selected NPC are right of yours.");
            list.AddText("You attack an NPC by moving onto them.");
            list.AddText("NPCs attack in similar manner.");
            list.AddText("NPCs take turns after you.");
            list.AddText("You take your turn by moving or pressing [SPACE].");
            list.AddText("You and NPCs cannot pass through closed doors.");
            list.AddText("You, and only you, can open a door by moving onto it.", false);
            list.AddText("This takes a turn.");
            list.AddText("You can only see rooms which you have discovered.");
            list.AddText("You discover rooms by opening one of their doors.");
            list.AddText("The room you start in is already discovered.");
            list.AddText("You start on a Start-Tile.");
            list.AddText("The game ends when you step on an End-Tile.");
            list.AddText("The End-Tile is patterned like the Start-Tile,", false);
            list.AddText("but the colors are different.");
            list.AddText("Its colors from the inside out are:", false);
            list.AddText("\tYellow", false);
            list.AddText("\tOrange", false);
            list.AddText("\tCyan");
            list.AddText("You'll know it when you see it.");
            _helpLayout.Controls.Add(list);
            #endregion

            #region Room Editor
            list = new HelpList("Room Editor", Font);
            list.AddText("So, you want to make a Room?");
            list.AddText("Press the \"Editor for Room\"-button.");
            list.AddText("The map on the left is the Room you are making.");
            list.AddText("The \"Limit to 1\"-button decides whether or not", false);
            list.AddText("the room can be used more than once per map.");
            list.AddText("There are 2 sub-menus beneath the basic setting.");
            list.AddText("The left sub-menu sets the external doors of the Room.", false);
            list.AddText("This is done by clicking the black/green block,", false);
            list.AddText("which surrounds the gray block in the middle.");
            list.AddText("The right sub-menu can be 1 of 3 sub-menus,", false);
            list.AddText("selected via the buttons beneath the sub-menus.", false);
            list.AddText("You use the sub-menu by drawing on the map.");
            list.AddText("Draw Tiles", false);
            list.AddText("\tContains the 5 Tiles: Floor, Wall, Door, Start, End", false);
            list.AddText("\tThese 5 Tiles are listed from top to bottom on the left.", false);
            list.AddText("\tThe Tile on the right is the one you place.");
            list.AddText("Place NPCs", false);
            list.AddText("\tYou select an NPC from the list on the left.", false);
            list.AddText("\tThe right displays the NPC.", false);
            list.AddText("\tThe buttons underneath decide whether", false);
            list.AddText("\tyou are placing or removing NPC");
            list.AddText("Place Weapons", false);
            list.AddText("\tNext to the display are 2 buttons.", false);
            list.AddText("\tThese buttons decide whether you place or remove Weapons.", false);
            list.AddText("\tYou decide the damage and name of the Weapon beneath this.", false);
            list.AddText("\tAt the bottom is the Weapon's stats, if it is valid.");
            list.AddText("At the bottom of the right is the error-log.", false);
            list.AddText("You can create a Room when this log is empty.");
            _helpLayout.Controls.Add(list);
            #endregion

            #region NPC Editor
            list = new HelpList("NPC Editor", Font);
            list.AddText("So, you want to make an NPC?");
            list.AddText("Press the \"Editor for NPC\"-button.");
            list.AddText("On the left is a display of your NPC.");
            list.AddText("On the right are the controls.");
            list.AddText("At the bottom of the right is the error-log.", false);
            list.AddText("You can create an NPC when this log is empty.");
            list.AddText("You should try to use images that are 64*64 pixels.", false);
            list.AddText("This is because they will be displayed at these dimension.");
            _helpLayout.Controls.Add(list);
            #endregion

            this.Controls.Add(_helpLayout);

            this.Resize += (_, _) =>
            {
                _helpLayout.Location = new(0, 0);
                _helpLayout.Size = ClientSize;

                foreach (var control in _helpLayout.Controls)
                    ((Control)control).Size = new Size(Bounds.Width * 3 / 7, ClientSize.Height - SystemInformation.HorizontalScrollBarHeight);
            };
        }
    }
}

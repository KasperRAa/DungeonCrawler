namespace DungeonCrawler
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.screenPanel = new System.Windows.Forms.Panel();
            this.gameButton = new();
            this.npcEditorButon = new();
            this.roomEditorButton = new();
            this.helpButton = new();
            this.exitButton = new();
            this.SuspendLayout();
            // 
            // screenPanel
            // 
            this.screenPanel.Margin = new System.Windows.Forms.Padding(0);
            this.screenPanel.Name = "screenPanel";
            this.screenPanel.TabIndex = 0;
            //this.screenPanel.Dock = DockStyle.Fill;
            // 
            // gameButton
            // 
            this.gameButton.Margin = new System.Windows.Forms.Padding(0);
            this.gameButton.Name = "gameButton";
            this.gameButton.Text = "Play Game";
            // 
            // npcEditorButon
            // 
            this.npcEditorButon.Margin = new System.Windows.Forms.Padding(0);
            this.npcEditorButon.Name = "npcEditorButon";
            this.npcEditorButon.Text = "Editor for NPC";
            // 
            // roomEditorButton
            // 
            this.roomEditorButton.Margin = new System.Windows.Forms.Padding(0);
            this.roomEditorButton.Name = "roomEditorButton";
            this.roomEditorButton.Text = "Editor for Room";
            // 
            // helpButton
            // 
            this.helpButton.Margin = new System.Windows.Forms.Padding(0);
            this.helpButton.Name = "helpButton";
            this.helpButton.Text = "Help";
            // 
            // exitButton
            // 
            this.exitButton.Margin = new System.Windows.Forms.Padding(0);
            this.exitButton.Name = "exitButton";
            this.exitButton.Text = "Exit";
            this.exitButton.Click += (_, _) =>
            {
                Application.Exit();
            };
            // 
            // Form1
            // 
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.screenPanel);
            this.Controls.Add(this.gameButton);
            this.Controls.Add(this.npcEditorButon);
            this.Controls.Add(this.roomEditorButton);
            this.Controls.Add(this.helpButton);
            this.Controls.Add(this.exitButton);
            this.Name = "Form1";
            this.Text = "Dungeon Crawlers be Crawling";
            this.Resize += (_, _) =>
            {
                int buttonHeight = 50;

                this.screenPanel.Location = new System.Drawing.Point(0, 0);
                this.screenPanel.Size = new Size(Bounds.Width, Bounds.Height - buttonHeight);

                int buttonWidth = Bounds.Width / 5;

                int top = this.screenPanel.Bottom;
                Size size = new Size(buttonWidth, buttonHeight);

                this.gameButton.Location = new System.Drawing.Point(screenPanel.Left, top);
                this.gameButton.Size = size;

                this.roomEditorButton.Location = new System.Drawing.Point(gameButton.Right, top);
                this.roomEditorButton.Size = size;

                this.helpButton.Location = new System.Drawing.Point((Bounds.Width - buttonWidth) / 2, top);
                this.helpButton.Size = size;

                this.npcEditorButon.Location = new System.Drawing.Point(screenPanel.Right - buttonWidth * 2, top);
                this.npcEditorButon.Size = size;

                this.exitButton.Location = new System.Drawing.Point(npcEditorButon.Right, top);
                this.exitButton.Size = size;
            };
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel screenPanel;

        private NoFocusButton gameButton;
        private NoFocusButton npcEditorButon;
        private NoFocusButton roomEditorButton;
        private NoFocusButton helpButton;
        private NoFocusButton exitButton;

        private class NoFocusButton : Button
        {
            public NoFocusButton()
            {
                SetStyle(ControlStyles.Selectable, false);
                TabStop = false;
            }
        }
    }
}

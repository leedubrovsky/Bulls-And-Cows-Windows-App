using BullsAndCows;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BullsAndCows
{
    public class FormGameSettings : Form
    {
        private Button m_ButtonCounter;
        private Button m_ButtonStart;
        private int m_NumOfGuesses = 4;

        public FormGameSettings()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            InitControls();
        }

        private void InitializeComponent()
        {
            this.Text = "Bool Pgia";
            this.Size = new Size(300, 150);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitControls()
        {
            m_ButtonCounter = new Button();
            m_ButtonCounter.Text = string.Format("Number of chances: {0}", m_NumOfGuesses);
            m_ButtonCounter.Size = new Size(200, 30);
            m_ButtonCounter.Location = new Point(50, 30);
            m_ButtonCounter.Click += new EventHandler(m_ButtonCounter_Click);

            m_ButtonStart = new Button();
            m_ButtonStart.Text = "Start";
            m_ButtonStart.Size = new Size(80, 30);
            m_ButtonStart.Location = new Point(110, 70);
            m_ButtonStart.Click += new EventHandler(m_ButtonStart_Click);

            this.Controls.AddRange(new Control[] { m_ButtonCounter, m_ButtonStart });
        }

        private void m_ButtonCounter_Click(object sender, EventArgs e)
        {
            m_NumOfGuesses++;
            if (m_NumOfGuesses > 10)
            {
                m_NumOfGuesses = 4;
            }

            m_ButtonCounter.Text = string.Format("Number of chances: {0}", m_NumOfGuesses);
        }

        private void m_ButtonStart_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormMainGame mainGame = new FormMainGame(m_NumOfGuesses);

            mainGame.ShowDialog();
            this.Close();
        }
    }
}
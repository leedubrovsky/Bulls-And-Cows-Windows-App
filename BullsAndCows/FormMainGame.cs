using BullsAndCows;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BullsAndCows
{
    public class FormMainGame : Form
    {
        private GameLogic m_GameLogic;
        private GameEventsHandler m_EventsHandler;
        private Button[] m_SecretButtons;
        private Button[,] m_GuessButtons;
        private Button[] m_SubmitButtons;
        private Button[,] m_ResultButtons;
        private List<eGuessOption> m_ComputerSequence;
        private List<eGuessOption>[] m_UserGuesses;
        private int m_MaxGuesses;
        private int m_CurrentGuess;

        public event Action<eGameStatus, int> GameEnded
        {
            add { m_EventsHandler.GameEnded += value; }
            remove { m_EventsHandler.GameEnded -= value; }
        }

        public event Action<List<eGuessOption>, List<eGuessUnitState>, int> GuessSubmitted
        {
            add { m_EventsHandler.GuessSubmitted += value; }
            remove { m_EventsHandler.GuessSubmitted -= value; }
        }

        public FormMainGame(int i_MaxGuesses)
        {
            m_MaxGuesses = i_MaxGuesses;
            m_GameLogic = new GameLogic();
            m_EventsHandler = new GameEventsHandler();
            m_ComputerSequence = m_GameLogic.GenerateComputerInput();
            m_UserGuesses = new List<eGuessOption>[m_MaxGuesses];
            m_CurrentGuess = 0;

            for (int i = 0; i < m_MaxGuesses; i++)
            {
                m_UserGuesses[i] = new List<eGuessOption>();
            }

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
            this.Size = new Size(350, 50 + (m_MaxGuesses + 1) * 45);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void InitControls()
        {
            m_SecretButtons = new Button[4];
            for (int i = 0; i < 4; i++)
            {
                m_SecretButtons[i] = new Button();
                m_SecretButtons[i].Size = new Size(40, 40);
                m_SecretButtons[i].Location = new Point(10 + i * 45, 10);
                m_SecretButtons[i].BackColor = Color.Black;
                m_SecretButtons[i].Enabled = false;
                this.Controls.Add(m_SecretButtons[i]);
            }

            m_GuessButtons = new Button[m_MaxGuesses, 4];
            m_SubmitButtons = new Button[m_MaxGuesses];
            m_ResultButtons = new Button[m_MaxGuesses, 4];

            for (int row = 0; row < m_MaxGuesses; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    m_GuessButtons[row, col] = new Button();
                    m_GuessButtons[row, col].Size = new Size(40, 40);
                    m_GuessButtons[row, col].Location = new Point(10 + col * 45, 60 + row * 45);
                    m_GuessButtons[row, col].BackColor = Color.LightGray;
                    m_GuessButtons[row, col].Tag = new Point(row, col);
                    m_GuessButtons[row, col].Click += new EventHandler(guessButton_Click);
                    m_GuessButtons[row, col].Enabled = (row == 0);
                    this.Controls.Add(m_GuessButtons[row, col]);
                }

                m_SubmitButtons[row] = new Button();
                m_SubmitButtons[row].Size = new Size(30, 40);
                m_SubmitButtons[row].Location = new Point(200, 60 + row * 45);
                m_SubmitButtons[row].Text = "→";
                m_SubmitButtons[row].Tag = row;
                m_SubmitButtons[row].Click += new EventHandler(submitButton_Click);
                m_SubmitButtons[row].Enabled = false;
                this.Controls.Add(m_SubmitButtons[row]);

                for (int col = 0; col < 4; col++)
                {
                    m_ResultButtons[row, col] = new Button();
                    m_ResultButtons[row, col].Size = new Size(15, 15);
                    m_ResultButtons[row, col].Location = new Point(240 + (col % 2) * 20, 65 + row * 45 + (col / 2) * 20);
                    m_ResultButtons[row, col].BackColor = Color.LightGray;
                    m_ResultButtons[row, col].Enabled = false;
                    this.Controls.Add(m_ResultButtons[row, col]);
                }
            }
        }

        private void guessButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            Point position = (Point)clickedButton.Tag;
            int row = position.X;
            int col = position.Y;

            List<eGuessOption> usedColorsList = new List<eGuessOption>();
            for (int i = 0; i < 4; i++)
            {
                if (i != col && m_UserGuesses[row].Count > i)
                {
                    usedColorsList.Add(m_UserGuesses[row][i]);
                }
            }
            eGuessOption[] usedColors = usedColorsList.ToArray();

            FormColorPicker colorPicker = new FormColorPicker(usedColors);
            if (colorPicker.ShowDialog() == DialogResult.OK)
            {
                eGuessOption selectedColor = colorPicker.SelectedColor;
                clickedButton.BackColor = ColorManager.GetSystemColor(selectedColor);

                while (m_UserGuesses[row].Count <= col)
                {
                    m_UserGuesses[row].Add(eGuessOption.Purple);
                }
                m_UserGuesses[row][col] = selectedColor;

                int coloredButtons = 0;
                for (int i = 0; i < 4; i++)
                {
                    if (m_GuessButtons[row, i].BackColor != Color.LightGray)
                    {
                        coloredButtons++;
                    }
                }

                // Enable submit button only if all 4 buttons are colored and no duplicates
                if (coloredButtons == 4 && m_UserGuesses[row].Count == 4 && m_GameLogic.IsSemanticallyValidGuess(m_UserGuesses[row]))
                {
                    m_SubmitButtons[row].Enabled = true;
                }
                else
                {
                    m_SubmitButtons[row].Enabled = false;
                }
            }
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            Button submitButton = sender as Button;
            int row = (int)submitButton.Tag;

            // Process the guess
            List<eGuessUnitState> feedback = m_GameLogic.ProcessUserGuess(m_UserGuesses[row], m_ComputerSequence);

            // Trigger custom event using the separated events handler
            m_EventsHandler.TriggerGuessSubmitted(m_UserGuesses[row], feedback, row + 1);

            // Display feedback (Bulls first, then Cows)
            int feedbackIndex = 0;
            // Bulls first
            foreach (eGuessUnitState state in feedback)
            {
                if (state == eGuessUnitState.Bull && feedbackIndex < 4)
                {
                    m_ResultButtons[row, feedbackIndex].BackColor = Color.Black;
                    feedbackIndex++;
                }
            }
            // Cows second
            foreach (eGuessUnitState state in feedback)
            {
                if (state == eGuessUnitState.Cow && feedbackIndex < 4)
                {
                    m_ResultButtons[row, feedbackIndex].BackColor = Color.Yellow;
                    feedbackIndex++;
                }
            }

            // Disable current row and submit button
            for (int col = 0; col < 4; col++)
            {
                m_GuessButtons[row, col].Enabled = false;
            }
            submitButton.Enabled = false;

            m_CurrentGuess++;

            // Check game status
            eGameStatus gameStatus = m_GameLogic.CheckIfWonOrLost(feedback, m_CurrentGuess, m_MaxGuesses);

            if (gameStatus == eGameStatus.Win || gameStatus == eGameStatus.Loss)
            {
                // Trigger game ended event using the separated events handler
                m_EventsHandler.TriggerGameEnded(gameStatus, m_CurrentGuess);
                endGame(gameStatus);
            }
            else
            {
                // Enable next row
                if (m_CurrentGuess < m_MaxGuesses)
                {
                    for (int col = 0; col < 4; col++)
                    {
                        m_GuessButtons[m_CurrentGuess, col].Enabled = true;
                    }
                }
            }
        }

        private void endGame(eGameStatus i_GameStatus)
        {
            // Reveal the secret sequence
            for (int i = 0; i < 4; i++)
            {
                m_SecretButtons[i].BackColor = ColorManager.GetSystemColor(m_ComputerSequence[i]);
            }

            // Disable all remaining buttons
            for (int row = 0; row < m_MaxGuesses; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    m_GuessButtons[row, col].Enabled = false;
                }
                m_SubmitButtons[row].Enabled = false;
            }

            // Show result message
            string message;
            if (i_GameStatus == eGameStatus.Win)
            {
                message = string.Format("You guessed after {0} steps!", m_CurrentGuess);
            }
            else
            {
                message = string.Format("You reached {0} guesses, which is the max you are allowed. You lost.", m_MaxGuesses);
            }

            MessageBox.Show(message, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
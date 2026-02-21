using BullsAndCows;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BullsAndCows
{
    public class FormColorPicker : Form
    {
        private Button[] m_ColorButtons;
        private eGuessOption m_SelectedColor;
        private eGuessOption[] m_UsedColors;

        public eGuessOption SelectedColor
        {
            get { return m_SelectedColor; }
        }

        public FormColorPicker(eGuessOption[] i_UsedColors)
        {
            m_UsedColors = i_UsedColors;
            InitializeComponent();
            InitControls();
        }

        private void InitializeComponent()
        {
            this.Text = "Pick A Color:";
            this.Size = new Size(220, 130);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void InitControls()
        {
            eGuessOption[] allColors = ColorManager.GetAllColors();
            m_ColorButtons = new Button[allColors.Length];

            for (int i = 0; i < allColors.Length; i++)
            {
                m_ColorButtons[i] = new Button();
                m_ColorButtons[i].Size = new Size(40, 40);
                m_ColorButtons[i].Location = new Point((i % 4) * 45 + 10, (i / 4) * 45 + 10);
                m_ColorButtons[i].BackColor = ColorManager.GetSystemColor(allColors[i]);
                m_ColorButtons[i].Tag = allColors[i];
                m_ColorButtons[i].Click += new EventHandler(colorButton_Click);

                // Disable if color is already used
                foreach (eGuessOption usedColor in m_UsedColors)
                {
                    if (allColors[i] == usedColor)
                    {
                        m_ColorButtons[i].Enabled = false;
                        //message = string.Format("Invalid input! Your input must consist of unique colors.");
                        //MessageBox.Show(message, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    }
                }

                this.Controls.Add(m_ColorButtons[i]);
            }
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            m_SelectedColor = (eGuessOption)clickedButton.Tag;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
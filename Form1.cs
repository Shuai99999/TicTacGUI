using BoardLogic;

namespace TicTacGUI
{
    public partial class form_ticTacGUI : Form
    {
        Board game = new Board();
        Button[] buttons = new Button[9];
        Random rand = new Random();
        public form_ticTacGUI()
        {
            InitializeComponent();
            game = new Board();

            buttons[0] = button1;
            buttons[1] = button2;
            buttons[2] = button3;
            buttons[3] = button4;
            buttons[4] = button5;
            buttons[5] = button6;
            buttons[6] = button7;
            buttons[7] = button8;
            buttons[8] = button9;

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Click += handleButtonClick;
                buttons[i].Tag = i;
            }
        }

        private void handleButtonClick(object? sender, EventArgs e)
        {
            Button clickedButton = (Button) sender;
            int gameSquareNumber = (int)clickedButton.Tag;
            game.Grid[gameSquareNumber] = 1;
            updateBoard();

            if (game.isBoardFull() == true)
            {
                MessageBox.Show("It's a tie!");
                disableAllButtons();
            }
            else if (game.checkForWinner() == 1)
            {
                MessageBox.Show("Play human wins!");
                disableAllButtons();
            }
            else
            {
                computerChoose();
            }

        }

        private void disableAllButtons()
        {
            foreach (var btn in buttons)
            {
                btn.Enabled = false;
            }
        }

        private void computerChoose()
        {
            int computerTurn = rand.Next(0, 9);
            while (computerTurn == -1 || game.Grid[computerTurn] != 0)
            {
                computerTurn = rand.Next(0, 9);
                Console.WriteLine("Computer chose: " + computerTurn);
            }
            game.Grid[computerTurn] = 2;
            updateBoard();

            if (game.isBoardFull() == true)
            {
                MessageBox.Show("It's a tie!");
                disableAllButtons();
            }
            else if (game.checkForWinner() == 2)
            {
                MessageBox.Show("Play computer wins!");
                disableAllButtons();
            }
        }

        private void form_ticTacGUI_Load(object sender, EventArgs e)
        {
            updateBoard();
        }

        private void updateBoard()
        {
            for (int i = 0; i < game.Grid.Length; i++)
            {
                if (game.Grid[i] == 0)
                {
                    buttons[i].Text = "";
                    buttons[i].Enabled = true;
                    buttons[i].ForeColor = Color.Black;
                }
                if (game.Grid[i] == 1)
                {
                    buttons[i].Text = "X";
                    buttons[i].Enabled = false;
                    buttons[i].ForeColor = Color.Red;
                }
                if (game.Grid[i] == 2)
                {
                    buttons[i].Text = "O";
                    buttons[i].Enabled = false;
                    buttons[i].ForeColor = Color.Green;
                }
            }
        }

        private void btn_newGame_Click(object sender, EventArgs e)
        {
            game = new Board();
            enableAllButtons();
        }

        private void enableAllButtons()
        {
            foreach (var btn in buttons)
            {
                btn.Enabled = true;
            }
            updateBoard();
        }
    }
}

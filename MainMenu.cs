using System;
using System.Drawing;
using System.Windows.Forms;

namespace Juhendid
{
    public partial class MainMenu : Form
    {
        Button pictureViewerBtn;
        Button mathQuizBtn;
        Button matchingGameBtn;
        Label titleLabel;

        public MainMenu()
        {
            InitializeComponent();
            
            this.Text = "Peamenüü";
            this.Width = 400;
            this.Height = 400;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            titleLabel = new Label();
            titleLabel.Text = "Valige rakendus";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.White;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(80, 50);
            Controls.Add(titleLabel);

            pictureViewerBtn = new Button();
            pictureViewerBtn.Text = "Pildivaatur";
            pictureViewerBtn.Size = new Size(200, 60);
            pictureViewerBtn.Location = new Point(100, 100);
            pictureViewerBtn.BackColor = Color.FromArgb(0, 122, 204);
            pictureViewerBtn.ForeColor = Color.White;
            pictureViewerBtn.FlatStyle = FlatStyle.Flat;
            pictureViewerBtn.FlatAppearance.BorderSize = 0;
            pictureViewerBtn.Font = new Font("Arial", 12, FontStyle.Bold);
            pictureViewerBtn.Click += PictureViewerBtn_Click;
            Controls.Add(pictureViewerBtn);

            mathQuizBtn = new Button();
            mathQuizBtn.Text = "Matemaatika viktoriin";
            mathQuizBtn.Size = new Size(200, 60);
            mathQuizBtn.Location = new Point(100, 170);
            mathQuizBtn.BackColor = Color.FromArgb(106, 153, 85);
            mathQuizBtn.ForeColor = Color.White;
            mathQuizBtn.FlatStyle = FlatStyle.Flat;
            mathQuizBtn.FlatAppearance.BorderSize = 0;
            mathQuizBtn.Font = new Font("Arial", 12, FontStyle.Bold);
            mathQuizBtn.Click += MathQuizBtn_Click;
            Controls.Add(mathQuizBtn);

            matchingGameBtn = new Button();
            matchingGameBtn.Text = "Sobivusmäng";
            matchingGameBtn.Size = new Size(200, 60);
            matchingGameBtn.Location = new Point(100, 240);
            matchingGameBtn.BackColor = Color.FromArgb(204, 78, 92);
            matchingGameBtn.ForeColor = Color.White;
            matchingGameBtn.FlatStyle = FlatStyle.Flat;
            matchingGameBtn.FlatAppearance.BorderSize = 0;
            matchingGameBtn.Font = new Font("Arial", 12, FontStyle.Bold);
            matchingGameBtn.Click += MatchingGameBtn_Click;
            Controls.Add(matchingGameBtn);
        }

        private void PictureViewerBtn_Click(object sender, EventArgs e)
        {
            Form1 pictureViewer = new Form1();
            this.Hide();
            pictureViewer.ShowDialog();
            this.Show();
        }

        private void MathQuizBtn_Click(object sender, EventArgs e)
        {
            MathQuiz mathQuiz = new MathQuiz();
            this.Hide();
            mathQuiz.ShowDialog();
            this.Show();
        }

        private void MatchingGameBtn_Click(object sender, EventArgs e)
        {
            MatchingGame matchingGame = new MatchingGame();
            this.Hide();
            matchingGame.ShowDialog();
            this.Show();
        }
    }
}
namespace MathQuize
{
    public partial class Form1 : Form
    {
        private bool sumCorrect = false;
        private bool differenceCorrect = false;
        private bool productCorrect = false;
        private bool quotientCorrect = false;

        private Color originalTimeLabelBackColor;

        Random randomizer = new Random();


        int addend1;
        int addend2;


        int minuend;
        int subtrahend;


        int multiplicand;
        int multiplier;


        int dividend;
        int divisor;

        int timeLeft;

        private bool CheckTheAnswer()
        {
            if ((addend1 + addend2 == soma.Value)
                && (minuend - subtrahend == diferença.Value)
                && (multiplicand * multiplier == produto.Value)
                && (dividend / divisor == quociente.Value))
                return true;
            else
                return false;
        }

        public void StartTheQuiz()
        {
            // Fill in the addition problem.
            // Generate two random numbers to add.
            // Store the values in the variables 'addend1' and 'addend2'.
            addend1 = randomizer.Next(51);
            addend2 = randomizer.Next(51);

            // Convert the two randomly generated numbers
            // into strings so that they can be displayed
            // in the label controls.
            plusLeftLabel.Text = addend1.ToString();
            plusRightLabel.Text = addend2.ToString();

            // 'sum' is the name of the NumericUpDown control.
            // This step makes sure its value is zero before
            // adding any values to it.
            soma.Value = 0;

            // Fill in the subtraction problem.
            minuend = randomizer.Next(1, 101);
            subtrahend = randomizer.Next(1, minuend);
            minusLeftLabel.Text = minuend.ToString();
            minusRightLabel.Text = subtrahend.ToString();
            diferença.Value = 0;

            // Fill in the multiplication problem.
            multiplicand = randomizer.Next(2, 11);
            multiplier = randomizer.Next(2, 11);
            timesLeftLabel.Text = multiplicand.ToString();
            timesRightLabel.Text = multiplier.ToString();
            produto.Value = 0;

            // Fill in the division problem.
            divisor = randomizer.Next(2, 11);
            int temporaryQuotient = randomizer.Next(2, 11);
            dividend = divisor * temporaryQuotient;
            dividedLeftLabel.Text = dividend.ToString();
            dividedRightLabel.Text = divisor.ToString();
            quociente.Value = 0;

            timeLeft = 30;
            timeLabel.Text = "30 seconds";
            timeLabel.BackColor = originalTimeLabelBackColor;
            timer1.Start();
            sumCorrect = differenceCorrect = productCorrect = quotientCorrect = false;
        }


        public Form1()
        {
            InitializeComponent();
            soma.ValueChanged += soma_ValueChanged;
            diferença.ValueChanged += diferença_ValueChanged;
            produto.ValueChanged += produto_ValueChanged;
            quociente.ValueChanged += quociente_ValueChanged;
            originalTimeLabelBackColor = timeLabel.BackColor;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void startButton_Click(object sender, EventArgs e)
        {
            StartTheQuiz();
            startButton.Enabled = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (CheckTheAnswer())
            {
                timer1.Stop();
                // restaura a cor original porque o teste terminou com sucesso
                timeLabel.BackColor = originalTimeLabelBackColor;
                MessageBox.Show("You got all the answers right!", "Congratulations!");
                startButton.Enabled = true;
            }
            else if (timeLeft > 0)
            {
                timeLeft = timeLeft - 1;
                timeLabel.Text = timeLeft + " seconds";

                // AQUI: deixa vermelho quando restarem 5 segundos ou menos
                if (timeLeft <= 5)
                    timeLabel.BackColor = Color.Red;
                else
                    timeLabel.BackColor = originalTimeLabelBackColor;
            }
            else
            {
                // fim do tempo: para o timer, mostra as respostas e restaura cor
                timer1.Stop();
                timeLabel.Text = "Time's up!";
                timeLabel.BackColor = originalTimeLabelBackColor;
                MessageBox.Show("You didn't finish in time.", "Sorry!");
                soma.Value = addend1 + addend2;
                diferença.Value = minuend - subtrahend;
                produto.Value = multiplicand * multiplier;
                quociente.Value = dividend / divisor;
                startButton.Enabled = true;
            }
        }

        private void answer_Enter(object sender, EventArgs e)
        {
            NumericUpDown answerBox = sender as NumericUpDown;

            if (answerBox != null)
            {
                int lengthOfAnswer = answerBox.Value.ToString().Length;
                answerBox.Select(0, lengthOfAnswer);
            }
        }

        private void soma_ValueChanged(object sender, EventArgs e)
        {
            // só tocar som se o quiz estiver rodando
            if (!timer1.Enabled) return;

            // verifica a resposta correta
            if (soma.Value == addend1 + addend2)
            {
                if (!sumCorrect)
                {
                    sumCorrect = true;
                    System.Media.SystemSounds.Beep.Play(); // som embutido
                                                           // ou usar SoundPlayer para .wav: 
                                                           // var player = new System.Media.SoundPlayer(@"C:\path\to\correct.wav"); player.Play();
                }
            }
            else
            {
                sumCorrect = false;
            }
        }

        private void diferença_ValueChanged(object sender, EventArgs e)
        {
            if (!timer1.Enabled) return;

            if (diferença.Value == minuend - subtrahend)
            {
                if (!differenceCorrect) { differenceCorrect = true; System.Media.SystemSounds.Beep.Play(); }
            }
            else differenceCorrect = false;
        }

        private void produto_ValueChanged(object sender, EventArgs e)
        {
            if (!timer1.Enabled) return;

            if (produto.Value == multiplicand * multiplier)
            {
                if (!productCorrect) { productCorrect = true; System.Media.SystemSounds.Beep.Play(); }
            }
            else productCorrect = false;
        }

        private void quociente_ValueChanged(object sender, EventArgs e)
        {
            if (!timer1.Enabled) return;

            if (quociente.Value == dividend / divisor)
            {
                if (!quotientCorrect) { quotientCorrect = true; System.Media.SystemSounds.Beep.Play(); }
            }
            else quotientCorrect = false;
        }
    }
}

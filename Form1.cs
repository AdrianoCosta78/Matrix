using System;
using System.Drawing;
using System.Windows.Forms;

namespace MatrixEffect
{
    public partial class Form1 : Form
    {
        private readonly Random random = new Random();
        private readonly System.Windows.Forms.Timer timer;
        
        // Caracteres utilizados (Katakana e alguns símbolos)
        private readonly string chars = "アイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワヲン0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ!@#$%^&*()_+-=[]{}|;:,.<>?";
        
        private class Column
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Length { get; set; }
            public int Speed { get; set; }
            public char[] Characters { get; set; } = Array.Empty<char>();
        }
        
        private class FallingLetter
        {
            public char Letter { get; set; }
            public float X { get; set; }
            public float Y { get; set; }
            public float Opacity { get; set; } = 0f; // Opacidade de 0 a 1
            public float FadeSpeed { get; set; } = 0.02f; // Velocidade do fade-in
            public int Delay { get; set; } = 0; // Delay em frames antes de começar a aparecer
            public int CurrentDelay { get; set; } = 0;
        }
        
        private Column[] columns = Array.Empty<Column>();
        private FallingLetter[] fallingLetters = Array.Empty<FallingLetter>();
        private FallingLetter[] fallingLetters2 = Array.Empty<FallingLetter>(); // Segundo texto "Faltam 6 dia"
        private Font font = null!; // Inicializado em InitializeMatrix()
        private int charWidth;
        private int charHeight;
        private DateTime startTime;
        private DateTime textStartTime;
        private bool showText = false;
        private bool textInitialized = false;
        private bool transitionStarted = false;
        private const int EFFECT_DURATION_SECONDS = 10;
        private const double TRANSITION_START_SECONDS = 8.5; // Começar transição aos 8.5 segundos
        
        public Form1()
        {
            InitializeComponent();
            
            // Configuração da janela
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            
            // Definir tamanho como 1/4 da tela (metade da largura e metade da altura)
            Screen? primaryScreen = Screen.PrimaryScreen;
            Rectangle screenBounds = primaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1080);
            int windowWidth = screenBounds.Width / 2;
            int windowHeight = screenBounds.Height / 2;
            this.ClientSize = new Size(windowWidth, windowHeight);
            
            // Centralizar a janela na tela
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(
                screenBounds.X + (screenBounds.Width - windowWidth) / 2,
                screenBounds.Y + (screenBounds.Height - windowHeight) / 2
            );
            
            // Eventos
            this.KeyDown += Form1_KeyDown;
            this.Paint += Form1_Paint;
            this.Resize += Form1_Resize;
            
            // Timer para atualizar a animação
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 30; // ~33 FPS
            timer.Tick += Timer_Tick;
            
            // Registrar tempo de início
            startTime = DateTime.Now;
            
            InitializeMatrix();
            timer.Start();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(600, 400);
            this.Name = "Form1";
            this.Text = "Matrix Effect";
            this.ResumeLayout(false);
        }
        
        private void InitializeMatrix()
        {
            // Criar fonte monoespaçada para todas as letras
            font = new Font("Courier New", 16, FontStyle.Bold);
            
            // Calcular dimensões dos caracteres
            using (Graphics g = this.CreateGraphics())
            {
                SizeF charSize = g.MeasureString("M", font);
                charWidth = (int)charSize.Width;
                charHeight = (int)charSize.Height;
            }
            
            // Criar colunas
            int numColumns = this.ClientSize.Width / charWidth;
            columns = new Column[numColumns];
            
            for (int i = 0; i < numColumns; i++)
            {
                columns[i] = new Column
                {
                    X = i * charWidth,
                    Y = random.Next(-500, 0), // Começar fora da tela
                    Length = random.Next(10, 30),
                    Speed = random.Next(2, 8),
                    Characters = new char[30]
                };
                
                // Preencher com caracteres aleatórios
                for (int j = 0; j < columns[i].Characters.Length; j++)
                {
                    columns[i].Characters[j] = chars[random.Next(chars.Length)];
                }
            }
        }
        
        private void InitializeFallingText()
        {
            if (textInitialized) return;
            textInitialized = true;
            
            string text1 = "SOMOS TRI";
            string text2 = "Faltam 6 dia";
            
            fallingLetters = new FallingLetter[text1.Length];
            fallingLetters2 = new FallingLetter[text2.Length];
            
            using (Graphics g = this.CreateGraphics())
            {
                // Calcular posições para o primeiro texto "SOMOS TRI"
                SizeF fullTextSize1 = g.MeasureString(text1, font);
                float startX1 = (this.ClientSize.Width - fullTextSize1.Width) / 2;
                float centerY1 = (this.ClientSize.Height - charHeight * 2) / 2; // Um pouco acima do centro
                
                // Calcular posição X de cada letra do primeiro texto
                float currentX = startX1;
                for (int i = 0; i < text1.Length; i++)
                {
                    char letter = text1[i];
                    SizeF letterSize = g.MeasureString(letter.ToString(), font);
                    
                    fallingLetters[i] = new FallingLetter
                    {
                        Letter = letter,
                        X = currentX,
                        Y = centerY1,
                        Opacity = 0f,
                        FadeSpeed = 0.015f + (i * 0.002f),
                        Delay = i * 5,
                        CurrentDelay = 0
                    };
                    
                    currentX += letterSize.Width;
                }
                
                // Calcular posições para o segundo texto "Faltam 6 dia"
                SizeF fullTextSize2 = g.MeasureString(text2, font);
                float startX2 = (this.ClientSize.Width - fullTextSize2.Width) / 2;
                float centerY2 = centerY1 + charHeight * 1.5f; // Abaixo do primeiro texto
                
                // Calcular posição X de cada letra do segundo texto
                currentX = startX2;
                for (int i = 0; i < text2.Length; i++)
                {
                    char letter = text2[i];
                    SizeF letterSize = g.MeasureString(letter.ToString(), font);
                    
                    // Delay maior para começar depois que "SOMOS TRI" já apareceu
                    fallingLetters2[i] = new FallingLetter
                    {
                        Letter = letter,
                        X = currentX,
                        Y = centerY2,
                        Opacity = 0f,
                        FadeSpeed = 0.015f + (i * 0.002f),
                        Delay = text1.Length * 5 + 20 + (i * 5), // Começar depois do primeiro texto + delay adicional
                        CurrentDelay = 0
                    };
                    
                    currentX += letterSize.Width;
                }
            }
        }
        
        private void UpdateFallingLetters()
        {
            // Atualizar primeiro texto "SOMOS TRI"
            foreach (var letter in fallingLetters)
            {
                // Aumentar delay se necessário
                if (letter.CurrentDelay < letter.Delay)
                {
                    letter.CurrentDelay++;
                    continue;
                }
                
                // Aumentar opacidade gradualmente
                if (letter.Opacity < 1.0f)
                {
                    letter.Opacity += letter.FadeSpeed;
                    if (letter.Opacity > 1.0f)
                    {
                        letter.Opacity = 1.0f;
                    }
                }
            }
            
            // Atualizar segundo texto "Faltam 6 dia"
            foreach (var letter in fallingLetters2)
            {
                // Aumentar delay se necessário
                if (letter.CurrentDelay < letter.Delay)
                {
                    letter.CurrentDelay++;
                    continue;
                }
                
                // Aumentar opacidade gradualmente
                if (letter.Opacity < 1.0f)
                {
                    letter.Opacity += letter.FadeSpeed;
                    if (letter.Opacity > 1.0f)
                    {
                        letter.Opacity = 1.0f;
                    }
                }
            }
        }
        
        private void Timer_Tick(object? sender, EventArgs e)
        {
            TimeSpan elapsed = DateTime.Now - startTime;
            double elapsedSeconds = elapsed.TotalSeconds;
            
            // Iniciar transição quando chegar no momento certo
            if (elapsedSeconds >= TRANSITION_START_SECONDS && !transitionStarted)
            {
                transitionStarted = true;
                showText = true;
                textStartTime = DateTime.Now;
                InitializeFallingText();
            }
            
            // Atualizar colunas - sempre continuam caindo, mas param de resetar durante transição
            for (int i = 0; i < columns.Length; i++)
            {
                // Durante a transição, reduzir velocidade gradualmente
                float currentSpeed = columns[i].Speed;
                if (transitionStarted && elapsedSeconds < EFFECT_DURATION_SECONDS)
                {
                    // Reduzir velocidade gradualmente durante transição
                    double transitionProgress = (elapsedSeconds - TRANSITION_START_SECONDS) / 
                                               (EFFECT_DURATION_SECONDS - TRANSITION_START_SECONDS);
                    currentSpeed = columns[i].Speed * (float)(1.0 - transitionProgress * 0.7f);
                }
                
                columns[i].Y += (int)currentSpeed;
                
                // Durante transição, não resetar colunas - deixar sair naturalmente
                if (!transitionStarted && columns[i].Y > this.ClientSize.Height)
                {
                    columns[i].Y = random.Next(-200, 0);
                    columns[i].Speed = random.Next(2, 8);
                    columns[i].Length = random.Next(10, 30);
                    
                    // Gerar novos caracteres
                    for (int j = 0; j < columns[i].Characters.Length; j++)
                    {
                        columns[i].Characters[j] = chars[random.Next(chars.Length)];
                    }
                }
                
                // Mudar caracteres ocasionalmente para efeito de mudança
                if (random.Next(100) < 5)
                {
                    int charIndex = random.Next(columns[i].Length);
                    if (charIndex < columns[i].Characters.Length)
                    {
                        columns[i].Characters[charIndex] = chars[random.Next(chars.Length)];
                    }
                }
            }
            
            // Atualizar texto se já iniciado
            if (showText)
            {
                UpdateFallingLetters();
            }
            
            this.Invalidate(); // Redesenhar
        }
        
        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.Black);
            
            // Desenhar colunas caindo (sempre desenhar se houver colunas visíveis)
            foreach (var column in columns)
            {
                int visibleLength = Math.Min(column.Length, (this.ClientSize.Height - column.Y) / charHeight + 1);
                
                for (int i = 0; i < visibleLength && i < column.Characters.Length; i++)
                {
                    int y = column.Y + (i * charHeight);
                    
                    if (y >= -charHeight && y < this.ClientSize.Height)
                    {
                        // Durante transição, reduzir brilho gradualmente das colunas
                        float opacityMultiplier = 1.0f;
                        if (transitionStarted)
                        {
                            TimeSpan elapsed = DateTime.Now - startTime;
                            double elapsedSeconds = elapsed.TotalSeconds;
                            if (elapsedSeconds >= TRANSITION_START_SECONDS)
                            {
                                double transitionProgress = Math.Min(1.0, 
                                    (elapsedSeconds - TRANSITION_START_SECONDS) / 
                                    (EFFECT_DURATION_SECONDS - TRANSITION_START_SECONDS));
                                opacityMultiplier = (float)(1.0 - transitionProgress * 0.8); // Diminuir até 20% do brilho
                            }
                        }
                        
                        // Cor do caractere - mais brilhante no topo, mais escuro embaixo
                        float brightness;
                        if (i == 0)
                        {
                            // Primeiro caractere (cabeça) - branco/verde claro
                            brightness = 1.0f;
                        }
                        else if (i < 3)
                        {
                            // Próximos caracteres - verde médio
                            brightness = 0.6f + (0.4f * (1 - (float)i / 3));
                        }
                        else
                        {
                            // Resto - verde escuro com fade
                            brightness = 0.2f + (0.4f * (1 - (float)Math.Min(i, column.Length) / column.Length));
                        }
                        
                        brightness *= opacityMultiplier;
                        
                        // Criar cor verde com brilho variável
                        int greenValue = (int)(255 * brightness);
                        Color charColor = Color.FromArgb(0, greenValue, 0);
                        
                        using (SolidBrush brush = new SolidBrush(charColor))
                        {
                            g.DrawString(
                                column.Characters[i].ToString(),
                                font,
                                brush,
                                column.X,
                                y
                            );
                        }
                    }
                }
            }
            
            // Desenhar texto "SOMOS TRI" se já iniciado (pode aparecer junto com as colunas)
            if (showText)
            {
                DrawFallingText(g);
            }
        }
        
        private void DrawFallingText(Graphics g)
        {
            // Desenhar primeiro texto "SOMOS TRI"
            if (fallingLetters.Length > 0)
            {
                foreach (var letter in fallingLetters)
                {
                    // Desenhar a letra principal com opacidade aplicada
                    if (letter.Opacity > 0)
                    {
                        // Aplicar opacidade à cor verde
                        int greenValue = (int)(255 * letter.Opacity);
                        Color letterColor = Color.FromArgb(0, greenValue, 0);
                        
                        using (SolidBrush brush = new SolidBrush(letterColor))
                        {
                            g.DrawString(
                                letter.Letter.ToString(),
                                font,
                                brush,
                                letter.X,
                                letter.Y
                            );
                        }
                    }
                }
            }
            
            // Desenhar segundo texto "Faltam 6 dia"
            if (fallingLetters2.Length > 0)
            {
                foreach (var letter in fallingLetters2)
                {
                    // Desenhar a letra principal com opacidade aplicada
                    if (letter.Opacity > 0)
                    {
                        // Aplicar opacidade à cor verde (mesma cor)
                        int greenValue = (int)(255 * letter.Opacity);
                        Color letterColor = Color.FromArgb(0, greenValue, 0);
                        
                        using (SolidBrush brush = new SolidBrush(letterColor))
                        {
                            g.DrawString(
                                letter.Letter.ToString(),
                                font,
                                brush,
                                letter.X,
                                letter.Y
                            );
                        }
                    }
                }
            }
        }
        
        private void Form1_Resize(object? sender, EventArgs e)
        {
            // Recalcular colunas ao redimensionar
            if (charWidth > 0)
            {
                int numColumns = this.ClientSize.Width / charWidth;
                if (numColumns != columns.Length)
                {
                    InitializeMatrix();
                }
            }
        }
        
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            // ESC ou F11 para sair
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.F11)
            {
                this.Close();
            }
        }
        
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer?.Stop();
                timer?.Dispose();
                font?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

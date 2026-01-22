using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;



namespace game_2d_ksatriyau
{

    public partial class Form1 : Form
    {
        Image player;
        List<string> playermovements = new List<string>();
        int steps = 0;
        int slowdownframerate = 0;
        bool goleft, goright, goup, godown;
        int playerx;
        int playery;
        int playerheight = 100;
        int playerwidth = 100;
        int playerspeed = 8;
        int score = 0;
        int playerHealth = 100;
        int maxHealth = 100;
        int highScore = 0;
        string highScoreFile = "highscore.txt";
        int wave = 1;
        int enemiesToSpawn = 3;
        bool waveInProgress = false;
        int worldWidth = 1600;
        int worldHeight = 1200;
        int playerWorldX = 800; 
        int playerWorldY = 600;
        int viewWidth = 800;
        int viewHeight = 600;
        int viewX = 0;
        int viewY = 0;
        DateTime lastBulletTime = DateTime.MinValue;
        TimeSpan bulletCooldown = TimeSpan.FromMilliseconds(250);

        Timer EnemySpawnTimer = new Timer();
        int enemySpawnInterval = 3000;

        Label lblHighScore;
        Label lblHealth;
        PictureBox miniMapBox;
        List<string> item_locations = new List<string>();
        List<Items> items_list = new List<Items>();
        int spawnTimeLimit = 50;
        int timeCounter = 0;
        Random rand = new Random();
        string[] itemNames = {"red sword", "medium armor", "green shoes", "gold lamp", "red potion", "fast sword", "intruction manual",
            "giant sword", "warm jacket", "wizard hat", "red bow and arrow", "red spear", "green potion",
            "heavy armor", "cursed axe", "gold ring", "purple ring" };

        List<Enemy> enemyList = new List<Enemy>();
        string enemyImagePath = "enemy/enemy_01.png";

        List<Bullet> bullets = new List<Bullet>();
        Direction playerDirection = Direction.Down;


        private void UpdateMiniMap()
        {
            Bitmap miniMap = new Bitmap(miniMapBox.Width, miniMapBox.Height);
            using (Graphics g = Graphics.FromImage(miniMap))
            {
                float scaleX = (float)miniMapBox.Width / worldWidth;
                float scaleY = (float)miniMapBox.Height / worldHeight;

                foreach (Items item in items_list)
                {
                    float itemX = item.positionX * scaleX;
                    float itemY = item.positionY * scaleY;
                    g.FillEllipse(Brushes.Yellow, itemX, itemY, 4, 4);
                }

                float px = playerWorldX * scaleX;
                float py = playerWorldY * scaleY;

                g.FillEllipse(Brushes.Red, px, py, 6, 6);
            }

            miniMapBox.Image?.Dispose();
            miniMapBox.Image = miniMap;
        }


        public Form1()
        {
            InitializeComponent();
            setup();
        }

        internal class Bullet
        {
            public int x, y;
            public int speed = 15;
            public int size = 20;
            public Image sprite;
            public Direction direction;

            public Bullet(int startX, int startY, Direction dir)
            {
                x = startX;
                y = startY;
                direction = dir;
                sprite = Image.FromFile("bullet.png");
            }

            public void Move()
            {
                switch (direction)
                {
                    case Direction.Left:
                        x -= speed; break;
                    case Direction.Right:
                        x += speed; break;
                    case Direction.Up:
                        y -= speed; break;
                    case Direction.Down:
                        y += speed; break;

                }
            }

            public Rectangle GetRect()
            {
                return new Rectangle(x, y, size, size);
            }
        }

        public enum Direction
        {
            Up,
            Down,
            Left,
            Right
        }


        internal class Enemy
        {
            public int x;
            public int y;
            public int width = 50;
            public int height = 50;
            public int speed = 4;
            public Image sprite;
            Random rand = new Random();

            public Enemy(string imagePath)
            {
                x = rand.Next(10, 700);
                y = rand.Next(10, 500);
                sprite = Image.FromFile("monsterjeleg-removebg-preview.png");
            }

            public void MoveTowards(int targetX, int targetY)
            {
                if (x < targetX) x += speed;
                if (x > targetX) x -= speed;
                if (y < targetY) y += speed;
                if (y > targetY) y -= speed;
            }

            public Rectangle GetRect()
            {
                return new Rectangle(x, y, width, height);
            }
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A)
            {
                goleft = true;
                playerDirection = Direction.Left;
            }
            if (e.KeyCode == Keys.D)
            {
                goright = true;
                playerDirection = Direction.Right;
            }
            if (e.KeyCode == Keys.W)
            {
                goup = true;
                playerDirection = Direction.Up;
            }
            if (e.KeyCode == Keys.S)
            {
                godown = true;
                playerDirection = Direction.Down;
            }

            if (e.KeyCode == Keys.Space)
            {
                int bulletX = playerx + playerwidth / 2;
                int bulletY = playery + playerheight / 2;
                Bullet newBullet = new Bullet(bulletX, bulletY, playerDirection);
                bullets.Add(newBullet);
            }

            if (e.KeyCode == Keys.Space)
            {
                int bulletX = playerx + playerwidth / 2 - 10;
                int bulletY = playery + playerheight / 2 - 10;

                switch (playerDirection)
                {
                    case Direction.Up:
                        bulletY = playery;
                        break;
                    case Direction.Down:
                        bulletY = playery + playerheight - 20;
                        break;
                    case Direction.Left:
                        bulletX = playerWorldX;
                        break;
                    case Direction.Right:
                        bulletY = playery + playerheight -20;
                        break;
                }

                if (e.KeyCode == Keys.Space && DateTime.Now - lastBulletTime > bulletCooldown)
                {
                    lastBulletTime = DateTime.Now;
                }

                Bullet newBullet = new Bullet(bulletX, bulletY, playerDirection);
                bullets.Add(newBullet);
            }


        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.A)
            {
                goleft = false;
            }
            if (e.KeyCode == Keys.D)
            {
                goright = false;
            }
            if (e.KeyCode == Keys.W)
            {
                goup = false;
            }
            if (e.KeyCode == Keys.S)
            {
                godown = false;
            }
        }

        private void FormPaintEvent(object sender, PaintEventArgs e)
        {
            Graphics Canvas = e.Graphics;

            if (items_list != null)
            {
                foreach (Items item in items_list)
                {
                    Canvas.DrawImage(item.item_image, item.positionX, item.positionY, item.width, item.height);
                }
            }

            Canvas.DrawImage(player, playerWorldX - viewX, playerWorldY - viewY, playerwidth, playerheight);

            foreach (Enemy enemy in enemyList)
            {
                Canvas.DrawImage(enemy.sprite, enemy.x - viewX, enemy.y - viewY, enemy.width, enemy.height);
            }

            foreach (Bullet bullet in bullets)
            {
                Canvas.DrawImage(bullet.sprite, bullet.x - viewX, bullet.y - viewY, bullet.size, bullet.size);
            }


        }

        private void TimerEvents(object sender, EventArgs e)
        {

            viewX = playerWorldX - viewWidth / 2;
            viewY = playerWorldY - viewHeight / 2;

            viewX = Math.Max(0, Math.Min(viewX, worldWidth - viewWidth));
            viewY = Math.Max(0, Math.Min(viewY, worldHeight - viewHeight));

            CheckCollision();

            if (timeCounter > 1)
            {
                timeCounter--;
            }
            else
            {
                MakeItems();
            }

            if (goleft && playerWorldX > 0)
            {
                playerWorldX -= playerspeed;
                animatedplayer(4, 7);
            }
            if (goright && playerWorldX + playerwidth < worldWidth)
            {
                playerWorldX += playerspeed;
                animatedplayer(8, 11);
            }
            if (goup && playerWorldY > 0)
            {
                playerWorldY -= playerspeed;
                animatedplayer(12, 15);
            }
            if (godown && playerWorldY + playerheight < worldHeight)
            {
                playerWorldY += playerspeed;
                animatedplayer(0, 3);
            }

            else if (goright && playerx + playerwidth < this.ClientSize.Width)
            {
                playerx += playerspeed;
                animatedplayer(8, 11);
            }

            else if (goup && playery > 0)
            {
                playery -= playerspeed;
                animatedplayer(12, 15);
            }

            else if (godown && playery + playerheight < this.ClientSize.Height)
            {
                playery += playerspeed;
                animatedplayer(0, 3);
            }

            else
            {
                animatedplayer(0, 0);
            }

            UpdateMiniMap();
            this.Invalidate();
            lblMovement.Text = "Movements: " + steps;

            foreach (Enemy enemy in enemyList)
            {
                enemy.MoveTowards(playerx, playery);
            }

            foreach (Bullet bullet in bullets.ToList())
            {
                bullet.Move();

                if (bullet.x < 0 || bullet.x > worldWidth || bullet.y < 0 || bullet.y > worldHeight)
                {
                    bullets.Remove(bullet);
                    continue;
                }

                foreach (Enemy enemy in enemyList.ToList())
                {
                    if (bullet.GetRect().IntersectsWith(enemy.GetRect()))
                    {
                        bullets.Remove(bullet);
                        enemyList.Remove(enemy);
                        score += 20;
                        lblScore.Text = "Score: " + score;
                        break;
                    }
                }
            }


        }

        private void setup()
        {
            this.BackgroundImage = Image.FromFile("bg.jpg");
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.DoubleBuffered = true;

            playermovements = Directory.GetFiles("player", "*.png").ToList();
            player = Image.FromFile(playermovements[0]);

            item_locations = Directory.GetFiles("items", "*.png").ToList();

            miniMapBox = new PictureBox();
            miniMapBox.Width = 150;
            miniMapBox.Height = 100;
            miniMapBox.BackColor = Color.Black;
            miniMapBox.Top = 10;
            miniMapBox.Left = this.ClientSize.Width - 160;
            miniMapBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.Controls.Add(miniMapBox);

            lblHealth = new Label();
            lblHealth.Text = "Health: 100";
            lblHealth.ForeColor = Color.White;
            lblHealth.BackColor = Color.Transparent;
            lblHealth.Top = 10;
            lblHealth.Left = 10;
            lblHealth.AutoSize = true;
            this.Controls.Add(lblHealth);

            lblHighScore = new Label();
            lblHighScore.Text = "High Score: " + highScore;
            lblHighScore.ForeColor = Color.White;
            lblHighScore.BackColor = Color.Transparent;
            lblHighScore.Top = 30;
            lblHighScore.Left = 10;
            lblHighScore.AutoSize = true;
            this.Controls.Add(lblHighScore);

            EnemySpawnTimer.Interval = enemySpawnInterval;
            EnemySpawnTimer.Tick += (s, e) => SpawnEnemies();
            EnemySpawnTimer.Start();


            Enemy musuh = new Enemy(enemyImagePath);
            enemyList.Add(musuh);

            if (File.Exists(highScoreFile))
            {
                string content = File.ReadAllText(highScoreFile);
                int.TryParse(content, out highScore);
            }
            else
            {
                highScore = 0;
                File.WriteAllText(highScoreFile, "0");
            }

        }

        private void animatedplayer(int start, int end)
        {
            slowdownframerate += 1;

            if (slowdownframerate == 4)
            {
                steps++;
                slowdownframerate = 0;
            }
            if (steps > end || steps < start)
            {
                steps = start;
            }

            player = Image.FromFile(playermovements[steps]);
        }

        private void MakeItems()
        {
            int i = rand.Next(0, item_locations.Count);

            Items newitem = new Items();
            newitem.item_image = Image.FromFile(item_locations[i]);
            newitem.name = itemNames[i];
            timeCounter = spawnTimeLimit;
            items_list.Add(newitem);
        }

        private void CheckCollision()
        {
            foreach (Items item in items_list.ToList())
            {
                item.CheckLifeTime();
                if (item.expired)
                {
                    item.item_image = null;
                    items_list.Remove(item);

                }

                bool collision = DetectCollision(playerWorldX, playerWorldY, player.Width, player.Height, item.positionX, item.positionY, item.width, item.height);

                if (collision)
                {
                    lblCollected.Text = "Collected the: " + item.name;

                    switch (item.name)
                    {
                        case "green shoes":
                            playerspeed += 2;
                            break;
                        case "red potion":
                            playerHealth += 20;
                            break;
                        case "gold ring":
                            playerspeed += 5;
                            break;
                        case "cursed axe":
                            playerspeed -= 2;
                            break;
                        case "green potion":
                            playerHealth += 10;
                            break;
                        default:
                            score += 10;
                            break;
                    }

                    lblScore.Text = "Score: " + score;

                    //SoundPlayer moveSound = new SoundPlayer("sounds/move.wav");
                    //moveSound.Play();

                    item.item_image = null;
                    items_list.Remove(item);
                }


            }

            foreach (Enemy enemy in enemyList.ToList())
            {
                bool hit = DetectCollision(playerx, playery, player.Width, player.Height, enemy.x, enemy.y, enemy.width, enemy.height);
                if (hit)
                {
                    playerHealth -= 10;
                    if (playerHealth < 0) playerHealth = 0;

                    lblHealth.Text = "Health: " + playerHealth;

                    enemyList.Remove(enemy);

                    if (playerHealth <= 0)
                    {
                        GameOver();
                    }

                    break;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void GameOver()
        {
            MovementTimer.Stop(); 
            lblCollected.Text = "";
            lblScore.Text = "Score: " + score;
            lblHealth.Text = "Health: 0";

            if(score > highScore)
            {
                highScore = score;
                File.WriteAllText(highScoreFile, highScore.ToString());
            }

            Label gameOverLabel = new Label();
            gameOverLabel.Text = "Game Over";
            gameOverLabel.Font = new Font("Arial", 36, FontStyle.Bold);
            gameOverLabel.ForeColor = Color.Red;
            gameOverLabel.BackColor = Color.Transparent;
            gameOverLabel.AutoSize = true;
            gameOverLabel.Top = this.ClientSize.Height / 2 - 50;
            gameOverLabel.Left = this.ClientSize.Width / 2 - 150;
            gameOverLabel.Name = "GameOverLabel";
            this.Controls.Add(gameOverLabel);

            Button retryButton = new Button();
            retryButton.Text = "Main Lagi";
            retryButton.Top = gameOverLabel.Bottom + 20;
            retryButton.Left = gameOverLabel.Left;
            retryButton.Click += RetryGame;
            this.Controls.Add(retryButton);

            EnemySpawnTimer.Stop();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void RetryGame(object sender, EventArgs e)
        {

            score = 0;
            playerHealth = maxHealth;
            playerx = 100;
            playery = 100;
            playerspeed = 8;
            items_list.Clear();
            enemyList.Clear();
            lblHealth.Text = "Health: " + playerHealth;
            lblScore.Text = "Score: " + score;

            goleft = false;
            goright = false;
            goup = false;
            godown = false;

            Control label = this.Controls["GameOverLabel"];
            if (label != null) this.Controls.Remove(label);
            this.Controls.Remove((Button)sender);

            Enemy musuh = new Enemy(enemyImagePath);
            enemyList.Add(musuh);

            MovementTimer.Start();
            lblHighScore.Text = "High Score: " + highScore;

            EnemySpawnTimer.Start();


        }

        private void SpawnEnemies()
        {
            int numberOfEnemies = rand.Next(1, 3);

            for (int i = 0; i < numberOfEnemies; i++)
            {
                int side = rand.Next(0, 4); 
                int spawnX = 0, spawnY = 0;

                switch (side)
                {
                    case 0:
                        spawnX = 0;
                        spawnY = rand.Next(0, this.ClientSize.Height - 50);
                        break;
                    case 1: 
                        spawnX = this.ClientSize.Width - 50;
                        spawnY = rand.Next(0, this.ClientSize.Height - 50);
                        break;
                    case 2:
                        spawnX = rand.Next(0, this.ClientSize.Width - 50);
                        spawnY = 0;
                        break;
                    case 3:
                        spawnX = rand.Next(0, this.ClientSize.Width - 50);
                        spawnY = this.ClientSize.Height - 50;
                        break;
                }

                Enemy enemy = new Enemy(enemyImagePath);
                enemy.x = spawnX;
                enemy.y = spawnY;
                enemyList.Add(enemy);
            }
        }


        private bool DetectCollision(int object1x, int object1y, int object1widht, int object1height,
                int object2x, int object2y, int object2widht, int object2height)
            {
                if (object1x + object1widht <= object2x || object1x >= object2x + object2widht ||
                    object1y + object1height <= object2y || object1y >= object2y + object2height)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }
    }

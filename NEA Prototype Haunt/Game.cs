using NEA_Prototype_Haunt;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using WMPLib;

namespace NEA_Prototype_Haunt
{

    // ----------------- MAZE CLASS ----------------- 
    public class Maze

    {
        // --------------- CELL -------------------- 
        public class Cell
        {
            public int X;
            public int Y;

            public Cell(int x, int y)
            {
                X = x;
                Y = y;
            }


        }
        // ------------------ STACK ------------------ 
        public class MazeStack
        {
            private Cell[] stack;
            private int top;

            public MazeStack(int maxSize)
            {
                stack = new Cell[maxSize];
                top = -1;

            }
            public void Push(Cell c)
            {
                top++;
                stack[top] = c;
            }
            public Cell Pop()
            {
                Cell c = stack[top];
                top--;
                return c;
            }
            public Cell Peek()
            {
                return stack[top];
            }
            public bool IsEmpty()
            {
                return top == -1;
            }
            public int Count
            {
                get { return top + 1; }
            }

        }
        // ---------------- QUEUE ----------------- 
        public class MazeQueue
        {
            private Cell[] queue;
            private int front;
            private int rear;

            public MazeQueue(int maxSize)
            {
                queue = new Cell[maxSize];
                front = 0;
                rear = -1;
            }

            public void Enqueue(Cell c)
            {
                rear++;
                queue[rear] = c;
            }

            public Cell Dequeue()
            {
                Cell c = queue[front];
                front++;
                return c;
            }

            public bool IsEmpty()
            {
                return front > rear;
            }
        }
        public int[,] Grid { get; private set; }

        public List<Cell> EnemySpawns { get; private set; }

        private int[,] distanceMap;

        public int TileSize { get; } = 32;

        public int Width
        {
            get { return Grid.GetLength(1); }
        }
        public int Height
        {
            get { return Grid.GetLength(0); }
        }
        public Maze(int width, int height)
        {
            Grid = new int[height, width];
            GenerateMaze();

        }
        public void SetGrid(int[,] savedGrid)
        {
            Grid = savedGrid;
        }
        // -------------------- MAZE GENERATION -------------------- 


        private void GenerateMaze()
        {
            EnemySpawns = new List<Cell>();
            //0 = wall 1 = path 2 = exit  3 = start
            
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Grid[y, x] = 0;
                }
            }
            
            int startX = 1;
            int startY = 1;
            Grid[startY, startX] = 1;


            MazeStack stack = new MazeStack(Width * Height);
            stack.Push(new Cell(startX, startY));

            Random random = new Random();
            while (!stack.IsEmpty())
            {
                Cell current = stack.Peek();
                int x = current.X;
                int y = current.Y;

                List<Cell> neighbours = GetUnvisitedNeighbours(x, y);

                if (neighbours.Count == 0)
                {
                    stack.Pop();
                }
                else
                {

                    Cell next = neighbours[random.Next(neighbours.Count)];
                    int wallX = (x + next.X) / 2;
                    int wallY = (y + next.Y) / 2;
                    Grid[wallY, wallX] = 1;
                    Grid[next.Y, next.X] = 1;
                    stack.Push(next);
                }
            }
            CreateLoops();
            PlaceStartAndExit();
            PlaceEnemySpawns();


        }

        private List<Cell> GetUnvisitedNeighbours(int x, int y)
        {
            List<Cell> neighbours = new List<Cell>();

            if (y - 2 > 0 && Grid[y - 2, x] == 0)
            {
                neighbours.Add(new Cell(x, y - 2));
            }
            if (y + 2 < Height && Grid[y + 2, x] == 0)
            {
                neighbours.Add(new Cell(x, y + 2));
            }
            if (x - 2 > 0 && Grid[y, x - 2] == 0)
            {
                neighbours.Add(new Cell(x - 2, y));
            }
            if (x + 2 < Width && Grid[y, x + 2] == 0)
            {
                neighbours.Add(new Cell(x + 2, y));
            }
            return neighbours;



        }
        private List<Cell> GetPathNeighbours(int x, int y)
        {
            List<Cell> neighbours = new List<Cell>();


            if (y - 1 >= 0 && Grid[y - 1, x] == 1)
                neighbours.Add(new Cell(x, y - 1));


            if (y + 1 < Height && Grid[y + 1, x] == 1)
                neighbours.Add(new Cell(x, y + 1));


            if (x - 1 >= 0 && Grid[y, x - 1] == 1)
                neighbours.Add(new Cell(x - 1, y));


            if (x + 1 < Width && Grid[y, x + 1] == 1)
                neighbours.Add(new Cell(x + 1, y));

            return neighbours;
        }
        //BFS is used to calculate the shortest distance from the start tile to every
        //reachable tile, The furthest tile becomes the exit to maximise maze length
        private void PlaceStartAndExit()
        {
            distanceMap = new int[Height, Width];
            bool[,] visited = new bool[Height, Width];


            MazeQueue queue = new MazeQueue(Width * Height);
            Cell start = new Cell(1, 1);

            queue.Enqueue(start);

            visited[1, 1] = true;
            Cell furthest = start;
            while (!queue.IsEmpty())
            {
                Cell current = queue.Dequeue();

                int x = current.X;
                int y = current.Y;

                List<Cell> neighbours = GetPathNeighbours(x, y);

                foreach (Cell neighbour in neighbours)
                {
                    if (!visited[neighbour.Y, neighbour.X])
                    {
                        visited[neighbour.Y, neighbour.X] = true;

                        distanceMap[neighbour.Y, neighbour.X] =
                            distanceMap[y, x] + 1;

                        queue.Enqueue(neighbour);

                        if (distanceMap[neighbour.Y, neighbour.X] >
                            distanceMap[furthest.Y, furthest.X])
                        {
                            furthest = neighbour;
                        }
                    }
                }

            }
            //sets the spawn and exit point
            Grid[1, 1] = 3;
            Grid[furthest.Y, furthest.X] = 2;
        }
        private void PlaceEnemySpawns()
        {
            //places enemy spawns with a minimum distance of 10 tiles away from the player spawn
            Random random = new Random();

            const int minimumDistance = 10;

            List<Cell> possibleSpawns = new List<Cell>();

            for (int y = 1; y < Height - 1; y++)
            {
                for (int x = 1; x < Width - 1; x++)
                {
                    if (Grid[y, x] != 1)
                    {
                        continue;
                    }

                    if (distanceMap[y, x] < minimumDistance)
                    {
                        continue;
                    }

                    possibleSpawns.Add(new Cell(x, y));
                }
            }

            while (EnemySpawns.Count < 3 && possibleSpawns.Count > 0)
            {
                int index = random.Next(possibleSpawns.Count);

                EnemySpawns.Add(possibleSpawns[index]);

                possibleSpawns.RemoveAt(index);
            }
        }
        private void CreateLoops()
        {
            //randomally knocks out walls which are connecting two corridoors
            Random random = new Random();

            int wallsRemoved = 0;
            const int targetWalls = 8;

            List<Cell> possibleWalls = new List<Cell>();
            for (int y = 1; y < Height - 1; y++)
            {
                for (int x = 1; x < Width - 1; x++)
                {
                    if (Grid[y, x] != 0)
                        continue;

                    bool checkhorizontal =
                        Grid[y, x - 1] != 0 &&
                        Grid[y, x + 1] != 0;

                    bool checkvertical =
                        Grid[y - 1, x] != 0 &&
                        Grid[y + 1, x] != 0;

                    if (checkhorizontal || checkvertical)
                    {
                        possibleWalls.Add(new Cell(x, y));
                    }
                }
            }
            while (wallsRemoved < targetWalls &&
                   possibleWalls.Count > 0)
            {
                int index = random.Next(possibleWalls.Count);

                Cell wall = possibleWalls[index];

                Grid[wall.Y, wall.X] = 1;

                possibleWalls.RemoveAt(index);

                wallsRemoved++;
            }
        }

    }
    // -------------------- GAME ----------------------- 
    public partial class Game : Form
    {
        Image wallSprite;
        Image pathSprite;
        Image exitSprite;
        Image playerSprite;

        public Maze maze;

        private bool loadSave;





        public GameManager gameManager;

        private Main_Menu mainMenu;

        private int mazeWidth;
        private int mazeHeight;
        private string mazeSize;


        private int fogRadius;

        private float cameraX;
        private float cameraY;
        public Game(Main_Menu menu, bool loadSave = false, int width = 37, int height = 37, int fogRadius = 5)
        {
            InitializeComponent();

            mainMenu = menu;

            this.loadSave = loadSave;

            mazeWidth = width;
            mazeHeight = height;

            if (mazeHeight == 31)
            {
                mazeSize = "Small";
            }
            else if (mazeHeight == 37)
            {
                mazeSize = "Medium";
            }
            else
            {
                mazeSize = "Large";
            }




            this.fogRadius = fogRadius;

            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
            this.KeyPreview = true;
           
            this.KeyDown += Game_KeyDown;
            this.KeyUp += Game_KeyUp;
        }
        // --------------------- SAVE AND LOAD -------------------- 

        public void SaveGame()
        {
        
            string fileName = "save.txt";

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine("PLAYER");

                writer.WriteLine(gameManager.player.X);
                writer.WriteLine(gameManager.player.Y);
                writer.WriteLine(gameManager.player.Health);

                writer.WriteLine("TIME");

                writer.WriteLine(gameManager.elapsedSeconds);

                writer.WriteLine("RED");

                Enemy red = gameManager.enemies[0];

                writer.WriteLine(red.X);
                writer.WriteLine(red.Y);
                writer.WriteLine(red.Active);
                writer.WriteLine(red.SpawnX);
                writer.WriteLine(red.SpawnY);

                writer.WriteLine("PURPLE");

                Enemy purple = gameManager.enemies[1];

                writer.WriteLine(purple.X);
                writer.WriteLine(purple.Y);
                writer.WriteLine(purple.Active);
                writer.WriteLine(purple.SpawnX);
                writer.WriteLine(purple.SpawnY);

                writer.WriteLine("GREEN");

                Enemy green = gameManager.enemies[2];

                writer.WriteLine(green.X);
                writer.WriteLine(green.Y);
                writer.WriteLine(green.Active);
                writer.WriteLine(green.SpawnX);
                writer.WriteLine(green.SpawnY);

                writer.WriteLine("FOG");

                writer.WriteLine(fogRadius);

                writer.WriteLine("MAZE");

                writer.WriteLine(maze.Width);
                writer.WriteLine(maze.Height);

                for (int y = 0; y < maze.Height; y++)
                {
                    string row = "";

                    for (int x = 0; x < maze.Width; x++)
                    {
                        row += maze.Grid[y, x].ToString();
                    }

                    writer.WriteLine(row);
                }
            }

            MessageBox.Show("Game saved!");
        }

        private void LoadSavedGame()
        {
            string fileName = "save.txt";

            if (!File.Exists(fileName))
            {
                MessageBox.Show("No saved game found!");
                this.Close();
                return;
            }

            string[] lines = File.ReadAllLines(fileName);

            int line = 0;

            line++; 

            float playerX = float.Parse(lines[line++]);
            float playerY = float.Parse(lines[line++]);
            int playerHealth = int.Parse(lines[line++]);

            line++; 

            int elapsedSeconds = int.Parse(lines[line++]);

            line++; 

            float redX = float.Parse(lines[line++]);
            float redY = float.Parse(lines[line++]);
            bool redActive = bool.Parse(lines[line++]);
            float redSpawnX = float.Parse(lines[line++]);
            float redSpawnY = float.Parse(lines[line++]);

            line++; 

            float purpleX = float.Parse(lines[line++]);
            float purpleY = float.Parse(lines[line++]);
            bool purpleActive = bool.Parse(lines[line++]);
            float purpleSpawnX = float.Parse(lines[line++]);
            float purpleSpawnY = float.Parse(lines[line++]);

            line++; 

            float greenX = float.Parse(lines[line++]);
            float greenY = float.Parse(lines[line++]);
            bool greenActive = bool.Parse(lines[line++]);
            float greenSpawnX = float.Parse(lines[line++]);
            float greenSpawnY = float.Parse(lines[line++]);

            line++; 

            fogRadius = int.Parse(lines[line++]);

            line++; 

            int width = int.Parse(lines[line++]);
            int height = int.Parse(lines[line++]);

            int[,] savedGrid = new int[height, width];

            for (int y = 0; y < height; y++)
            {
                string row = lines[line++];

                for (int x = 0; x < width; x++)
                {
                    savedGrid[y, x] = row[x] - '0';
                }
            }

            maze = new Maze(width, height);

            maze.SetGrid(savedGrid);

            gameManager = new GameManager(
                this,
                maze.Grid,
                maze.TileSize,
                maze.EnemySpawns);

            gameManager.player.X = playerX;
            gameManager.player.Y = playerY;
            gameManager.player.Health = playerHealth;

            gameManager.player.UpdateGridPosition(maze.TileSize);

            
            gameManager.elapsedSeconds = elapsedSeconds;

            Enemy red = gameManager.enemies[0];

            red.X = redX;
            red.Y = redY;
            red.Active = redActive;
            red.SpawnX = redSpawnX;
            red.SpawnY = redSpawnY;

          
            Enemy purple = gameManager.enemies[1];

            purple.X = purpleX;
            purple.Y = purpleY;
            purple.Active = purpleActive;
            purple.SpawnX = purpleSpawnX;
            purple.SpawnY = purpleSpawnY;

            
            Enemy green = gameManager.enemies[2];

            green.X = greenX;
            green.Y = greenY;
            green.Active = greenActive;
            green.SpawnX = greenSpawnX;
            green.SpawnY = greenSpawnY;

           
            foreach (Enemy enemy in gameManager.enemies)
            {
                enemy.UpdateGridPosition(maze.TileSize);
            }
        }


        // ----------------- GAME MANAGER ----------------- 
        public class GameManager
        {
   

            public bool Paused;
            public bool gameOver = false;
            public Player player;
            public List<Enemy> enemies;

            public Timer gameTimer;
            public Timer elapsedTime;
            public int elapsedSeconds = 0;
            DateTime playerInvulnerabilityEnd;

            public bool up;
            public bool down;
            public bool left;
            public bool right;


            int[,] maze;
            int tileSize;
            Game game;
   

            public GameManager(Game game, int[,] maze, int tileSize, List<Maze.Cell> EnemySpawns)
            {
                this.game = game;
                this.maze = maze;
                this.tileSize = tileSize;

               
);

                player = new Player(1 * tileSize, 1 * tileSize, tileSize / 10f, 15, 15, tileSize);
                enemies = new List<Enemy>();
                Maze.Cell redSpawn = EnemySpawns[0];
                Maze.Cell purpleSpawn = EnemySpawns[1];
                Maze.Cell greenSpawn = EnemySpawns[2];

                enemies.Add(new RedEnemy(redSpawn.X * tileSize, redSpawn.Y * tileSize, tileSize / 20f, tileSize));
                enemies.Add(new PurpleEnemy(purpleSpawn.X * tileSize, purpleSpawn.Y * tileSize, tileSize / 22f, tileSize));
                enemies.Add(new GreenEnemy(greenSpawn.X * tileSize, greenSpawn.Y * tileSize, tileSize / 13f, tileSize));


                player.SetOffsets(tileSize);

            


                gameTimer = new Timer();
                gameTimer.Interval = 16; //1000ms / 16 = roughly 60FPS 
                gameTimer.Tick += Update; //updates every 16ms 
                gameTimer.Start();

                elapsedTime = new Timer();
                elapsedTime.Interval = 1000;
                elapsedTime.Tick += OnElapsedTick;
                elapsedTime.Start();
    
            }

            private void Update(object sender, EventArgs e)
            {
                if (Paused)
                {
                    return;
                }
                if (gameOver)
                {
                    return;
                }
                UpdatePlayerInvulnerability();
                UpdateEnemyRespawns();

                MovePlayer();
                player.UpdateGridPosition(tileSize);

                foreach (Enemy enemy in enemies)
                {
                    if (enemy.Active)
                    {
                        enemy.Move(player, maze, tileSize);
                    }

                }
                CheckEnemyCollisions();

                game.Invalidate();

                if (IsExit(player.X, player.Y))
                {
            
                    gameOver = true;

                    gameTimer.Stop();
                    elapsedTime.Stop();
                    GameResult result = new GameResult(game.mainMenu, game, true, elapsedSeconds, game.mazeSize);
                    result.Show();
                    game.Hide();
                    return;
                }
            }
            private void OnElapsedTick(object sender, EventArgs e)
            {
                if (gameOver) return;

                elapsedSeconds++;
                game.Invalidate();
            }

            private void MovePlayer()
            {
                float newX = player.X;
                float newY = player.Y;


                if (up)
                {
                    newY -= player.Speed;

                }
                if (down)
                {
                    newY += player.Speed;

                }
                if (left)
                {
                    newX -= player.Speed;

                }
                if (right)
                {
                    newX += player.Speed;

                }


                if (CanMove(newX, newY, player))
                {
                    player.X = newX;
                    player.Y = newY;
                }
                player.UpdateGridPosition(tileSize);
            }

            private bool IsExit(float playerX, float playerY)
            {
                int tileX = (int)((playerX + tileSize / 2f) / tileSize);
                int tileY = (int)((playerY + tileSize / 2f) / tileSize);

                return maze[tileY, tileX] == 2;
            }



            private bool CanMove(float newX, float newY, Player p)
            {

                float hitboxX = newX + p.HitboxOffsetX;
                float hitboxY = newY + p.HitboxOffsetY;

                int leftTile = (int)(hitboxX / tileSize);
                int rightTile = (int)((hitboxX + p.HitboxWidth - 1) / tileSize);
                int topTile = (int)(hitboxY / tileSize);
                int bottomTile = (int)((hitboxY + p.HitboxHeight - 1) / tileSize);

                return IsWalkable(leftTile, topTile) &&
                       IsWalkable(rightTile, topTile) &&
                       IsWalkable(leftTile, bottomTile) &&
                       IsWalkable(rightTile, bottomTile);
            }

            private bool IsWalkable(int x, int y)
            {
                return y >= 0 && y < maze.GetLength(0) &&
                       x >= 0 && x < maze.GetLength(1) &&
                       maze[y, x] != 0;
            }

            private void CheckEnemyCollisions()
            {
                if (player.Invulnerable == true)
                {
                    return;
                }
                foreach (Enemy enemy in enemies)
                {
                    if (!enemy.Active)
                    {
                        continue;
                    }
                    if (EnemiesColliding(player, enemy))
                    {
                       
                        player.Health--;
                      
                      
                        player.Invulnerable = true;
                        enemy.Active = false;
                        playerInvulnerabilityEnd = DateTime.Now.AddSeconds(2);
                        enemy.RespawnTime = DateTime.Now.AddSeconds(15);


                        if (player.Health <= 0)
                        {
                           
                            gameOver = true;

                            gameTimer.Stop();
                            elapsedTime.Stop();



                            GameResult result = new GameResult(game.mainMenu, game, false, elapsedSeconds, game.mazeSize);
                            result.Show();
                            game.Hide();
                         
                        }
                        return;
                    }
                }
            }
            private bool EnemiesColliding(Player player, Enemy enemy)
            {
                float playerLeft =
                    player.X + player.HitboxOffsetX;

                float playerTop =
                    player.Y + player.HitboxOffsetY;

                float playerRight =
                    playerLeft + player.HitboxWidth;

                float playerBottom =
                    playerTop + player.HitboxHeight;


                float enemyLeft =
                    enemy.X + enemy.HitboxOffsetX;

                float enemyTop =
                    enemy.Y + enemy.HitboxOffsetY;

                float enemyRight =
                    enemyLeft + enemy.HitboxWidth;

                float enemyBottom =
                    enemyTop + enemy.HitboxHeight;


                return playerLeft < enemyRight &&
                       playerRight > enemyLeft &&
                       playerTop < enemyBottom &&
                       playerBottom > enemyTop;
            }
            //After colliding with the player, enemies become inactive and are
            //returned to their original spawn position after a delay
            private void UpdateEnemyRespawns()
            {
                foreach (Enemy enemy in enemies)
                {
                    if (!enemy.Active && DateTime.Now >= enemy.RespawnTime)
                    {
                        enemy.X = enemy.SpawnX;
                        enemy.Y = enemy.SpawnY;

                        enemy.UpdateGridPosition(tileSize);

                        enemy.ResetAI();

                        enemy.Active = true;
                    }
                }
            }
            //Temporary player invulnerability after collision
            //prevents multiple health losses from one collsion event
            private void UpdatePlayerInvulnerability()
            {
                if (player.Invulnerable && DateTime.Now >= playerInvulnerabilityEnd)
                {
                    player.Invulnerable = false;
                }
            }

        }
       
        // ------------------- PLAYER ---------------------- 
        public class Player
        {
            public int Health;
            public bool Invulnerable;
            public float X, Y, Speed;
            public int GridX;
            public int GridY;
            public int HitboxWidth, HitboxHeight;
            public float HitboxOffsetX, HitboxOffsetY;


            public Player(float x, float y, float speed, int w, int h, int tileSize)
            {
                X = x;
                Y = y;
                Speed = speed;

                GridX = (int)(x / tileSize);
                GridY = (int)(y / tileSize);
                HitboxWidth = w;
                HitboxHeight = h;

                Health = 3;
                Invulnerable = false;
            }

            public void SetOffsets(int tileSize)
            {
                HitboxOffsetX = (tileSize - HitboxWidth) / 2f;
                HitboxOffsetY = (tileSize - HitboxHeight) / 3f;
            }
            public void UpdateGridPosition(int tileSize)
            {
                GridX = (int)((X + tileSize / 2f) / tileSize);
                GridY = (int)((Y + tileSize / 2f) / tileSize);

            }

        }
        // ------------------- ENEMY -------------------
        public class Enemy
        {
            public Image Sprite;
            public float X;
            public float Y;
            public float Speed;

            public bool Active = true;
            public DateTime RespawnTime;

            public int GridX;
            public int GridY;

            public float SpawnX;
            public float SpawnY;

            public int TargetGridX;
            public int TargetGridY;

            public int HitboxWidth;
            public int HitboxHeight;
            public float HitboxOffsetX;
            public float HitboxOffsetY;


            public Enemy(float x, float y, float speed, int tileSize)
            {
                X = x;
                Y = y;
                Speed = speed;
                Active = true;

                SpawnX = x;
                SpawnY = y;

                GridX = (int)(x / tileSize);
                GridY = (int)(y / tileSize);

                HitboxWidth = 15;
                HitboxHeight = 15;
                HitboxOffsetX = (tileSize - HitboxWidth) / 2f;
                HitboxOffsetY = (tileSize - HitboxHeight) / 2f;

            }


            public void UpdateGridPosition(int tileSize)
            {
                GridX = (int)(X / tileSize);
                GridY = (int)(Y / tileSize);
            }

            // ------------------ MOVE --------------------

            public virtual void Move(
                Player player,
                int[,] maze,
                int tileSize)
            {
            }

            public virtual void ResetAI()
            {
            }

            // ------------------ MOVE TOWARDS CELL ------------------
            protected void MoveTowardsCell(Maze.Cell target, int tileSize)
            {
                if (target == null)
                    return;

                float targetX = target.X * tileSize;
                float targetY = target.Y * tileSize;

                float diffX = targetX - X;
                float diffY = targetY - Y;

                if (Math.Abs(diffX) > 0.01f)
                {
                    if (diffX > 0)
                        X += Speed;
                    else
                        X -= Speed;
                }

                if (Math.Abs(diffY) > 0.01f)
                {
                    if (diffY > 0)
                        Y += Speed;
                    else
                        Y -= Speed;
                }

                if (Math.Abs(X - targetX) < Speed)
                    X = targetX;

                if (Math.Abs(Y - targetY) < Speed)
                    Y = targetY;

                UpdateGridPosition(tileSize);
            }
            // ---------------------- WALKABLE NEIGHBOURS ----------------------

            protected List<Maze.Cell> GetWalkableNeighbours(
                int x,
                int y,
                int[,] maze)
            {
                List<Maze.Cell> neighbours =
                    new List<Maze.Cell>();
                //checks each cell surrounding the enemies current cell for if it is not a wall and is
                //also within the bounds of the maze

                // Up
                if (y - 1 >= 0 &&
                    maze[y - 1, x] != 0)
                {
                    neighbours.Add(
                        new Maze.Cell(x, y - 1)
                    );
                }

                // Down
                if (y + 1 < maze.GetLength(0) &&
                    maze[y + 1, x] != 0)
                {
                    neighbours.Add(
                        new Maze.Cell(x, y + 1)
                    );
                }

                // Left
                if (x - 1 >= 0 &&
                    maze[y, x - 1] != 0)
                {
                    neighbours.Add(
                        new Maze.Cell(x - 1, y)
                    );
                }

                // Right
                if (x + 1 < maze.GetLength(1) &&
                    maze[y, x + 1] != 0)
                {
                    neighbours.Add(
                        new Maze.Cell(x + 1, y)
                    );
                }

                return neighbours;
            }

            // -------------------- CHASE PLAYER ----------------------
            //this will be used for both the red and purple enemy class so should be in the base class
            //this will constantly update the enemy's target cell according to the players location
            protected void ChasePlayer(
                Player player,
                int[,] maze,
                int tileSize)
            {
                UpdateGridPosition(tileSize);

                TargetGridX = player.GridX;
                TargetGridY = player.GridY;

                if (GridX == TargetGridX &&
                    GridY == TargetGridY)
                {
                    float playerCentreX = player.X + tileSize / 2f;
                    float playerCentreY = player.Y + tileSize / 2f;

                    float enemyCentreX = X + tileSize / 2f;
                    float enemyCentreY = Y + tileSize / 2f;

                    float diffX = playerCentreX - enemyCentreX;
                    float diffY = playerCentreY - enemyCentreY;

                    if (Math.Abs(diffX) >= Math.Abs(diffY))
                    {
                        X += Math.Sign(diffX) * Math.Min(Speed, Math.Abs(diffX));
                    }
                    else
                    {
                        Y += Math.Sign(diffY) * Math.Min(Speed, Math.Abs(diffY));
                    }

                    UpdateGridPosition(tileSize);
                    return;
                }

                Maze.Cell nextCell = FindNextCell(
                    GridX,
                    GridY,
                    TargetGridX,
                    TargetGridY,
                    maze
                );

                if (nextCell == null)
                {
                    return;
                }

                MoveTowardsCell(nextCell, tileSize);
            }

            // -------------------  PATHFINDING ---------------------
            //BFS guarantees the shortest path through the maze to the player
            //an array stores the parent of each visited cell so the path
            //is remembered
            protected Maze.Cell FindNextCell(
                int startX,
                int startY,
                int targetX,
                int targetY,
                int[,] maze)
            {
                int height = maze.GetLength(0);
                int width = maze.GetLength(1);


                bool[,] visited =
                    new bool[height, width];

                Maze.Cell[,] previous =
                    new Maze.Cell[height, width];

                Maze.MazeQueue queue =
                    new Maze.MazeQueue(width * height);

                Maze.Cell start =
                    new Maze.Cell(startX, startY);

                queue.Enqueue(start);
                visited[startY, startX] = true;

                while (!queue.IsEmpty())
                {
                    Maze.Cell current =
                        queue.Dequeue();

                    if (current.X == targetX &&
                        current.Y == targetY)
                    {
                        break;
                    }

                    List<Maze.Cell> neighbours =
                        GetWalkableNeighbours(
                            current.X,
                            current.Y,
                            maze
                        );

                    foreach (Maze.Cell neighbour in neighbours)
                    {
                        if (!visited[
                            neighbour.Y,
                            neighbour.X])
                        {
                            visited[
                                neighbour.Y,
                                neighbour.X] = true;

                            previous[
                                neighbour.Y,
                                neighbour.X] = current;

                            queue.Enqueue(neighbour);
                        }
                    }
                }

                if (!visited[targetY, targetX])
                {
                    return null;
                }

                Maze.Cell currentCell =
                    new Maze.Cell(targetX, targetY);

                while (
                    previous[
                        currentCell.Y,
                        currentCell.X] != null &&
                    !(previous[
                        currentCell.Y,
                        currentCell.X].X == startX &&
                      previous[
                        currentCell.Y,
                        currentCell.X].Y == startY)
                )
                {
                    currentCell =
                        previous[
                            currentCell.Y,
                            currentCell.X];
                }

                return currentCell;
            }
        }
        // ----------------------- RED ENEMY ---------------------- 
        public class RedEnemy : Enemy
        {
            public RedEnemy(
                float x,
                float y,
                float speed,
                int tileSize)
                : base(x, y, speed, tileSize)
            {
                Sprite = Image.FromFile("RedEnemy32.png");
            }
            //Red's move method will simply just chase the player
            public override void Move(
                Player player,
                int[,] maze,
                int tileSize)
            {
                ChasePlayer(player, maze, tileSize);
            }
            //Red's AI doesn't need to be reset since it only has one state/behaviour
            public override void ResetAI()
            {
            }
        }

        // ------------------- PURPLE ENEMY ------------------- 
        public class PurpleEnemy : Enemy
        {
            /////////////////
            private enum State
            {
                Explore,
                Chase
            }

            private State state = State.Explore;


            private Maze.MazeStack exploreStack;

            private bool[,] exploreVisited;

            private Maze.Cell exploreTarget;

            private bool begunExploration = false;



            public PurpleEnemy(
                float x,
                float y,
                float speed,
                int tileSize)
                : base(x, y, speed, tileSize)
            {
                Sprite = Image.FromFile("PurpleEnemy32.png");
            }


            public override void ResetAI()
            {
                exploreTarget = null;
                begunExploration = false;
            }
            public override void Move(
                Player player,
                int[,] maze,
                int tileSize)
            {
                UpdateGridPosition(tileSize);


                if (!begunExploration)
                {
                    InitialiseExploration(maze);
                }
                //Purple alternates between its 2 states based on if it has Line of Sight of the player
                if (HasLineOfSight(player, maze))
                {
                    state = State.Chase;
                }
                else
                {
                    state = State.Explore;
                }


                if (state == State.Chase)
                {
                    ChasePlayer(player, maze, tileSize);
                }
                else
                {
                    Explore(maze, tileSize);
                }

                UpdateGridPosition(tileSize);
            }

            //DFS exploration
            //The enemy remembers previously visited cells and uses a stack
            //to backtrack when a dead end is reached
            private void InitialiseExploration(int[,] maze)
            {
                int height = maze.GetLength(0);
                int width = maze.GetLength(1);

                exploreVisited = new bool[height, width];

                exploreStack =
                    new Maze.MazeStack(width * height);

                Maze.Cell start =
                    new Maze.Cell(GridX, GridY);

                exploreStack.Push(start);

                exploreVisited[GridY, GridX] = true;

                exploreTarget = null;

                begunExploration = true;
            }

            private void Explore(
                int[,] maze,
                int tileSize)
            {
                UpdateGridPosition(tileSize);

                if (exploreTarget != null)
                {
                    if (GridX == exploreTarget.X &&
                        GridY == exploreTarget.Y)
                    {
                        exploreTarget = null;
                    }
                    else
                    {
                        MoveTowardsCell(
                            exploreTarget,
                            tileSize);

                        return;
                    }
                }


                if (exploreStack == null ||
                    exploreStack.IsEmpty())
                {
                    InitialiseExploration(maze);
                }

                List<Maze.Cell> neighbours =
                    GetWalkableNeighbours(
                        GridX,
                        GridY,
                        maze);

                Maze.Cell nextCell = null;


                foreach (Maze.Cell neighbour in neighbours)
                {
                    if (!exploreVisited[
                            neighbour.Y,
                            neighbour.X])
                    {
                        nextCell = neighbour;
                        break;
                    }
                }



                if (nextCell != null)
                {
                    exploreVisited[
                        nextCell.Y,
                        nextCell.X] = true;

                    exploreStack.Push(nextCell);

                    exploreTarget = nextCell;

                    MoveTowardsCell(
                        exploreTarget,
                        tileSize);

                    return;
                }


                if (exploreStack.Count > 1)
                {

                    exploreStack.Pop();

                    Maze.Cell previousCell =
                        exploreStack.Peek();

                    exploreTarget = previousCell;

                    MoveTowardsCell(
                        exploreTarget,
                        tileSize);
                }
                else
                {


                    begunExploration = false;
                }
            }


            //if the player is visible in the same row or column
            //without the walls blocking vision, switch to chase mode
            private bool HasLineOfSight(
                Player player,
                int[,] maze)
            {
                int startX = GridX;
                int startY = GridY;

                int targetX = player.GridX;
                int targetY = player.GridY;

                //case 1: the player and enemy are on the same cell
                if (startX == targetX &&
                    startY == targetY)
                {
                    return true;
                }

                //case 2: the player is above/below the enemy
                if (startX == targetX)
                {
                    int direction;

                    if (targetY > startY)
                        direction = 1;
                    else
                        direction = -1;

                    int y = startY + direction;

                    while (y != targetY)
                    {
                        if (maze[y, startX] == 0)
                        {
                            return false;
                        }

                        y += direction;
                    }

                    return true;
                }

                //case 3: the enemy is to the left/right of the enemy
                if (startY == targetY)
                {
                    int direction;

                    if (targetX > startX)
                        direction = 1;
                    else
                        direction = -1;

                    int x = startX + direction;

                    while (x != targetX)
                    {
                        if (maze[startY, x] == 0)
                        {
                            return false;
                        }

                        x += direction;
                    }

                    return true;
                }


                return false;
            }
        }
        // -------------------- GREEN ENEMY ------------------- 
        public class GreenEnemy : Enemy
        {
            private Random random = new Random();

            private Maze.Cell targetCell;

            public GreenEnemy(
                float x,
                float y,
                float speed,
                int tileSize)
                : base(x, y, speed, tileSize)
            {
                Sprite = Image.FromFile("GreenEnemy32.png");
            }
            public override void ResetAI()
            {
                targetCell = null;
            }
            public override void Move(
                Player player,
                int[,] maze,
                int tileSize)
            {
                UpdateGridPosition(tileSize);

                if (targetCell == null ||
                    (GridX == targetCell.X &&
                     GridY == targetCell.Y))
                {
                    ChooseNewTarget(maze);
                }

                if (targetCell != null)
                {
                    MoveTowardsCell(targetCell, tileSize);
                }

                UpdateGridPosition(tileSize);
            }

            private void ChooseNewTarget(int[,] maze)
            {
                List<Maze.Cell> neighbours =
                    GetWalkableNeighbours(
                        GridX,
                        GridY,
                        maze);

                if (neighbours.Count == 0)
                {
                    targetCell = null;
                    return;
                }

                targetCell =
                    neighbours[random.Next(neighbours.Count)];
            }
        }


        // -------------------- LOAD -------------------- 
        private void Game_Load(object sender, EventArgs e)
        {
            System.IO.File.AppendAllText(
    "collision_log.txt",
    $"GAME_LOAD CALLED. Form: {this.GetHashCode()}, Time: {DateTime.Now}{Environment.NewLine}"
);
            wallSprite = Image.FromFile("Wall32.png");
            pathSprite = Image.FromFile("Path32.png");
            exitSprite = Image.FromFile("Exit32.png");
            playerSprite = Image.FromFile("Ghost32.png");

            if (loadSave)
            {
                LoadSavedGame();
            }
            else
            {
                maze = new Maze(mazeWidth, mazeHeight);

                gameManager = new GameManager(
                    this,
                    maze.Grid,
                    maze.TileSize,
                    maze.EnemySpawns);
            }
        }
        // --------------------- DRAW -------------------- 
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // ------------------ CAMERA / ZOOM -------------------
            //camera position is calculated by centering the player
            //within the viewport and then offsetting the objects by
            //the camera coordinates
            float baseTileSize = maze.TileSize;

            float visibleTilesX = 25f;
            float visibleTilesY = 18f;

            float zoomX = ClientSize.Width / (visibleTilesX * baseTileSize);
            float zoomY = ClientSize.Height / (visibleTilesY * baseTileSize);

            float zoom = Math.Min(zoomX, zoomY);
            zoom = Math.Max(zoom, 1f);

            float drawTileSize = baseTileSize * zoom;
            float playerCentreX =
                gameManager.player.X + baseTileSize / 2f;
            float playerCentreY =
                gameManager.player.Y + baseTileSize / 2f;
            cameraX =
                playerCentreX * zoom
                - ClientSize.Width / 2f;
            cameraY =
                playerCentreY * zoom
                - ClientSize.Height / 2f;
            float mazePixelWidth =
                maze.Width * drawTileSize;
            float mazePixelHeight =
                maze.Height * drawTileSize;
            float maxCameraX =
                Math.Max(0, mazePixelWidth - ClientSize.Width);
            float maxCameraY =
                Math.Max(0, mazePixelHeight - ClientSize.Height);
            cameraX = Math.Max(
                0,
                Math.Min(cameraX, maxCameraX)
            );
            cameraY = Math.Max(
                0,
                Math.Min(cameraY, maxCameraY)
            );
            // ----------------- DRAW MAZE -------------------
            for (int y = 0; y < maze.Height; y++)
            {
                for (int x = 0; x < maze.Width; x++)
                {
                    float screenX =
                        x * drawTileSize - cameraX;
                    float screenY =
                        y * drawTileSize - cameraY;
                    Rectangle rect = new Rectangle(
                        (int)screenX,
                        (int)screenY,
                        (int)Math.Ceiling(drawTileSize),
                        (int)Math.Ceiling(drawTileSize)
                    );
                    if (maze.Grid[y, x] == 0)
                    {
                        g.DrawImage(wallSprite, rect);
                    }
                    else if (maze.Grid[y, x] == 1)
                    {
                        g.DrawImage(pathSprite, rect);
                    }
                    else if (maze.Grid[y, x] == 2)
                    {
                        g.DrawImage(exitSprite, rect);
                    }
                    else if (maze.Grid[y, x] == 3)
                    {
                        g.DrawImage(pathSprite, rect);
                    }
                }
            }
            // ---------------------- DRAW PLAYER ------------------
            g.DrawImage(
                playerSprite,
                gameManager.player.X * zoom - cameraX,
                gameManager.player.Y * zoom - cameraY,
                drawTileSize,
                drawTileSize
            );
            // -------------------- DRAW ENEMIES -------------------
            foreach (Enemy enemy in gameManager.enemies)
            {
                if (enemy.Active)
                {
                    g.DrawImage(
                        enemy.Sprite,
                        enemy.X * zoom - cameraX,
                        enemy.Y * zoom - cameraY,
                        drawTileSize,
                        drawTileSize
                    );
                }
            }
           

            // ------------------- FOG OF WAR -------------------
            //Distance formula:
            // distance = sqrt((x2 - x1)^2 + (y2-y1)^2)
            //this is used to create a circular radius around the player
            float playerScreenX =
                (gameManager.player.X + maze.TileSize / 2f) * zoom - cameraX;
            float playerScreenY =
                (gameManager.player.Y + maze.TileSize / 2f) * zoom - cameraY;
            float fogRadiusPixels =
                fogRadius * drawTileSize;
            RectangleF visibleCircle = new RectangleF(
                playerScreenX - fogRadiusPixels,
                playerScreenY - fogRadiusPixels,
                fogRadiusPixels * 2,
                fogRadiusPixels * 2
            );
            using (Region fogRegion = new Region(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height)))
            {
                using (GraphicsPath circlePath = new GraphicsPath())
                {
                    circlePath.AddEllipse(visibleCircle);
                    fogRegion.Exclude(circlePath);
                }
                using (SolidBrush fogBrush =
                    new SolidBrush(Color.FromArgb(240, 0, 0, 0)))
                {
                    g.FillRegion(fogBrush, fogRegion);
                }
            }
            int minutes =
                gameManager.elapsedSeconds / 60;
            int seconds =
                gameManager.elapsedSeconds % 60;
            string timeText =
                $"{minutes:D2}:{seconds:D2}";
            g.DrawString(
                timeText,
                this.Font,
                Brushes.White,
                10,
                10
            );
            string healthText =
                $"Health: {gameManager.player.Health}";
            g.DrawString(
                healthText,
                this.Font,
                Brushes.White,
                10,
                50
            );

        }
        // ---------------------- INPUT --------------------- 
        private void Game_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up)
            {
                gameManager.up = true;
            }

            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down)
            {
                gameManager.down = true;
            }
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
            {
                gameManager.left = true;
            }

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
            {
                gameManager.right = true;
            }
            if (e.KeyCode == Keys.P)
            {
                OpenPauseMenu();
            }

        }
        private void Game_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up)
            {
                gameManager.up = false;
            }
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down)
            {
                gameManager.down = false;
            }

            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left)
            {
                gameManager.left = false;
            }

            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right)
            {
                gameManager.right = false;
            }

        }
        private void OpenPauseMenu()
        {
            if (gameManager.Paused)
            {
                return;
            }
          
            gameManager.Paused = true;
            gameManager.gameTimer.Stop();
            gameManager.elapsedTime.Stop();
          
            PausedMenu pauseMenu = new PausedMenu(this);
            pauseMenu.Show();

        }
    }
}
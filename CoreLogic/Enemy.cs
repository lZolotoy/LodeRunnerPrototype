
namespace CoreLogic
{
    public enum EnemyState { Left, Right, Climb, Fall }

    public class Enemy
    {
        public int X { get; set; }
        public int Y { get; set; }

        public EnemyState EnemyState { get; set; } = EnemyState.Right;

        public bool IsSpawned = false;

        public Enemy(int y, int x)
        {
            Y = y;
            X = x;
        }

        public void MoveToPlayer(Level level)
        {
            (int newY, int newX)? currentStep = BFS(level, level.Field);

            if (currentStep.HasValue)
            {
                int dy = currentStep.Value.newY - Y;
                int dx = currentStep.Value.newX - X;

                if (dx == 0)
                {
                    EnemyState = EnemyState.Climb;
                } 
                else if (dy == 0)
                {
                    if (dx == -1)
                    {
                        EnemyState = EnemyState.Left;
                    }
                    else if (dx == 1)
                    {
                        EnemyState = EnemyState.Right;
                    }
                }

                Y = currentStep.Value.newY;
                X = currentStep.Value.newX;
            }
            else
            {
                MoveEnemy(level, level.Field);
            }
        }

        public void FallEnemy(GameField field)
        {
            if (Y < field.SizeY - 1 && field[Y + 1, X].Type != UnitType.Floor)
            {
                EnemyState = EnemyState.Fall;
                Y++;
            }
            else
            {
                EnemyState = EnemyState.Left;
            }
        }

        private (int dy, int dx)? BFS(Level level, GameField field)
        {
            int rows = field.SizeY;
            int cols = field.SizeX;
            var directions = new (int dy, int dx)[]
            {
                (-1, 0),
                (1, 0),
                (0, -1),
                (0, 1)
            };

            bool[,] visited = new bool[rows, cols];
            (int, int)[,] parent = new (int, int)[rows, cols];
            Queue<(int, int)> queue = new Queue<(int, int)>();

            queue.Enqueue((Y, X));
            visited[Y, X] = true;
            parent[Y, X] = (-1, -1);

            while (queue.Count > 0)
            {
                var (currentY, currentX) = queue.Dequeue();

                foreach (var (dy, dx) in directions)
                {
                    int newY = currentY + dy;
                    int newX = currentX + dx;

                    if (newY >= 0 && newY < rows && newX >= 0 && newX < cols)
                    {
                        if (field[newY, newX].Type == UnitType.Teleport)
                        {
                            var teleportedCoordinates = Unit.ActivateEnemy(new Enemy(newY, newX));
                            newY = teleportedCoordinates.Value.Item1;
                            newX = teleportedCoordinates.Value.Item2;
                        }

                        if (!visited[newY, newX] &&
                            (
                                (field[newY, newX].Type == UnitType.Empty) ||
                                field[newY, newX].Type == UnitType.Gold ||
                                field[newY, newX].Type == UnitType.Teleport ||
                                field[newY, newX].Type == UnitType.Ladder
                            ))
                        {
                            if (dy == -1 && dx == 0 && (field[currentY, currentX].Type == UnitType.DigFloor || field[currentY, currentX].Type == UnitType.Empty))
                            {
                                continue;
                            }

                            queue.Enqueue((newY, newX));
                            visited[newY, newX] = true;
                            parent[newY, newX] = (currentY, currentX);

                            if (newY == level.Player.Y && newX == level.Player.X)
                            {
                                var path = new List<(int, int)>();
                                for (var coordinates = (newY, newX); coordinates != (-1, -1); coordinates = parent[coordinates.newY, coordinates.newX])
                                {
                                    path.Add(coordinates);
                                }
                                path.Reverse();

                                if (path.Count > 0)
                                {
                                    var nextStep = path[1];
                                    return (nextStep.Item1, nextStep.Item2);
                                }
                                return null;
                            }
                        }

                    }
                }
            }

            return null;
        }

        private void MoveEnemy(Level level, GameField field)
        {
            int dy = level.Player.Y - Y;
            int dx = level.Player.X - X;

            if (dy != 0)
            {
                if (dy > 0 && field[Y + 1, X].Type != UnitType.Floor)
                {
                    if (Y < field.SizeY - 1 && field[Y + 1, X].Type == UnitType.Ladder)
                    {
                        EnemyState = EnemyState.Climb;
                        Y++;
                    }
                }
                else if (dy < 0 && field[Y - 1, X].Type != UnitType.Floor)
                {
                    if (level.Field[Y - 1, X].Type != UnitType.Floor && (level.Field[Y - 1, X].Type == UnitType.Ladder || level.Field[Y, X].Type == UnitType.Ladder))
                    {
                        EnemyState = EnemyState.Climb;
                        Y--;
                    }
                }
                else if (EnemyState == EnemyState.Climb)
                {
                    if (X < level.Player.X)
                    {
                        EnemyState = EnemyState.Right;
                    }
                    else if (X > level.Player.X)
                    {
                        EnemyState = EnemyState.Left;
                    }
                    else
                    {
                        EnemyState = EnemyState.Right;
                    }
                }

                if (EnemyState == EnemyState.Right)
                {
                    if (field[Y, X + 1].Type == UnitType.Floor)
                        EnemyState = EnemyState.Left;
                    else
                        X++;
                }
                else if (EnemyState == EnemyState.Left)
                {
                    if (field[Y, X - 1].Type == UnitType.Floor)
                        EnemyState = EnemyState.Right;
                    else
                        X--;
                }
            } 
            else
            {
                if (dx > 0)
                {
                    EnemyState = EnemyState.Right;
                    if (field[Y, X + 1].Type != UnitType.Floor)
                        X++;
                }
                else if (dx < 0)
                {
                    EnemyState = EnemyState.Left;
                    if (field[Y, X - 1].Type != UnitType.Floor)
                        X--;
                }
            }
        }
    }
}

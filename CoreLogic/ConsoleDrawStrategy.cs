
using SFML.Graphics;
using static System.Net.Mime.MediaTypeNames;

namespace CoreLogic
{
    public class ConsoleDrawStrategy : IDrawStrategy
    {
        public ConsoleDrawStrategy()
        {
            Console.CursorVisible = false;
        }
        ~ConsoleDrawStrategy()
        {
            Console.CursorVisible = true;
        }

        public void DrawUnit(Unit unit)
        {
            if (symbol_list_.ContainsKey(unit.Type))
            {
                Console.SetCursorPosition(unit.X, unit.Y);
                Console.ForegroundColor = symbol_list_[unit.Type].Color;
                Console.Write(symbol_list_[unit.Type].Symbol);
            }
        }

        public void DrawEnemy(Enemy enemy, GameField field)
        {
            if (enemy.IsSpawned)
            {
                Console.SetCursorPosition(enemy.X, enemy.Y);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write('K');
            }
        }

        public void DrawPlayer(Player player, GameField field)
        {
            Console.SetCursorPosition(player.X, player.Y);
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(player_states_[player.PlayerState].Symbol);
        }

        public void DrawField(GameField field)
        {
            for (int i = 0; i < field.SizeY; i++)
            {
                for (int j = 0; j < field.SizeX; j++)
                {
                    DrawUnit(field.Units[i, j]);
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
        }

        public void DrawLevel(Level level)
        {
            DrawField(level.Field);
            DrawPlayer(level.Player, level.Field);
            DrawEnemy(level.SoloEnemy, level.Field);
        }

        public void DrawUserInterface(Level level)
        {
            Console.SetCursorPosition(level.Field.SizeX + 5, 0);
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("--Status--");
            Console.SetCursorPosition(level.Field.SizeX + 6, 1);
            Console.WriteLine("Coins: " + level.CollectedCoins + "/{0}", level.Field.AllCoins);
        }

        public void DrawText(GameText gameText, int length = -1, GameState? gameState = null)
        {
            Console.SetCursorPosition(gameText.X, gameText.Y);
            if (gameText.TypeText == TypeText.Selected)
            {
                if ((GameLoop.IsUsedSave && gameText.Function == GameState.Save) || gameState == GameState.ChooseKey)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else if (!GameLoop.ContinueGame && gameText.Function == GameState.ContinueSavedGame)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
            } else
            {
                if (!GameLoop.ContinueGame && gameText.Function == GameState.ContinueSavedGame)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }
                else if (GameLoop.IsUsedSave && gameText.Function == GameState.Save)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }
            }
            Console.Write(gameText.Text);
        }

        public Dictionary<GameState, GameText[]> Menus { get; set; } =
            new()
            {
                { GameState.MainMenu, [
                    new GameText("---Lode Runner---", 0, 0),
                    new GameText("New Game", 0, 2, TypeText.Selected, GameState.MenuLevels),
                    new GameText("Continue", 0, 3, TypeText.NotSelected, GameState.ContinueSavedGame),
                    new GameText("Instruction", 0, 4, TypeText.NotSelected, GameState.Instruction),
                    new GameText("Settings", 0, 5, TypeText.NotSelected, GameState.Settings),
                    new GameText("Exit", 0, 6, TypeText.NotSelected, GameState.CloseSession)] },

                { GameState.MenuLevels, [
                    new GameText("Choose Levels:", 0, 0, TypeText.NotSelectable, GameState.Nothing),
                    new GameText("Level 1", 0, 2, TypeText.Selected, GameState.Level1),
                    new GameText("Level 2", 0, 3, TypeText.NotSelected, GameState.Level2),
                    new GameText("Level 3", 0, 4, TypeText.NotSelected, GameState.Level3),
                    new GameText("Back to Menu", 0, 6, TypeText.NotSelected, GameState.BackMain)] },

                { GameState.Instruction, [
                    new GameText("Instruction", 0, 0, TypeText.NotSelectable),
                    new GameText("You can:", 0, 2),
                    new GameText("- Use Ladder Up", 0, 3),
                    new GameText("- Use Ladder Down", 0, 4),
                    new GameText("- Go Right", 0, 5),
                    new GameText("- Go Left", 0, 6),
                    new GameText("- To Dig", 0, 7),
                    new GameText("Esc - To Exit", 0, 9),
                    new GameText("Up, Down, Enter - Menu Interaction", 0, 10),
                    new GameText("Back to Menu", 0, 12, TypeText.Selected, GameState.BackMain)] },

                { GameState.Settings, [
                    new GameText("---Keyboard Settings---", 0, 0, TypeText.NotSelectable),
                    new GameText("Use Ladder Up: ", 0, 2, TypeText.Selected, GameState.ChooseKey, Controls.Up),
                    new GameText("Use Ladder Down: ", 0, 3, TypeText.NotSelected, GameState.ChooseKey, Controls.Down),
                    new GameText("Go Right: ", 0, 4, TypeText.NotSelected, GameState.ChooseKey, Controls.Right),
                    new GameText("Go Left: ", 0, 5, TypeText.NotSelected, GameState.ChooseKey, Controls.Left),
                    new GameText("To Dig: ", 0, 6, TypeText.NotSelected, GameState.ChooseKey, Controls.Dig),
                    new GameText("Reset", 0, 8, TypeText.NotSelected, GameState.Reset),
                    new GameText("Back to Menu", 0, 10, TypeText.NotSelected, GameState.BackMain)] },

                 { GameState.Pause, [
                    new GameText("Paused", 0, 0, TypeText.NotSelectable),
                    new GameText("1. Continue", 0, 1, TypeText.Selected, GameState.ContinueGame),
                    new GameText("2. Save", 0, 2, TypeText.NotSelected, GameState.Save),
                    new GameText("3. Back Menu", 0, 3, TypeText.NotSelected, GameState.BackMain)] },

                { GameState.Win, [new GameText("You Win", 0, 0, TypeText.NotSelectable)] },

                { GameState.Lose, [
                    new GameText("You Lose", 0, 0, TypeText.NotSelectable),
                    new GameText("Retry", 0, 2, TypeText.Selected, GameState.Retry),
                    new GameText("Back to Menu", 0, 3, TypeText.NotSelected, GameState.BackMain)] }
            };

        public void DrawMenu(GameState gameState)
        {
            Console.SetCursorPosition(0, 0);

            GameState tempGameState = gameState;
            if (gameState == GameState.ChooseKey)
            {
                tempGameState = GameState.Settings;
            }

            if (Menus.ContainsKey(tempGameState))
            {
                foreach (var item in Menus[tempGameState])
                {
                    DrawText(item, item.Text.Length, gameState);
                    
                    if (item.TypeText == TypeText.Selected)
                    {
                        if (gameState == GameState.ChooseKey)
                        {
                            ChooseKey(item, gameState);
                        } else
                        {
                            DrawArrows(item, gameState);
                        }
                    } else
                    {
                        DrawEmptyArrows(item);
                    }
                }
            }
        }

        public void DrawSettings(GameState gameState)
        {
            Console.SetCursorPosition(0, 0);

            var selection = new Dictionary<string, ConsoleKey?>(){
                { "Use Ladder Up: ", Player.ConsoleControls[Controls.Up] },
                { "Use Ladder Down: ", Player.ConsoleControls[Controls.Down] },
                { "Go Right: ", Player.ConsoleControls[Controls.Right] },
                { "Go Left: ", Player.ConsoleControls[Controls.Left] },
                { "To Dig: ", Player.ConsoleControls[Controls.Dig] }
            };

            int index = 0;
            foreach (var item in Menus[GameState.Settings])
            {
                if (item.Y != 0 && item.Y != 8 && item.Y != 10)
                {
                    if (index + 2 == item.Y)
                    {
                        item.Text = selection.ElementAt(index).Key + selection.ElementAt(index).Value;
                    }
                    index++;
                }
            }

            DrawMenu(gameState);
        }

        public void DrawArrows(GameText item, GameState gameState)
        {
            int y = item.Y;
            int startX = item.X;
            int endX = startX + item.Text.Length + 2;

            var right = new GameText(" <", endX, y, TypeText.Selected);

            DrawText(right, item.Text.Length + 4);

            Console.SetCursorPosition(startX, y);
        }

        private readonly Dictionary<UnitType, ConsoleGameSprite> symbol_list_ =
            new()
            {
                { UnitType.Gold, new('@', ConsoleColor.Yellow) },
                { UnitType.Ladder, new('|', ConsoleColor.DarkCyan) },
                { UnitType.Teleport, new('O', ConsoleColor.Cyan) },
                { UnitType.Floor, new('#', ConsoleColor.Green) },
                { UnitType.Empty, new(' ') },
                { UnitType.DigFloor, new(' ') }
            };

        private readonly Dictionary<PlayerState, ConsoleGameSprite> player_states_ =
            new()
            {
                { PlayerState.Left, new('<', ConsoleColor.Yellow) },
                { PlayerState.Right, new('>', ConsoleColor.Yellow) },
                { PlayerState.Climb, new('I', ConsoleColor.Yellow) },
                { PlayerState.Fall, new('I', ConsoleColor.Yellow) }
            };

        private void DrawEmptyArrows(GameText item)
        {
            int y = item.Y;
            int startX = item.X;
            int endX = startX + item.Text.Length + 2;

            var right = new GameText("  ", endX, y, TypeText.Selected);

            DrawText(right, item.Text.Length + 4);

            Console.SetCursorPosition(startX, y);
        }

        private void ChooseKey(GameText item, GameState gameState)
        {
            int y = item.Y;
            int startX = item.X;
            int endX = startX + item.Text.Length + 2;

            var right = new GameText(" - Choose the key", endX, y, TypeText.Selected);

            DrawText(right, item.Text.Length + 4, gameState);

            Console.SetCursorPosition(startX, y);
        }
    }
}

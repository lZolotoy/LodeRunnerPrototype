
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using static SFML.Window.Keyboard;

namespace CoreLogic
{
    internal class SFMLDrawStrategy : IDrawStrategy
    {
        public SFMLDrawStrategy(RenderWindow renderWindow)
        {
            window_ = renderWindow;
        }

        public void DrawUnit(Unit unit)
        {
            if (units_list_.ContainsKey(unit.Type))
            {
                units_list_[unit.Type].Sprite.Position = new Vector2f(unit.X, unit.Y);
                window_.Draw(units_list_[unit.Type].Sprite);
            }
        }

        public void DrawEnemy(Enemy enemy, GameField field)
        {
            if (enemy.IsSpawned && enemy_states_.ContainsKey(enemy.EnemyState))
            {
                enemy_states_[enemy.EnemyState].Sprite.Position = new Vector2f
                (
                    enemy.X * SFMLGameSprite.RequiredSizeX + window_.Size.X / 2 - field.SizeX * SFMLGameSprite.RequiredSizeX / 2,
                    enemy.Y * SFMLGameSprite.RequiredSizeY + window_.Size.Y / 2 - field.SizeY * SFMLGameSprite.RequiredSizeY / 2
                );
                window_.Draw(enemy_states_[enemy.EnemyState].Sprite);
            }
        }

        public void DrawPlayer(Player player, GameField field)
        {
            if (player_states_.ContainsKey(player.PlayerState))
            {
                player_states_[player.PlayerState].Sprite.Position = new Vector2f
                (
                    player.X * SFMLGameSprite.RequiredSizeX + window_.Size.X / 2 - field.SizeX * SFMLGameSprite.RequiredSizeX / 2,
                    player.Y * SFMLGameSprite.RequiredSizeY + window_.Size.Y / 2 - field.SizeY * SFMLGameSprite.RequiredSizeY / 2
                );
                window_.Draw(player_states_[player.PlayerState].Sprite);
            }
        }

        public void DrawField(GameField field)
        {
            for (int i = 0; i < field.SizeY; i++)
            {
                for (int j = 0; j < field.SizeX; j++)
                {
                    if (units_list_.ContainsKey(field[i, j].Type))
                    {
                        units_list_[field[i, j].Type].Sprite.Position = new Vector2f
                        (
                            field[i, j].X * SFMLGameSprite.RequiredSizeX + window_.Size.X / 2 - field.SizeX * SFMLGameSprite.RequiredSizeX / 2,
                            field[i, j].Y * SFMLGameSprite.RequiredSizeY + window_.Size.Y / 2 - field.SizeY * SFMLGameSprite.RequiredSizeY / 2
                        );
                        window_.Draw(units_list_[field[i, j].Type].Sprite);
                    }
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
            string text = "";

            foreach (var n in level.CollectedCoins.ToString())
            {
                if (symbol_list_.ContainsKey(n))
                {
                    text += n;
                }
            }

            text += '/';

            foreach (var n in level.Field.AllCoins.ToString())
            {
                if (symbol_list_.ContainsKey(n))
                {
                    text += n;
                }
            }

            var interfaceText = new GameText(text, 0, 1, TypeText.NotSelectable);

            DrawText(interfaceText, interfaceText.Text.Length);
        }

        public Dictionary<GameState, GameText[]> Menus { get; set; } =
            new()
            {
                { GameState.MainMenu, [
                    new GameText("@LodeRunnerLogotype", 0, 1), 
                    new GameText("New Game", 0, 6, TypeText.Selected, GameState.MenuLevels),
                    new GameText("Continue", 0, 8, TypeText.NotSelected, GameState.ContinueSavedGame),
                    new GameText("Instruction", 0, 10, TypeText.NotSelected, GameState.Instruction), 
                    new GameText("Settings", 0, 12, TypeText.NotSelected, GameState.Settings), 
                    new GameText("Exit", 0, 14, TypeText.NotSelected, GameState.CloseSession)] },

                { GameState.MenuLevels, [
                    new GameText("Choose Levels", 0, 2),
                    new GameText("Level 1", 0, 6, TypeText.Selected, GameState.Level1), 
                    new GameText("Level 2", 0, 8, TypeText.NotSelected, GameState.Level2), 
                    new GameText("Level 3", 0, 10, TypeText.NotSelected, GameState.Level3), 
                    new GameText("Back to Menu", 0, 13, TypeText.NotSelected, GameState.BackMain)] },

                { GameState.Instruction, [
                    new GameText("Instruction", 0, 1), 
                    new GameText("You can", 0, 4), 
                    new GameText("Use Ladder Up", 0, 5), 
                    new GameText("Use Ladder Down", 0, 6), 
                    new GameText("Go Right", 0, 7), 
                    new GameText("Go Right", 0, 8), 
                    new GameText("To Dig", 0, 9), 
                    new GameText("Esc To Exit", 0, 11), 
                    new GameText("Up. Down. Enter. is Menu Interaction", 0, 12), 
                    new GameText("Back to Menu", 0, 14, TypeText.Selected, GameState.BackMain)] },

                { GameState.Settings, [
                    new GameText("Keyboard Settings", 0, 1),
                    new GameText("Use Ladder Up", 0, 5, TypeText.Selected, GameState.ChooseKey, Controls.Up), 
                    new GameText("Use Ladder Down", 0, 6, TypeText.NotSelected, GameState.ChooseKey, Controls.Down), 
                    new GameText("Go Right", 0, 7, TypeText.NotSelected, GameState.ChooseKey, Controls.Right), 
                    new GameText("Go Left", 0, 8, TypeText.NotSelected, GameState.ChooseKey, Controls.Left),
                    new GameText("To Dig", 0, 9, TypeText.NotSelected, GameState.ChooseKey, Controls.Dig), 
                    new GameText("Reset", 0, 12, TypeText.NotSelected, GameState.Reset),
                    new GameText("Back to Menu", 0, 14, TypeText.NotSelected, GameState.BackMain)] },

                 { GameState.Pause, [
                    new GameText("Paused", 0, 2),
                    new GameText("Continue", 0, 6, TypeText.Selected, GameState.ContinueGame),
                    new GameText("Save", 0, 8, TypeText.NotSelected, GameState.Save),
                    new GameText("Back Menu", 0, 10, TypeText.NotSelected, GameState.BackMain)] },

                { GameState.Win, [new GameText("You Win", 0, 2)] },

                { GameState.Lose, [
                    new GameText("You Lose", 0, 2),
                    new GameText("Retry", 0, 6, TypeText.Selected, GameState.Retry),
                    new GameText("Back to Menu", 0, 8, TypeText.NotSelected, GameState.BackMain)] }
            };

        public void DrawText(GameText gameText, int length, GameState? gameState = null)
        {
            int lineX = 0;
            gameText.Text = gameText.Text.ToUpper();
            for (int i = 0; i < gameText.Text.Length; i++)
            {
                char x = gameText.Text[i];

                if (symbol_list_.ContainsKey(x))
                {
                    symbol_list_[x].Sprite.Position = new Vector2f
                    (
                        gameText.X * VisualSprite.RequiredSizeX + lineX * VisualSprite.RequiredSizeX + window_.Size.X / 2 - length * VisualSprite.RequiredSizeX / 2,
                        gameText.Y * VisualSprite.RequiredSizeY
                    );
                    if (gameText.TypeText == TypeText.Selected)
                    {
                        if ((GameLoop.IsUsedSave && gameText.Function == GameState.Save) || gameState == GameState.ChooseKey)
                        {
                            symbol_list_[x].Sprite.Color = Color.Yellow;
                        }
                        else if (!GameLoop.ContinueGame && gameText.Function == GameState.ContinueSavedGame)
                        {
                            symbol_list_[x].Sprite.Color = new Color(128, 128, 128);
                        }
                        else
                        {
                            symbol_list_[x].Sprite.Color = Color.Green;
                        }
                    }
                    else
                    {
                        if (!GameLoop.ContinueGame && gameText.Function == GameState.ContinueSavedGame)
                        {
                            symbol_list_[x].Sprite.Color = new Color(128, 128, 128);
                        }
                        else if (GameLoop.IsUsedSave && gameText.Function == GameState.Save)
                        {
                            symbol_list_[x].Sprite.Color = Color.Yellow;
                        }
                        else
                        {
                            symbol_list_[x].Sprite.Color = Color.White;
                        }
                    }

                    window_.Draw(symbol_list_[x].Sprite);
                }
                lineX++;

                if (x == '@')
                {
                    break;
                }
            }
        }

        public void DrawMenu(GameState gameState)
        {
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
                        DrawArrows(item, gameState);
                    }
                }
            }
        }

        public void DrawArrows(GameText item, GameState gameState)
        {
            int y = item.Y;
            int startX = item.X;
            int endX = item.X + item.Text.Length + 2;

            var left = new GameText("> ", startX, y, TypeText.Selected);
            var right = new GameText(" <", endX, y, TypeText.Selected);

            DrawText(left, item.Text.Length + 4, gameState);
            DrawText(right, item.Text.Length + 4, gameState);
        }

        public void DrawSettings(GameState gameState)
        {
            var selection = new Dictionary<string, Key?>(){
                { "Use Ladder Up / ", Player.SFMLControls[Controls.Up] },
                { "Use Ladder Down / ", Player.SFMLControls[Controls.Down] },
                { "Go Right / ", Player.SFMLControls[Controls.Right] },
                { "Go Left / ", Player.SFMLControls[Controls.Left] },
                { "To Dig / ", Player.SFMLControls[Controls.Dig] }
            };

            int index = 0;
            foreach (var item in Menus[GameState.Settings])
            {
                if (item.Y != 1 && item.Y != 12 && item.Y != 14)
                {
                    if (index + 5 == item.Y)
                    {
                        item.Text = selection.ElementAt(index).Key + selection.ElementAt(index).Value;
                    }
                    index++;
                }
            }

            DrawMenu(gameState);
        }

        private readonly RenderWindow window_;

        private readonly Dictionary<UnitType, SFMLGameSprite> units_list_ =
            new()
            {
                { UnitType.Floor, new("images/elements.png", new IntRect(199, 71, 9, 17)) },
                { UnitType.Gold, new("images/elements.png", new IntRect(71, 79, 9, 9)) },
                { UnitType.Ladder, new("images/elements.png", new IntRect(40, 71, 8, 17)) },
                { UnitType.Teleport, new("images/elements.png", new IntRect(167, 81, 9, 6)) },
            };

        private readonly Dictionary<PlayerState, SFMLGameSprite> player_states_ =
            new()
            {
                { PlayerState.Left, new("images/elements.png", new IntRect(8, 10, 8, 13), new Color(34, 139, 34)) },
                { PlayerState.Right, new("images/elements.png", new IntRect(55, 10, 8, 14), new Color(34, 139, 34)) },
                { PlayerState.Climb, new("images/elements.png", new IntRect(87, 10, 8, 14), new Color(34, 139, 34)) },
                { PlayerState.Fall, new("images/elements.png", new IntRect(167, 10, 9, 14), new Color(34, 139, 34)) }
            };

        private readonly Dictionary<EnemyState, SFMLGameSprite> enemy_states_ =
            new()
            {
                { EnemyState.Left, new("images/elements.png", new IntRect(8, 10, 8, 13), Color.Red) },
                { EnemyState.Right, new("images/elements.png", new IntRect(55, 10, 8, 14), Color.Red) },
                { EnemyState.Climb, new("images/elements.png", new IntRect(87, 10, 8, 14), Color.Red) },
                { EnemyState.Fall, new("images/elements.png", new IntRect(167, 10, 9, 14), Color.Red) }

            };

        private readonly Dictionary<char, VisualSprite> symbol_list_ =
            new()
            {
                { 'A', new("images/elements.png", new IntRect(7, 32, 9, 9)) },
                { 'B', new("images/elements.png", new IntRect(23, 32, 9, 9)) },
                { 'C', new("images/elements.png", new IntRect(39, 32, 9, 9)) },
                { 'D', new("images/elements.png", new IntRect(55, 32, 9, 9)) },
                { 'E', new("images/elements.png", new IntRect(71, 32, 9, 9)) },
                { 'F', new("images/elements.png", new IntRect(87, 32, 9, 9)) },
                { 'G', new("images/elements.png", new IntRect(103, 32, 9, 9)) },
                { 'H', new("images/elements.png", new IntRect(119, 32, 9, 9)) },
                { 'I', new("images/elements.png", new IntRect(133, 32, 9, 9)) },
                { 'J', new("images/elements.png", new IntRect(151, 32, 9, 9)) },
                { 'K', new("images/elements.png", new IntRect(167, 32, 9, 9)) },
                { 'L', new("images/elements.png", new IntRect(183, 32, 9, 9)) },
                { 'M', new("images/elements.png", new IntRect(199, 32, 9, 9)) },
                { 'N', new("images/elements.png", new IntRect(215, 32, 9, 9)) },
                { 'O', new("images/elements.png", new IntRect(231, 32, 9, 9)) },
                                                                          
                { 'P', new("images/elements.png", new IntRect(247, 32, 9, 9)) },
                { 'Q', new("images/elements.png", new IntRect(263, 32, 9, 9)) },
                { 'R', new("images/elements.png", new IntRect(279, 32, 9, 9)) },
                { 'S', new("images/elements.png", new IntRect(295, 32, 9, 9)) },
                { 'T', new("images/elements.png", new IntRect(311, 32, 9, 9)) },
                { 'U', new("images/elements.png", new IntRect(327, 32, 9, 9)) },
                { 'V', new("images/elements.png", new IntRect(343, 32, 9, 9)) },

                { 'W', new("images/elements.png", new IntRect(7, 48, 9, 9)) },
                { 'X', new("images/elements.png", new IntRect(23, 48, 9, 9)) },
                { 'Y', new("images/elements.png", new IntRect(39, 48, 9, 9)) },
                { 'Z', new("images/elements.png", new IntRect(55, 48, 9, 9)) },

                { '.', new("images/elements.png", new IntRect(247, 48, 9, 9)) },
                { '/', new("images/elements.png", new IntRect(295, 48, 9, 9)) },
                { '<', new("images/elements.png", new IntRect(262, 48, 9, 9)) },
                { '>', new("images/elements.png", new IntRect(278, 48, 9, 9)) },

                { '0', new("images/elements.png", new IntRect(88, 48, 8, 8)) },
                { '1', new("images/elements.png", new IntRect(104, 48, 8, 8)) },
                { '2', new("images/elements.png", new IntRect(119, 48, 8, 8)) },
                { '3', new("images/elements.png", new IntRect(136, 48, 8, 8)) },
                { '4', new("images/elements.png", new IntRect(152, 48, 8, 8)) },
                { '5', new("images/elements.png", new IntRect(168, 48, 8, 8)) },
                { '6', new("images/elements.png", new IntRect(184, 48, 8, 8)) },
                { '7', new("images/elements.png", new IntRect(200, 48, 8, 8)) },
                { '8', new("images/elements.png", new IntRect(216, 48, 8, 8)) },
                { '9', new("images/elements.png", new IntRect(232, 48, 8, 8)) },

                { '@', new("images/elements.png", new IntRect(7, 123, 169, 22), 5, 5) }
            };
    }
}

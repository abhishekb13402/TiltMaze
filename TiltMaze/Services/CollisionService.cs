using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiltMaze.Models;

namespace TiltMaze.Services
{

    public class CollisionService
    {
        public bool CheckCollision(double playerX, double playerY, double playerSize, MazeWall wall)
        {
            return playerX < wall.X + wall.Width &&
                   playerX + playerSize > wall.X &&
                   playerY < wall.Y + wall.Height &&
                   playerY + playerSize > wall.Y;
        }

        public bool CheckGoalCollision(double playerX, double playerY, double playerSize, Goal goal)
        {
            return playerX < goal.X + goal.Width &&
                   playerX + playerSize > goal.X &&
                   playerY < goal.Y + goal.Height &&
                   playerY + playerSize > goal.Y;
        }
    }
}

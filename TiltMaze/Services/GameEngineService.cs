using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TiltMaze.Models;

namespace TiltMaze.Services
{

    public class GameEngineService
    {
        // Player Object
        public Player Player { get; set; } = new()
        {
            X = 50,
            Y = 50
        };

        // Maze Walls List
        public List<MazeWall> Walls { get; set; } = new();

        public Goal Goal { get; set; } = new();

        public void InitializeMaze()
        {
            Walls.Clear();

            // Top Wall
            Walls.Add(new MazeWall
            {
                X = 0,
                Y = 0,
                Width = 350,
                Height = 20
            });

            // Left Wall
            Walls.Add(new MazeWall
            {
                X = 0,
                Y = 0,
                Width = 20,
                Height = 700
            });

            // Right Wall
            Walls.Add(new MazeWall
            {
                X = 330,
                Y = 0,
                Width = 20,
                Height = 700
            });

            // Bottom Wall
            Walls.Add(new MazeWall
            {
                X = 0,
                Y = 680,
                Width = 350,
                Height = 20
            });

            // Middle Vertical Wall
            Walls.Add(new MazeWall
            {
                X = 100,
                Y = 150,
                Width = 20,
                Height = 300
            });

            // Horizontal Wall
            Walls.Add(new MazeWall
            {
                X = 100,
                Y = 150,
                Width = 150,
                Height = 20
            });

            // Goal Position
            Goal = new Goal
            {
                X = 260,
                Y = 590,
                Width = 50,
                Height = 50
            };
        }

        public void UpdatePlayerPosition(double sensorX, double sensorY)
        {
            Player.X -= sensorX * Player.Speed;

            Player.Y += sensorY * Player.Speed;

            // Boundary Limits
            if (Player.X < 0)
                Player.X = 0;

            if (Player.Y < 0)
                Player.Y = 0;

            if (Player.X > 310)
                Player.X = 310;

            if (Player.Y > 640)
                Player.Y = 640;
        }
    }
}

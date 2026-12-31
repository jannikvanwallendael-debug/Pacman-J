using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace PacMan
{
    public class Maze
    {
        private const int TileSize = 24;

        private const int SourceTileSize = 4;
        private Texture2D _mazeTexture;
        private Vector2 _origin;
        private Texture2D _pixel;

        public List<MazeTile> Tiles { get; private set; }
        public List<Wall> Walls { get; private set; }
        public List<Pellet> Pellets { get; private set; }
        private readonly List<Point> _portals = new();

        private string[] _map =
        {
            "###################",
            "#o.......#.......o#",
            "#.##.###.#.###.##.#",
            "#.##.###.#.###.##.#",
            "#.................#",
            "#.##.#.#####.#.##.#",
            "#....#...#...#....#",
            "####.###.#.###.####",
            "####.#.......#.####",
            "####.#.#...#.#.####",
            "P......#####......P",
            "####.#.......#.####",
            "####.#.#####.#.####",
            "#........#........#",
            "#.##.###.#.###.##.#",
            "#..#...........#..#",
            "##.#.#.#####.#.#.##",
            "#....#...#...#....#",
            "#.######.#.######.#",
            "#o...............o#",
            "###################"
        };

        public Maze(Texture2D mazeTexture, Texture2D pixel, Vector2 origin)
        {
            _mazeTexture = mazeTexture;
            _origin = origin;
            _pixel = pixel;

            Tiles = new List<MazeTile>();
            Walls = new List<Wall>();
            Pellets = new List<Pellet>();

            CreateMap();
        }

        private void CreateMap()
        {
            for (int y = 0; y < _map.Length; y++)
            {
                for (int x = 0; x < _map[y].Length; x++)
                {
                    Vector2 position = new Vector2(_origin.X + x * TileSize, _origin.Y + y * TileSize);
                    Rectangle sourceBounds = new Rectangle(x * SourceTileSize, y * SourceTileSize, SourceTileSize, SourceTileSize);

                    if (_map[y][x] == '#')
                    {
                        Wall wall = new Wall(position, TileSize, _mazeTexture, sourceBounds);
                        Tiles.Add(wall);
                        Walls.Add(wall);
                    }
                    else if (_map[y][x] == 'P')
                    {
                        PortalTile portal = new PortalTile(position, _mazeTexture, sourceBounds);
                        Tiles.Add(portal);
                        _portals.Add(new Point(x, y));
                    }
                    else
                    {
                        Tiles.Add(new FloorTile(position, _mazeTexture, sourceBounds));

                        if (_map[y][x] == '.')
                            Pellets.Add(new NormalPellet(position + new Vector2(9, 9), _pixel));
                        else if (_map[y][x] == 'o')
                            Pellets.Add(new SpecialPellet(position + new Vector2(6, 6), _pixel));
                    }
                }
            }
        }

        public Vector2 GetTilePosition(int x, int y, int width, int height)
        {
            return new Vector2( _origin.X + x * TileSize + (TileSize - width) / 2f, _origin.Y + y * TileSize + (TileSize - height) / 2f);
        }

        public bool IsAlignedX(Vector2 position, int width)
        {
            float center = position.X + width / 2f;
            float tile = (center - _origin.X) / TileSize - 0.5f;

            // Use a smaller tolerance than Pac-Man's movement per frame.
            return Math.Abs(tile - Math.Round(tile)) * TileSize < 1f;
        }

        public bool IsAlignedY(Vector2 position, int height)
        {
            float center = position.Y + height / 2f;
            float tile = (center - _origin.Y) / TileSize - 0.5f;

            // Use a smaller tolerance than Pac-Man's movement per frame.
            return Math.Abs(tile - Math.Round(tile)) * TileSize < 1f;
        }

        public bool IsAtTileCenter(Vector2 position, int width, int height)
        {
            return IsAlignedX(position, width) && IsAlignedY(position, height);
        }

        public Vector2 SnapX(Vector2 position, int width)
        {
            float center = position.X + width / 2f;
            float tile = (center - _origin.X) / TileSize - 0.5f;

            position.X = _origin.X + ((float)Math.Round(tile) + 0.5f) * TileSize - width / 2f;

            return position;
        }

        public Vector2 SnapY(Vector2 position, int height)
        {
            float center = position.Y + height / 2f;
            float tile = (center - _origin.Y) / TileSize - 0.5f;

            position.Y = _origin.Y + ((float)Math.Round(tile) + 0.5f) * TileSize - height / 2f;

            return position;
        }

        public Vector2 SnapToGrid(Vector2 position, int width, int height)
        {
            position = SnapX(position, width);
            position = SnapY(position, height);

            return position;
        }

        public bool IsCollidingWithWall(GameObject gameObject)
        {
            foreach (Wall wall in Walls)
            {
                if (gameObject.IsCollidingWith(wall))
                    return true;
            }

            return false;
        }
        public bool TryTeleport(ref Vector2 position, int width, int height, Vector2 direction)
        {
            if (_portals.Count < 2 || direction.X == 0f)
                return false;

            Vector2 center = position + new Vector2(width / 2f, height / 2f);

            float leftBoundary = _origin.X;
            float rightBoundary = _origin.X + _map[0].Length * TileSize;

            Point? destination = null;

            // Pac-Man exits through the left portal.
            if (direction.X < 0f && center.X < leftBoundary)
            {
                foreach (Point portal in _portals)
                {
                    if (portal.X > 0)
                    {
                        destination = portal;
                        break;
                    }
                }
            }

            // Pac-Man exits through the right portal.
            if (direction.X > 0f && center.X > rightBoundary)
            {
                foreach (Point portal in _portals)
                {
                    if (portal.X == 0)
                    {
                        destination = portal;
                        break;
                    }
                }
            }

            if (!destination.HasValue)
                return false;

            Point destinationTile = destination.Value;

            position = GetTilePosition(destinationTile.X, destinationTile.Y, width, height);

            return true;
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            foreach (MazeTile tile in Tiles)
                tile.Draw(spriteBatch);

            foreach (Pellet pellet in Pellets)
            {
                if (pellet.IsActive)
                    pellet.Draw(spriteBatch);
            }
        }
    }
}

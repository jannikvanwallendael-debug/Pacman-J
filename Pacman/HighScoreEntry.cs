using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace PacMan
{
    public class HighScoreEntry
    {
        public string Name { get; set; } = "";
        public int Score { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }

}

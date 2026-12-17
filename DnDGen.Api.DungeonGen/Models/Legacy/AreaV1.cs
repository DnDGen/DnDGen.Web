using DnDGen.DungeonGen.Models;

namespace DnDGen.Api.DungeonGen.Models.Legacy
{
    public class AreaV1
    {
        public ContentsV1 Contents { get; set; } = new();
        public IEnumerable<string> Descriptions { get; set; } = [];
        public int Length { get; set; }
        public int Width { get; set; }
        public string Type { get; set; } = string.Empty;

        public static AreaV1 From(Area area)
        {
            var contents = ContentsV1.From(area.Contents);

            return new AreaV1
            {
                Contents = contents,
                Descriptions = area.Descriptions,
                Length = area.Length,
                Width = area.Width,
                Type = area.Type,
            };
        }
    }
}

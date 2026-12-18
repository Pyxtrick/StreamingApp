using StreamingApp.Domain.Entities.Dtos.Twitch;

namespace StreamingApp.Domain.Entities.Dtos;

public class PinDto(
    int posX,
    int posY,
    bool flip,
    int rotation,
    int size,
    EmoteSetDto emote)
{
    public int PosX { get; set; } = posX;
    public int PosY { get; set; } = posY;
    public bool Flip { get; set; } = flip;
    public int Rotation { get; set; } = rotation;
    public int Size { get; set; } = size;
    public EmoteSetDto Emote { get; set; } = emote;
}

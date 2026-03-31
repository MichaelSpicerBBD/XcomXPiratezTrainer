namespace XcomXPiratezTrainer.Models;

public class SaveGame
{
    public SaveHeader Header { get; set; } = new();
    public SaveData Data { get; set; } = new();
}

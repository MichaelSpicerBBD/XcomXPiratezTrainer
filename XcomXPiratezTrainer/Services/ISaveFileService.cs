using XcomXPiratezTrainer.Models;

namespace XcomXPiratezTrainer.Services;

public interface ISaveFileService
{
    SaveGame Load(string filePath);
    void Save(SaveGame saveGame, string filePath);
}

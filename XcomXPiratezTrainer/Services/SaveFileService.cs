using System.IO;
using XcomXPiratezTrainer.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace XcomXPiratezTrainer.Services;

public class SaveFileService : ISaveFileService
{
    private readonly IDeserializer _deserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    private readonly ISerializer _serializer = new SerializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .Build();

    public SaveGame Load(string filePath)
    {
        var content = File.ReadAllText(filePath).Replace("\r\n", "\n");
        var separatorIndex = content.IndexOf("\n---\n");

        if (separatorIndex < 0)
            throw new InvalidOperationException("Save file does not contain expected YAML document separator.");

        var headerYaml = content[..separatorIndex];
        var dataYaml = content[(separatorIndex + 5)..]; // skip past "\n---\n"

        var header = _deserializer.Deserialize<SaveHeader>(headerYaml);
        var data = _deserializer.Deserialize<SaveData>(dataYaml);

        return new SaveGame { Header = header, Data = data };
    }

    public void Save(SaveGame saveGame, string filePath)
    {
        var headerYaml = _serializer.Serialize(saveGame.Header);
        var dataYaml = _serializer.Serialize(saveGame.Data);

        var combined = headerYaml + "---\n" + dataYaml;
        File.WriteAllText(filePath, combined);
    }
}

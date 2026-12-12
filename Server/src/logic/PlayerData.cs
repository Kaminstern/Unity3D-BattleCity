namespace Server;

public class PlayerData
{
    // 金币
    public int Coin { get; set; } = 0;
    // 记事本
    public string Text { get; set; } = "new text";
    // 胜场数
    public int Win { get; set; } = 0;
    // 败场数
    public int Lost { get; set; } = 0;
}
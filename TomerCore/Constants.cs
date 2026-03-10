namespace TomerCore;

public static class Consts
{
    public const string PREFIX = "\x06[\x02TomerCore\x06]\x01 ";

    public const string ADMIN_FLAG = "@css/generic";
    public const string CHAT_FLAG = "@css/chat";

    public static string PrefixedMessage(string message)
    {
        return $"{PREFIX}{message}";
    }
}


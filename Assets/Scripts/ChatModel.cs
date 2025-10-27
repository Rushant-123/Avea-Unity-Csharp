using System;

[Serializable]
public class ChatMessage
{
    public string speaker;
    public string text;
    public string timestamp;
    public string speakingTo;    // ← newly added field
}

[Serializable]
public class ChatSession
{
    public string sessionId;
    public ChatMessage[] messages;
}

[Serializable]
public class HistoryResponse
{
    public string userId;
    public ChatSession[] sessions;
}

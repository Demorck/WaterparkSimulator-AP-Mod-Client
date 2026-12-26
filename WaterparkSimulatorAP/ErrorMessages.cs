namespace WaterparkArchipelago;

public static class ErrorMessages
{
    public static string FAILED_TO_PARSE_INTERNAL_ID = "Failed to parse this internal id {0}";


    public static string CreateErrorMessage(string messageKey, string[] args)
    {
        var c = 0;
        var lastMessage = messageKey;
        foreach (var s in args)
        {
            var key = $"{{{c}}}";
            messageKey = messageKey.Replace(key, s);
            if (messageKey == lastMessage) break;
            lastMessage = messageKey;
            c++;
        }
        
        return messageKey;
    }
}
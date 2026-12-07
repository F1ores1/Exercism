public static class SecretHandshake
{
    public static string[] Commands(int commandValue)
    {
        List<string> handshake = new();
        string binary = Convert.ToString(commandValue, 2).PadLeft(5, '0'); ;
        
        var length = binary.Length;

        if (binary[length - 1] == '1')
            handshake.Add("wink");

        if (binary[length - 2] == '1')
            handshake.Add("double blink");

        if (binary[length - 3] == '1')
            handshake.Add("close your eyes");

        if (binary[length - 4] == '1')
            handshake.Add("jump");

        if (binary[length - 5] == '1')
            handshake.Reverse();

        return handshake.ToArray();
    }
}

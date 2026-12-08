namespace Common.Communication
{
    public enum Operation
    {
        // klijent -> server
        Povezi,
        Pogodi,

        // server -> klijent (server šalje sam)
        Kraj
    }
}

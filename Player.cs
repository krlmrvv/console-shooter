class Player
{

    public int x { get; set; }
    public int y { get; set; }
    public string symbol { get; set; }
    public string direction { get; set; }

    public Player(int startX, int startY, string symbol = "@", string direction = "RIGHT")
    {
        x = startX;
        y = startY;
        this.symbol = symbol;
        this.direction = direction;
    }
}
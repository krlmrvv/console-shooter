class Bullet
{
    public int x { get; set; }
    public int y { get; set; }
    public string _symbol { get; set; }
    public string _direction { get; set; }
    public Bullet(int startX, int startY, string direction, string symbol = "*")
    {
        x = startX;
        y = startY;
        _symbol = symbol;
        _direction = direction;
    }
}
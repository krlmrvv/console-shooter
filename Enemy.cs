class Enemy
{
    public int x;
    public int y;
    public string symbol;

    public Enemy(int startX, int startY, string enemySymbol = "E")
    {
        x = startX;
        y = startY;
        symbol = enemySymbol;
    }
}
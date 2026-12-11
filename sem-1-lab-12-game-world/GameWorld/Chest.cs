namespace GameReplay;

public sealed class Chest : GameObject
{
    private bool _isOpen = false;
    
    public Chest(int x, int y) : base(x, y){}
    
    public override char MapSymbol
    {
        get
        {
            if (_isOpen)
            {
                return 'c';
            }
            else
            {
                return 'C';

            }
        }
    }

    public override string Interact(Player player)
    {
        if (_isOpen)
        {
            return "Сундук уже открыт";
        }
        else
        {
            _isOpen = true;
            return "Сундук открыт";
        }
    }
}
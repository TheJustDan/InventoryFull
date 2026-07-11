public abstract class Item
{
    public string Name { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
    public Bitmap Texture { get; set; }
    public bool IsOnGround { get; set; } = true;
    public RectangleF Hitbox => new RectangleF(X, Y, Texture.Width * 2f, Texture.Height * 2f);
    public static string EquippedWeapon { get; set; } = "None";
    public static string EquippedArmor { get; set; } = "None";

    public abstract string Description { get; }

    public Item(string name, float x, float y, Bitmap texture)
    {
        Name = name;
        X = x;
        Y = y;
        Texture = texture;
    }

    public void Draw(Graphics g)
    {
        if (IsOnGround && Texture != null)
        {
            g.DrawImage(Texture, X, Y, Texture.Width * 3f, Texture.Height * 3f);
        }
    }



    public abstract void Use();

    public virtual void Drop(float playerX, float playerY)
    {
        IsOnGround = true;
        X = playerX;
        Y = playerY + 30; 
    }
}
using System.Drawing;

public class Player
{
    public float X { get; set; } = 200;
    public float Y { get; set; } = 200;

    public int Direction { get; set; } = 0;
    public int Frame { get; set; } = 0;
    public float Speed { get; set; } = 4.0f;
    public bool IsMoving { get; set; } = false;

    public void UpdateAnimation()
    {
        if (IsMoving)
        {
            Frame = (Frame + 1) % 4;
        }
        else
        {
            Frame = 0;
        }
    }

    public void Draw(Graphics g, Bitmap spriteSheet)
    {
        if (spriteSheet == null) return;

        g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

        int frameWidth = spriteSheet.Width / 4;
        int frameHeight = spriteSheet.Height / 4;

        Rectangle srcRect = new Rectangle(Frame * frameWidth, Direction * frameHeight, frameWidth, frameHeight);

        Rectangle destRect = new Rectangle((int)X, (int)Y, (int)(frameWidth * 3.5f), (int)(frameHeight * 3.5f));

        g.DrawImage(spriteSheet, destRect, srcRect, GraphicsUnit.Pixel);
    }
}
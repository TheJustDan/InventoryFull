using InventoryFull;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryFull
{
    public class Chocolate : Item
    {
        public int HealAmount { get; set; } = 10;

        public Chocolate(float x, float y, Bitmap texture) : base("Chocolate", x, y, texture)
        {
        }
        public override string Description => "* Chocolate - +10 HP.\n* Very sweet chocolate bars.";

        public override void Use()
        {
            Form1.CurrentHP += HealAmount;

            if (Form1.CurrentHP > Form1.MaxHP)
            {
                Form1.CurrentHP = Form1.MaxHP;
            }

        }
    }
}
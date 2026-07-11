using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryFull
{
    public class Bandage : Item
    {
        public int DefensePower { get; set; } = 2;

        public Bandage(float x, float y, Bitmap texture) : base("Bandage", x, y, texture)
        {
        }

        public override string Description => "* Bandage - +2 DF.\n* Worn on the head.";

        public override void Use()
        {
            Item.EquippedArmor = this.Name;
        }
    }
}
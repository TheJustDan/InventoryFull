using System;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryFull
{
    public class Knife : Item
    {
        public int AttackPower { get; set; } = 20;

        public override string Description => "* An old knife - AT +20.\n* It looks rusty.";
        public Knife(float x, float y, Bitmap texture) : base("Broken Knife", x, y, texture)
        {
        }

        public override void Use()
        {
            Item.EquippedWeapon = this.Name;
        }
    }
}
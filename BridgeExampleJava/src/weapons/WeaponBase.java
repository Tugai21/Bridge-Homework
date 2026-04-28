package weapons;

import enchantments.IEnchantment;

public class WeaponBase {
    public IEnchantment enchantment;
    public IEnchantment getEnchantment()
    {
        return enchantment;
    }
    public void setEnchantment(IEnchantment enchantment)
    {
        this.enchantment = enchantment;
    }
    public void wield()
    {
        enchantment.applyEffect();
    }
}

package enchantments;

public class IceEnchantment implements IEnchantment {
    @Override
    public void applyEffect() {
        System.out.println("Applying ice damage.");
    }
}

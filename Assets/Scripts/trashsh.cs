public class TrashshPickup : PickupBase
{
    protected override void Desbloquear(NessStats ness) => ness.AddHealingItem(NessStats.HealingItemType.Pizza);
    protected override string Nombre() => "Pizza";
    protected override bool isTrash() => true;
}
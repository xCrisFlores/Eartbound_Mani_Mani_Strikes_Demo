public class TrashonnetPickup : PickupBase
{
    protected override void Desbloquear(NessStats ness) => ness.AddHealingItem(NessStats.HealingItemType.Hamburguesa);
    protected override string Nombre() => "Hamburguesa";
    protected override bool isTrash() => true;
}
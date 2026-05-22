public class TrashmoonPickup : PickupBase
{
    protected override void Desbloquear(NessStats ness) => ness.trashmoon = true;
    protected override string Nombre() => "Resortera bionica";
    protected override bool isTrash() => true;
}
public class GiftonnetPickup : PickupBase
{
    protected override void Desbloquear(NessStats ness) => ness.giftonnet = true;
    protected override string Nombre() => "Yo-yo";
    protected override bool isTrash() => false;
}
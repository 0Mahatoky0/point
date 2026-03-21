using Model;

namespace Service;
class CannonService
{
    public Cannon Cannon{get;}

    public CannonService(Cannon cannon)
    {
        Cannon = cannon;
    }
}
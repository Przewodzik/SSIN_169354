namespace lab_03.Classes;

public class MatchStep
{
    public int pay;
    public int pax;
    public double odl_min;
    public double miara;

    public MatchStep(int pay, int pax, double odl_min, double miara)
    {
        this.pay = pay;
        this.pax = pax;
        this.odl_min = odl_min;
        this.miara = miara;
    }
}

namespace GlassesProject.src;

public class ReadingGlasses : Glasses
{

    private double _lensStrength;

    private bool _groundGlass = false;


    public ReadingGlasses(string brand, int price, double lensStrength, bool groundGlass) : base(brand, price)
    {
        this._lensStrength = lensStrength;
        this._groundGlass = groundGlass;
        
    }



    public double GetStrength()
    {
        return  _lensStrength;
    }

    public bool GetGroundGlass(bool groundGlass)
    {
        if (groundGlass)
        {
            return "Dubbelslipat glas";
        }
        else
        {
            return "Enkelslipat glas";

        }
        
    }

    public override int CalculateFinalPrice()
    {

        if (_groundGlass == false)
        {
            return GetPrice();
        }

        else
        {
            return GetPrice() + 1500;
        }

        
    }

    public override string Description()
    {
        return ($"Märke: {this._brand}, Styrka: {this._lensStrength}, Slipnivå på glas: {GetGroundGlass()}, Slutgiltigt pris: {Pris: CalculateFinalPrice()}");
    }







    

}
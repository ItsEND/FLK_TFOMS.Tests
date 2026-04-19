using MIS.Model.Med;

namespace FLK_TFOMS.TESTS.Builders;

public sealed class KsgBuilder
{
    private readonly KsgKpg _ksg;

    public KsgBuilder()
    {
        _ksg = new KsgKpg(
            verksg: 1,
            ksgpg: 1,
            koefz: 1m,
            koefup: 1m,
            bztsz: 1000m,
            koefd: 1m,
            koefu: 1m,
            slk: 1)
        {
            N_KSG = "st36.001",
            N_KPGN = "1",
            DKK1 = "1",
            DKK2 = "1",
            IT_SL = 1000m
        };
    }

    public KsgBuilder WithId(int id)
    {
        _ksg.Id = id;
        return this;
    }

    public KsgBuilder WithNKsg(string nKsg)
    {
        _ksg.N_KSG = nKsg;
        return this;
    }

    public KsgBuilder WithVerKsg(int verKsg)
    {
        _ksg.VER_KSG = verKsg;
        return this;
    }

    public KsgBuilder WithKsgPg(int ksgPg)
    {
        _ksg.KSG_PG = ksgPg;
        return this;
    }

    public KsgBuilder WithCoefficients(
        decimal koefZ,
        decimal koefUp,
        decimal bztsz,
        decimal koefD,
        decimal koefU)
    {
        _ksg.KOEF_Z = koefZ;
        _ksg.KOEF_UP = koefUp;
        _ksg.BZTSZ = bztsz;
        _ksg.KOEF_D = koefD;
        _ksg.KOEF_U = koefU;
        return this;
    }

    public KsgBuilder WithItSl(decimal? itSl)
    {
        _ksg.IT_SL = itSl;
        return this;
    }

    public KsgBuilder WithCrits(params string[] crits)
    {
        _ksg.Crits = crits;
        return this;
    }

    public KsgBuilder BuildSelf(Action<KsgKpg> setup)
    {
        setup(_ksg);
        return this;
    }

    public KsgKpg Build() => _ksg;
}

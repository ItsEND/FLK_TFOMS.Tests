using MIS.Model.Med;

namespace FLK_TFOMS.TESTS.Builders;

public sealed class UslBuilder
{
    private readonly Usl _usl;

    public UslBuilder()
    {
        _usl = new Usl(
            idserv: "USL-001",
            lpu: "070001",
            datein: new DateTime(2026, 4, 1),
            dateout: new DateTime(2026, 4, 1),
            ds: "A00.0",
            codeusl: "A01.01.001",
            usl: "Тестовая услуга",
            kolusl: 1m,
            sumusl: 100m)
        {
            PROFIL = 1,
            PRVS = 97
        };
    }

    public UslBuilder WithId(int id)
    {
        _usl.Id = id;
        return this;
    }

    public UslBuilder WithIdServ(string idServ)
    {
        _usl.IDSERV = idServ;
        return this;
    }

    public UslBuilder WithLpu(string lpu)
    {
        _usl.LPU = lpu;
        return this;
    }

    public UslBuilder WithLpuFfoms(string lpuFfoms)
    {
        _usl.LPU_1_FFOMS = lpuFfoms;
        return this;
    }


    public UslBuilder WithDates(DateTime dateIn, DateTime dateOut)
    {
        _usl.DATE_IN = dateIn;
        _usl.DATE_OUT = dateOut;
        return this;
    }

    public UslBuilder WithDs(string ds)
    {
        _usl.DS = ds;
        return this;
    }

    public UslBuilder WithCodeUsl(string codeUsl)
    {
        _usl.CODE_USL = codeUsl;
        return this;
    }

    public UslBuilder WithName(string name)
    {
        _usl.USL = name;
        return this;
    }

    public UslBuilder WithProfil(int? profil)
    {
        _usl.PROFIL = profil;
        return this;
    }

    public UslBuilder WithPrvs(int? prvs)
    {
        _usl.PRVS = prvs;
        return this;
    }

    public UslBuilder WithSum(decimal sum, decimal kol = 1m)
    {
        _usl.SUMV_USL = sum;
        _usl.KOL_USL = kol;
        return this;
    }

    public UslBuilder BuildSelf(Action<Usl> setup)
    {
        setup(_usl);
        return this;
    }

    public Usl Build() => _usl;
}

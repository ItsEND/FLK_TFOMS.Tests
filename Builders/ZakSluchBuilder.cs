using MIS.Model.Med;

namespace FLK_TFOMS.TESTS.Builders;

public sealed class ZakSluchBuilder
{
    private readonly ZakSluch _zakSluch;

    public ZakSluchBuilder()
    {
        _zakSluch = new ZakSluch(
            nzap: 1,
            idcase: 1,
            uslok: 3,
            vidpom: 14,
            lpu: "070001",
            datez1: new DateTime(2026, 4, 1),
            datez2: new DateTime(2026, 4, 1),
            idsp: 30,
            sumv: 1000m,
            vpolis: 1,
            w: 1,
            dr: new DateTime(1990, 1, 1),
            novor: "0")
        {
            IDCASEL = 100001,
            ID_PAC = "PAC-001",
            FAM = "Иванов",
            IM = "Иван",
            OT = "Иванович",
            NPOLIS = "1234567890",
            ENP = "1234567890123456",
            SMO = "46000",
            FILENAME = "T070001_26041"
        };
    }

    public ZakSluchBuilder WithId(int id)
    {
        _zakSluch.Id = id;
        return this;
    }

    public ZakSluchBuilder WithIdCase(int idcase, long? idcasel = null)
    {
        _zakSluch.IDCASE = idcase;
        _zakSluch.IDCASEL = idcasel ?? idcase;
        return this;
    }

    public ZakSluchBuilder WithFileName(string fileName)
    {
        _zakSluch.FILENAME = fileName;
        return this;
    }

    public ZakSluchBuilder WithLpu(string lpu)
    {
        _zakSluch.LPU = lpu;
        return this;
    }

    public ZakSluchBuilder WithDates(DateTime date1, DateTime date2)
    {
        _zakSluch.DATE_Z_1 = date1;
        _zakSluch.DATE_Z_2 = date2;
        return this;
    }

    public ZakSluchBuilder WithUslOk(int uslOk)
    {
        _zakSluch.USL_OK = uslOk;
        return this;
    }

    public ZakSluchBuilder WithVidPom(int vidPom)
    {
        _zakSluch.VIDPOM = vidPom;
        return this;
    }

    public ZakSluchBuilder WithIdsp(int idsp)
    {
        _zakSluch.IDSP = idsp;
        return this;
    }

    public ZakSluchBuilder WithPatient(
        string fam,
        string im,
        string? ot,
        DateTime dr,
        int w = 1,
        string? npolis = "1234567890",
        string? enp = "1234567890123456")
    {
        _zakSluch.FAM = fam;
        _zakSluch.IM = im;
        _zakSluch.OT = ot;
        _zakSluch.DR = dr;
        _zakSluch.W = w;
        _zakSluch.NPOLIS = npolis;
        _zakSluch.ENP = enp;
        return this;
    }

    public ZakSluchBuilder WithSums(decimal sumv, decimal? sump = null)
    {
        _zakSluch.SUMV = sumv;
        _zakSluch.SUMP = sump;
        return this;
    }

    public ZakSluchBuilder AddSluch(SluchBuilder builder) => AddSluch(builder.Build());

    public ZakSluchBuilder AddSluch(Sluch sluch)
    {
        _zakSluch.Sluchs.Add(sluch);
        sluch.ZakSluch = _zakSluch;
        sluch.ZakSluchId = _zakSluch.Id;
        return this;
    }

    public ZakSluch Build() => _zakSluch;
}



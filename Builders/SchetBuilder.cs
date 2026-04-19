using MIS.Model.Med;

namespace FLK_TFOMS.TESTS.Builders;

public sealed class SchetBuilder
{
    private readonly Schet _schet;

    public SchetBuilder()
    {
        _schet = new Schet(
            regionId: 7,
            filename: "T070001_26041",
            data: new DateTime(2026, 4, 1),
            cokato: "83000",
            code: 1,
            year: 2026,
            month: 4,
            nschet: "NSCHET-001",
            dschet: new DateTime(2026, 4, 1),
            summav: 1000m,
            summap: 0m)
        {
            VERSION = "4.0",
            CODE_MO = "070001",
            SD_Z = 1
        };
    }

    public SchetBuilder WithId(int id)
    {
        _schet.Id = id;
        return this;
    }

    public SchetBuilder WithFileName(string fileName)
    {
        _schet.FILENAME = fileName;
        return this;
    }

    public SchetBuilder WithCodeMo(string codeMo)
    {
        _schet.CODE_MO = codeMo;
        return this;
    }

    public SchetBuilder WithNschet(string nschet)
    {
        _schet.NSCHET = nschet;
        return this;
    }

    public SchetBuilder WithDates(DateTime data, DateTime dschet)
    {
        _schet.DATA = data;
        _schet.DSCHET = dschet;
        return this;
    }

    public SchetBuilder WithPeriod(int year, int month)
    {
        _schet.YEAR = year;
        _schet.MONTH = month;
        return this;
    }

    public SchetBuilder WithSums(decimal summav, decimal summap = 0m)
    {
        _schet.SUMMAV = summav;
        _schet.SUMMAP = summap;
        return this;
    }

    public SchetBuilder AddZakSluch(ZakSluchBuilder builder) => AddZakSluch(builder.Build());

    public SchetBuilder AddZakSluch(ZakSluch zakSluch)
    {
        _schet.ZakSluchs.Add(zakSluch);
        zakSluch.Schet = _schet;
        zakSluch.SchetId = _schet.Id;

        if (string.IsNullOrWhiteSpace(zakSluch.FILENAME))
        {
            zakSluch.FILENAME = _schet.FILENAME;
        }

        return this;
    }

    public Schet Build() => _schet;
}

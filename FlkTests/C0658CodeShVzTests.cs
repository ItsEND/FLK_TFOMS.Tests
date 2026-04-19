using FLK_TFOMS.FLK.Q15.E006F;
using FLK_TFOMS.Tests.Builders;
using FLK_TFOMS.TESTS.Builders;
using MIS.Model.Med;

namespace FLK_TFOMS.TESTS.FlkTests;

public class C0658CodeShVzTests
{
    [Theory]
    [InlineData("gem")]
    [InlineData("gemop1")]
    [InlineData("gemop29")]
    public void Run_WhenAge21AndValidCodeSh_ReturnsEmpty(string codeSh)
    {
        var sluch = CreateSluch(
            dr: new DateTime(2001, 4, 9),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "C81.9",
            uslTip: 2,
            codeShValues: [codeSh]);

        var sut = new C0658CodeShVz();

        var result = sut.Run(sluch, new KsgKsDsBuilder().Build());

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Theory]
    [InlineData("gemop0")]
    [InlineData("gemop30")]
    [InlineData("gemop99")]
    public void Run_WhenAge21AndDiagnosisNotExcludedAndCodeIsInvalid_ReturnsTwoErrors(string codeSh)
    {
        var sluch = CreateSluch(
            dr: new DateTime(2001, 4, 9),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "C82.1",
            uslTip: 2,
            codeShValues: [codeSh]);

        var sut = new C0658CodeShVz();

        var result = sut.Run(sluch, new KsgKsDsBuilder().Build());

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);

        Assert.All(result, error =>
        {
            Assert.Equal("006F.00.0658", error.OSHIB);
            Assert.Equal("LEK_PR", error.BAS_EL);
            Assert.Equal("CODE_SH", error.IM_POL);
        });

        Assert.Contains(result, x => x.COMMENT.Contains("больше или равен 21"));
        Assert.Contains(result, x => x.COMMENT.Contains("больше или равен 18"));
    }

    [Fact]
    public void Run_WhenCodeShIsNull_ThrowsNullReferenceException()
    {
        var sluch = CreateSluch(
            dr: new DateTime(2001, 4, 9),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "C82.1",
            uslTip: 2,
            codeShValues: [null!]);

        var sut = new C0658CodeShVz();

        Assert.Throws<NullReferenceException>(() => sut.Run(sluch, new KsgKsDsBuilder().Build()));
    }

    [Fact]
    public void Run_WhenAge21AndNoScheme_ReturnsTwoErrors()
    {
        var sluch = CreateSluchWithoutLekPr(
            dr: new DateTime(2001, 4, 9),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "C82.1",
            uslTip: 2);

        var sut = new C0658CodeShVz();

        var result = sut.Run(sluch, new KsgKsDsBuilder().Build());

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);

        Assert.All(result, error =>
        {
            Assert.Equal("006F.00.0658", error.OSHIB);
            Assert.Equal("ONK_USL", error.BAS_EL);
            Assert.Equal("CODE_SH", error.IM_POL);
            Assert.Contains("отсутствует", error.COMMENT);
        });

        Assert.Contains(result, x => x.COMMENT.Contains("больше или равен 21"));
        Assert.Contains(result, x => x.COMMENT.Contains("больше или равен 18"));
    }

    [Fact]
    public void Run_WhenAge18AndDiagnosisIsExcludedFor18Branch_ReturnsEmpty()
    {
        var sluch = CreateSluch(
            dr: new DateTime(2008, 4, 10),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "C83.3",
            uslTip: 2,
            codeShValues: ["gemop99"]);

        var sut = new C0658CodeShVz();

        var result = sut.Run(sluch, new KsgKsDsBuilder().Build());

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void Run_WhenAge18AndDiagnosisIsNotExcludedAndCodeIsInvalid_ReturnsSingleError()
    {
        var sluch = CreateSluch(
            dr: new DateTime(2008, 4, 10),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "C82.1",
            uslTip: 2,
            codeShValues: ["gemop99"]);

        var sut = new C0658CodeShVz();

        var result = sut.Run(sluch, new KsgKsDsBuilder().Build());

        Assert.NotNull(result);
        Assert.Single(result);

        var error = result[0];
        Assert.Equal("006F.00.0658", error.OSHIB);
        Assert.Equal("LEK_PR", error.BAS_EL);
        Assert.Equal("CODE_SH", error.IM_POL);
        Assert.Contains("больше или равен 18", error.COMMENT);
    }

    [Fact]
    public void Run_WhenAge21AndDiagnosisIsExcludedFor18Branch_StillReturnsSingleErrorBy21Branch()
    {
        var sluch = CreateSluch(
            dr: new DateTime(2001, 4, 9),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "C83.3",
            uslTip: 2,
            codeShValues: ["gemop99"]);

        var sut = new C0658CodeShVz();

        var result = sut.Run(sluch, new KsgKsDsBuilder().Build());

        Assert.NotNull(result);
        Assert.Single(result);

        var error = result[0];
        Assert.Equal("006F.00.0658", error.OSHIB);
        Assert.Equal("LEK_PR", error.BAS_EL);
        Assert.Equal("CODE_SH", error.IM_POL);
        Assert.Contains("больше или равен 21", error.COMMENT);
    }

    [Fact]
    public void Run_WhenUslTipIsNot2_ReturnsEmpty()
    {
        var sluch = CreateSluch(
            dr: new DateTime(2001, 4, 9),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "C82.1",
            uslTip: 1,
            codeShValues: ["gemop99"]);

        var sut = new C0658CodeShVz();

        var result = sut.Run(sluch, new KsgKsDsBuilder().Build());

        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public void Run_WhenDiagnosisIsOutOfRange_ReturnsEmpty()
    {
        var sluch = CreateSluch(
            dr: new DateTime(2001, 4, 9),
            dateZ1: new DateTime(2026, 4, 10),
            ds1: "I11.9",
            uslTip: 2,
            codeShValues: ["gemop99"]);

        var sut = new C0658CodeShVz();

        var result = sut.Run(sluch, new KsgKsDsBuilder().Build());

        Assert.NotNull(result);
        Assert.Empty(result);
    }


    private static Sluch CreateSluch(
        DateTime dr,
        DateTime dateZ1,
        string ds1,
        int uslTip,
        string[] codeShValues)
    {
        var onkUslBuilder = new OnkUslBuilder()
            .WithUslTip(uslTip);

        foreach (var codeSh in codeShValues)
        {
            onkUslBuilder.AddLEkPr(
                new LEkPrBuilder()
                    .WithRegNum("LS-12345")
                    .WithCodeSh(codeSh));
        }

        var onkSl = new OnkSlBuilder()
            .AddOnkUsl(onkUslBuilder)
            .Build();

        var sluch = new SluchBuilder()
            .WithDates(dateZ1, dateZ1)
            .WithDs1(ds1)
            .WithOnkSl(onkSl)
            .WithKsg(new KsgBuilder())
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithDates(dateZ1, dateZ1)
                .WithDs("I11.9")
                .WithCodeUsl("A01.01.001")
                .WithSum(100m)
                .Build());

        var zak = new ZakSluchBuilder()
            .WithDates(dateZ1, dateZ1)
            .Build();

        zak.DR = dr;
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .WithFileName("A070001_26041")
            .WithPeriod(dateZ1.Year, dateZ1.Month)
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        return sluch;
    }

    private static Sluch CreateSluchWithoutLekPr(
        DateTime dr,
        DateTime dateZ1,
        string ds1,
        int uslTip)
    {
        var onkSl = new OnkSlBuilder()
            .AddOnkUsl(
                new OnkUslBuilder()
                    .WithUslTip(uslTip))
            .Build();

        var sluch = new SluchBuilder()
            .WithDates(dateZ1, dateZ1)
            .WithDs1(ds1)
            .WithOnkSl(onkSl)
            .WithKsg(new KsgBuilder())
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithDates(dateZ1, dateZ1)
                .WithDs("I11.9")
                .WithCodeUsl("A01.01.001")
                .WithSum(100m)
                .Build());

        var zak = new ZakSluchBuilder()
            .WithDates(dateZ1, dateZ1)
            .Build();

        zak.DR = dr;
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .WithFileName("A070001_26041")
            .WithPeriod(dateZ1.Year, dateZ1.Month)
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        return sluch;
    }
}
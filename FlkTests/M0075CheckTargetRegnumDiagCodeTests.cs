using FLK_TFOMS.FLK.Q22.M003F;
using FLK_TFOMS.Services;
using FLK_TFOMS.Tests.Builders;
using FLK_TFOMS.TESTS.Builders;
using MIS.Model.Classificators.Local;

namespace FLK_TFOMS.TESTS.FlkTests;

[Collection("NonParallel Classificators")]
public class M0075CheckTargetRegnumDiagCodeTests : IDisposable
{
    public M0075CheckTargetRegnumDiagCodeTests()
    {
        ResetClassificators();
    }

    public void Dispose()
    {
        ResetClassificators();
        GC.SuppressFinalize(this);
    }

    private static void ResetClassificators()
    {
        var dict = new ClassificatorsDictionary();
        dict.Get_regnumDiagCode.Clear();
    }

    [Fact]
    public void Run_WhenSecondRequiredBDiagMissing_ReturnsError()
    {
        // arrange
        var dict = new ClassificatorsDictionary();
        dict.Get_regnumDiagCode.Add(new RegnumDiagCode
        {
            DS = "C50",
            REGNUM = "002734",
            ID_Igh = 16,
            ID_Igh2 = 1,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = new DateTime(2099, 12, 31)
        });

        var sluch = new SluchBuilder()
            .WithDs1("C50")
            .WithOnkSl(new OnkSlBuilder()
                .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(16)
                    .WithDiagTip(2))
                .AddOnkUsl(new OnkUslBuilder()
                    .WithUslTip(2)
                    .AddLEkPr(new LEkPrBuilder()
                        .WithRegNum("002734"))))
            .Build();

        var zak = new ZakSluchBuilder().Build();
        zak.FILENAME = "T_TEST";
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder().Build();
        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0075CheckTargetRegnumDiagCode();

        // act
        var result = sut.Run(schet);

        // assert
        Assert.Contains(result, x =>
            x.OSHIB == "003F.07.0075" &&
            x.CONT_ER == "002734");
    }

    [Fact]
    public void Run_WhenBothRequiredBDiagsExist_ReturnsEmpty()
    {
        // arrange
        var dict = new ClassificatorsDictionary();
        dict.Get_regnumDiagCode.Add(new RegnumDiagCode
        {
            DS = "C50",
            REGNUM = "002734",
            ID_Igh = 16,
            ID_Igh2 = 1,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = new DateTime(2099, 12, 31)

        });

        var sluch = new SluchBuilder()
            .WithDs1("C50")
            .WithOnkSl(new OnkSlBuilder()

            .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(16)
                    .WithDiagTip(2))

                .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(1)
                    .WithDiagTip(2))

                .AddOnkUsl(new OnkUslBuilder()
                    .WithUslTip(2)
                    .AddLEkPr(new LEkPrBuilder()
                        .WithRegNum("002734"))))
            .Build();

        var zak = new ZakSluchBuilder().Build();
        zak.FILENAME = "T_TEST";
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder().Build();
        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0075CheckTargetRegnumDiagCode();

        // act
        var result = sut.Run(schet);

        // assert
        Assert.Empty(result);
    }

    [Theory]
    [InlineData("C50", 2, 2, "002474")]
    public void Run_WhenAllCorrect_ReturnsEmpty(string ds, int diagTip, int diagCode, string regNum)
    {
        var dict = new ClassificatorsDictionary();

        var regnumDiagCode = new RegnumDiagCode
        {
            DS = ds,
            ID_Igh = diagCode,
            REGNUM = regNum,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = new DateTime(2099, 12, 31)
        };
        dict.Get_regnumDiagCode.Add(regnumDiagCode);

        var sluch = new SluchBuilder()
            .WithDs1(ds)
            .WithOnkSl(new OnkSlBuilder()
                 .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(diagCode)
                    .WithDiagTip(diagTip))


                 .AddOnkUsl(new OnkUslBuilder()
                    .WithUslTip(2)

                    .AddLEkPr(new LEkPrBuilder()
                        .WithRegNum(regNum))))
            .Build();

        var zak = new ZakSluchBuilder().Build();
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .WithFileName("Test")
            .Build();
        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0075CheckTargetRegnumDiagCode();

        var result = sut.Run(schet);

        Assert.Empty(result);
    }

    [Fact]
    public void Run_WhenBDiagCodeDoesNotMatchDictionary_ReturnsError()
    {
        // arrange
        var ds = "C50";
        var regNum = "002474";

        var dict = new ClassificatorsDictionary();
        dict.Get_regnumDiagCode.Add(new RegnumDiagCode
        {
            DS = ds,
            ID_Igh = 2,
            REGNUM = regNum,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = new DateTime(2099, 12, 31)
        });

        var sluch = new SluchBuilder()
            .WithDs1(ds)
            .WithOnkSl(new OnkSlBuilder()

                .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(999)
                    .WithDiagTip(2))

                .AddOnkUsl(new OnkUslBuilder()
                    .WithUslTip(2)

                    .AddLEkPr(new LEkPrBuilder()
                        .WithRegNum(regNum))))
            .Build();

        var zak = new ZakSluchBuilder().Build();
        zak.FILENAME = "T123456";
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder().Build();
        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0075CheckTargetRegnumDiagCode();

        // act
        var result = sut.Run(schet);

        // assert
        var flk = Assert.Single(result);
        Assert.Equal("003F.07.0075", flk.OSHIB);
        Assert.Equal("LEK_PR", flk.BAS_EL);
        Assert.Equal("REGNUM", flk.IM_POL);
        Assert.Equal(regNum, flk.CONT_ER);
        Assert.Contains("не соответствует коду диагностического показателя", flk.COMMENT);
        Assert.Contains("Правильный DIAG_CODE = 2", flk.COMMENT);
    }

    [Fact]
    public void Run_WhenBDiagIsMissing_ReturnsError()
    {
        // arrange
        var ds = "C50";
        var regNum = "002474";

        var dict = new ClassificatorsDictionary();
        dict.Get_regnumDiagCode.Add(new RegnumDiagCode
        {
            DS = ds,
            ID_Igh = 2,
            REGNUM = regNum,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = new DateTime(2099, 12, 31)
        });

        var sluch = new SluchBuilder()
            .WithDs1(ds)
            .WithOnkSl(new OnkSlBuilder()
                .AddOnkUsl(new OnkUslBuilder()
                    .WithUslTip(2)
                    .AddLEkPr(new LEkPrBuilder()
                        .WithRegNum(regNum))))
            .Build();

        var zak = new ZakSluchBuilder().Build();
        zak.FILENAME = "T123456";
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder().Build();
        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0075CheckTargetRegnumDiagCode();

        // act
        var result = sut.Run(schet);

        // assert
        var flk = Assert.Single(result);
        Assert.Equal("003F.07.0075", flk.OSHIB);
        Assert.Equal("LEK_PR", flk.BAS_EL);
        Assert.Equal("REGNUM", flk.IM_POL);
        Assert.Equal(regNum, flk.CONT_ER);
        Assert.Contains("Предполагается присутствие B_DIAG", flk.COMMENT);
    }

    [Fact]
    public void Run_WhenBDiagExistsButNoDiagTip2_ReturnsError()
    {
        // arrange
        var ds = "C50";
        var regNum = "002474";

        var dict = new ClassificatorsDictionary();
        dict.Get_regnumDiagCode.Add(new RegnumDiagCode
        {
            DS = ds,
            ID_Igh = 2,
            REGNUM = regNum,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = new DateTime(2099, 12, 31)
        });

        var sluch = new SluchBuilder()
            .WithDs1(ds)
            .WithOnkSl(new OnkSlBuilder()
                .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(2)
                    .WithDiagTip(1))
                .AddOnkUsl(new OnkUslBuilder()
                    .WithUslTip(2)
                    .AddLEkPr(new LEkPrBuilder()
                        .WithRegNum(regNum))))
            .Build();

        var zak = new ZakSluchBuilder().Build();
        zak.FILENAME = "T123456";
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder().Build();
        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0075CheckTargetRegnumDiagCode();

        // act
        var result = sut.Run(schet);

        // assert
        var flk = Assert.Single(result);
        Assert.Equal("003F.07.0075", flk.OSHIB);
        Assert.Equal("LEK_PR", flk.BAS_EL);
        Assert.Equal("REGNUM", flk.IM_POL);
        Assert.Equal(regNum, flk.CONT_ER);
        Assert.Contains("не соответствует типу диагностического показателя", flk.COMMENT);
        Assert.Contains("Правильный DIAG_TIP == 2", flk.COMMENT);
    }

    //[Fact]
    //public void Run_WhenRegnumNotInDictionary_ReturnsError()
    //{
    //    var ds = "C50";
    //    var regNum = "999999";
    //    // arrange
    //    var sluch = new SluchBuilder()
    //   .WithDs1(ds)
    //   .WithOnkSl(new OnkSlBuilder()
    //       .AddBDiag(new BDiagBuilder()
    //           .WithDiagCode(2)
    //           .WithDiagTip(2))
    //       .AddOnkUsl(new OnkUslBuilder()
    //           .WithUslTip(2)
    //           .AddLEkPr(new LEkPrBuilder()
    //               .WithRegNum(regNum))))
    //   .Build();

    //    var zak = new ZakSluchBuilder().Build();
    //    zak.FILENAME = "T123456";
    //    zak.Sluchs.Add(sluch);
    //    sluch.ZakSluch = zak;

    //    var schet = new SchetBuilder().Build();
    //    schet.ZakSluchs.Add(zak);
    //    zak.Schet = schet;

    //    var sut = new M0075CheckTargetRegnumDiagCode();

    //    var result = sut.Run(schet);

    //    var flk = Assert.Single(result);
    //    Assert.Equal("003F.07.0075", flk.OSHIB);
    //    Assert.Equal(regNum, flk.CONT_ER);
    //    Assert.Contains("отсутствует в справочнике RegnumDiagCode", flk.COMMENT);
    //}

    [Theory]
    [InlineData("C50", 2, 1, "002474")]
    public void Run_WhenDiagTipIsNot2_ReturnsError(string ds, int diagCode, int diagTip, string regNum)
    {
        var dict = new ClassificatorsDictionary();
        dict.Get_regnumDiagCode.Add(new RegnumDiagCode
        {
            DS = ds,
            ID_Igh = diagCode,
            REGNUM = regNum,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = new DateTime(2099, 12, 31)
        });

        var sluch = new SluchBuilder()
            .WithDs1(ds)
            .WithOnkSl(new OnkSlBuilder()
                .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(diagCode)
                    .WithDiagTip(diagTip))
                .AddOnkUsl(new OnkUslBuilder()
                    .WithUslTip(2)
                    .AddLEkPr(new LEkPrBuilder()
                        .WithRegNum(regNum))))
            .Build();

        var zak = new ZakSluchBuilder().Build();
        zak.FILENAME = "T_TEST";
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder().Build();
        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0075CheckTargetRegnumDiagCode();

        var result = sut.Run(schet);

        Assert.Contains(result, x => x.OSHIB == "003F.07.0075"
            && x.COMMENT.Contains("DIAG_TIP == 2"));
    }

    //[Fact]
    //public void Run_WhenRegnumExistsButDsDoesNotMatch_ReturnsError()
    //{
    //    // arrange
    //    var dsInDictionary = "C51";
    //    var dsInCase = "C50";
    //    var regNum = "002474";

    //    var dict = new ClassificatorsDictionary();
    //    dict.Get_regnumDiagCode.Add(new RegnumDiagCode
    //    {
    //        DS = dsInDictionary,
    //        ID_Igh = 2,
    //        REGNUM = regNum,
    //        DATEBEG = new DateTime(2026, 1, 1),
    //        DATEEND = new DateTime(2099, 12, 31)
    //    });

    //    var sluch = new SluchBuilder()
    //        .WithDs1(dsInCase)
    //        .WithOnkSl(new OnkSlBuilder()
    //            .AddBDiag(new BDiagBuilder()
    //                .WithDiagCode(2)
    //                .WithDiagTip(2))
    //            .AddOnkUsl(new OnkUslBuilder()
    //                .WithUslTip(2)
    //                .AddLEkPr(new LEkPrBuilder()
    //                    .WithRegNum(regNum))))
    //        .Build();

    //    var zak = new ZakSluchBuilder().Build();
    //    zak.FILENAME = "T123456";
    //    zak.Sluchs.Add(sluch);
    //    sluch.ZakSluch = zak;

    //    var schet = new SchetBuilder().Build();
    //    schet.ZakSluchs.Add(zak);
    //    zak.Schet = schet;

    //    var sut = new M0075CheckTargetRegnumDiagCode();

    //    // act
    //    var result = sut.Run(schet);

    //    // assert
    //    var flk = Assert.Single(result);
    //    Assert.Equal("003F.07.0075", flk.OSHIB);
    //    Assert.Equal("LEK_PR", flk.BAS_EL);
    //    Assert.Equal("REGNUM", flk.IM_POL);
    //    Assert.Equal(regNum, flk.CONT_ER);
    //    Assert.Contains($"не соответствует диагнозу случая {dsInCase}", flk.COMMENT);
    //    Assert.Contains("REGNUM + DS", flk.COMMENT);
    //}
    [Fact]
    public void Run_WhenDoubleRequiredIghCorrect()
    {
        var dict = new ClassificatorsDictionary();

        var regnumDiagCode = new RegnumDiagCode
        {
            DS = "C50",
            ID_Igh = 16,
            REGNUM = "002734",
            ID_Igh2 = 1,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = new DateTime(2099, 12, 31)
        };
        dict.Get_regnumDiagCode.Add(regnumDiagCode);

        var sluch = new SluchBuilder()
            .WithDs1("C50")
            .WithOnkSl(new OnkSlBuilder()
                 .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(16)
                    .WithDiagTip(2))
                 .AddBDiag(new BDiagBuilder()
                    .WithDiagCode(1)
                    .WithDiagTip(2))

                 .AddOnkUsl(new OnkUslBuilder()
                    .WithUslTip(2)

                    .AddLEkPr(new LEkPrBuilder()
                        .WithRegNum("002734"))))
            .Build();

        var zak = new ZakSluchBuilder().Build();
        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .WithFileName("Test")
            .Build();
        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0075CheckTargetRegnumDiagCode();

        var result = sut.Run(schet);

        Assert.Empty(result);
    }
}
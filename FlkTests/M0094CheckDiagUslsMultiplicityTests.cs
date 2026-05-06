using FLK_TFOMS.FLK.Q22.M003F;
using FLK_TFOMS.Services;
using FLK_TFOMS.TESTS.Builders;
using MIS.Model.Classificators;
using MIS.Model.Classificators.Local;
using System;
using System.Collections.Generic;
using System.Text;

namespace FLK_TFOMS.TESTS.FlkTests;

public class M0094CheckDiagUslsMultiplicityTests : IDisposable
{
    public M0094CheckDiagUslsMultiplicityTests()
    {
        ResetClassificators();
    }

    public void Dispose()
    {
        ResetClassificators();
    }
    private static void ResetClassificators()
    {
        var dict = new ClassificatorsDictionary();
        dict.Get_UslClinicLocal.Clear();
    }

    /*
    [Fact]
    //Отключил так как есть USLnotoogether (сказал альберт)
    public void Run_WhenUslsMulty_ReturnsError()
    {
        ResetClassificators();
        // arrange
        var dict = new ClassificatorsDictionary();

        var usl1 = new UslClinicLocal
        {
            Kod = "Услуга1",
            Multiplicity = true,
            DATEBEG = new DateTime(2026, 01, 01),
            DATEEND = new DateTime(2026, 12, 31)
        };
        var usl2 = new UslClinicLocal
        {
            Kod = "Услуга2",
            Multiplicity = true,
            DATEBEG = new DateTime(2026, 01, 01),
            DATEEND = new DateTime(2026, 12, 31)
        };
        dict.Get_UslClinicLocal.Add(usl1);
        dict.Get_UslClinicLocal.Add(usl2);

        var sluch = new SluchBuilder()
            .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
            .AddUsl(new UslBuilder()
                .WithIdServ("1")
                .WithCodeUsl("Услуга1")
                .WithDates(DateTime.Now, DateTime.Now))
            .AddUsl(new UslBuilder()
                .WithIdServ("2")
                .WithCodeUsl("Услуга2")
                .WithDates(DateTime.Now, DateTime.Now))
            .Build();



        var zak = new ZakSluchBuilder()
            .WithFileName("A070001_26041")
            .WithIdsp(28)
            .WithUslOk(3)
            .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .WithFileName("A070001_26041")
            .WithPeriod(2026, 4)
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0094CheckDiagUslsMultiplicity();

        // act
        var result = sut.Run(schet);

        // assert
        Assert.Equal(2, result.Count);
        Assert.Contains("Не может быть больше одной диагностической услуги в день на человека.Есть еще - ", result[0].COMMENT);
        Assert.Contains("Не может быть больше одной диагностической услуги в день на человека.Есть еще - ", result[1].COMMENT);
    }
    */
    [Fact]
    public void Run_WhenUslsCorrect_ReturnsEmpty()
    {
        ResetClassificators();
        // arrange
        var dict = new ClassificatorsDictionary();

        var usl1 = new UslClinicLocal
        {
            Kod = "Услуга1",
            Multiplicity = true
        };
        var usl2 = new UslClinicLocal
        {
            Kod = "Услуга2",
            Multiplicity = true
        };
        dict.Get_UslClinicLocal.Add(usl1);
        dict.Get_UslClinicLocal.Add(usl1);

        var sluch = new SluchBuilder()
            .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
            .AddUsl(new UslBuilder()
                .WithCodeUsl("Услуга1"))
            .AddUsl(new UslBuilder()
                .WithCodeUsl("Услуга2"))
            .Build();



        var zak = new ZakSluchBuilder()
            .WithFileName("A070001_26041")
            .WithIdsp(29)
            .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .WithFileName("A070001_26041")
            .WithPeriod(2026, 4)
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0094CheckDiagUslsMultiplicity();

        // act
        var result = sut.Run(schet);

        // assert
        Assert.Empty(result);

    }
}

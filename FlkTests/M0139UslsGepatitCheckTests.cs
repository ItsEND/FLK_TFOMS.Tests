using FLK_TFOMS.FLK.Q22.M003F;
using FLK_TFOMS.TESTS.Builders;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FLK_TFOMS.TESTS.FlkTests;

public class M0139UslsGepatitCheckTests
{
    [Fact]
    public void Run_WhenMatchingFirstComplexUsls_ReturnsEmpty()
    {
        // arrange

        var sluch = new SluchBuilder()
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithCodeUsl("A26.05.019.003")
                .Build());
        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-2")
                .WithCodeUsl("A04.14.001.005")
                .Build());

        var zak = new ZakSluchBuilder()
            .WithIdsp(28)
            .WithLpu("070561")
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        Assert.Empty(result);
    }

    [Fact]
    public void Run_WhenMatchingSecondComplexUsls_ReturnsEmpty()
    {
        // arrange A26.05.019.003", "A09.05.042", "A09.05.041", "A12.05.120

        var sluch = new SluchBuilder()
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithCodeUsl("A26.05.019.003")
                .Build());
        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-2")
                .WithCodeUsl("A09.05.042")
                .Build());

        sluch.Usls.Add(
        new UslBuilder()
            .WithIdServ("USL-3")
            .WithCodeUsl("A12.05.120")
            .Build());

        sluch.Usls.Add(
        new UslBuilder()
            .WithIdServ("USL-3")
            .WithCodeUsl("A09.05.041")
            .Build());

        var zak = new ZakSluchBuilder()
            .WithIdsp(28)
            .WithLpu("070561")
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        Assert.Empty(result);
    }

    List<string> firstMatchUsls = ["A04.14.001.005", "A26.05.019.003"];
    List<string> secondMatchUsls = ["A09.05.041", "A09.05.042", "A12.05.120", "A26.05.019.003"];

    [Fact]
    public void Run_WhenMatchingFirstComplexUslsAndNoLpu_ReturnsError()
    {
        // arrange A26.05.019.003", "A09.05.042", "A09.05.041", "A12.05.120

        var sluch = new SluchBuilder()
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithCodeUsl(firstMatchUsls[0])
                .Build());
        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-2")
                .WithCodeUsl(firstMatchUsls[1])
                .Build());

        var zak = new ZakSluchBuilder()
            .WithIdsp(28)
            .WithLpu("123456")
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        var error = Assert.Single(result);
        Assert.Contains("Услуги гепатитного комплекса может оказывать только МО", error.COMMENT);
    }



    [Fact]
    public void Run_WhenMatchingSecondComplexUslsAndNoLpu_ReturnsError()
    {
        // arrange A26.05.019.003", "A09.05.042", "A09.05.041", "A12.05.120

        var sluch = new SluchBuilder()
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithCodeUsl(secondMatchUsls[0])
                .Build());
        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-2")
                .WithCodeUsl(secondMatchUsls[1])
                .Build());

        sluch.Usls.Add(
           new UslBuilder()
               .WithIdServ("USL-3")
               .WithCodeUsl(secondMatchUsls[2])
               .Build());

        sluch.Usls.Add(
           new UslBuilder()
               .WithIdServ("USL-4")
               .WithCodeUsl(secondMatchUsls[3])
               .Build());

        var zak = new ZakSluchBuilder()
            .WithIdsp(28)
            .WithLpu("123456")
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        var error = Assert.Single(result);
        Assert.Contains("Услуги гепатитного комплекса может оказывать только МО", error.COMMENT);
    }



    [Fact]
    public void Run_WhenMatchingAllComplexUsls_ReturnsError()
    {
        // arrange A26.05.019.003", "A09.05.042", "A09.05.041", "A12.05.120

        var sluch = new SluchBuilder()
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithCodeUsl("A26.05.019.003")
                .Build());
        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-2")
                .WithCodeUsl("A09.05.042")
                .Build());

        sluch.Usls.Add(
        new UslBuilder()
            .WithIdServ("USL-3")
            .WithCodeUsl("A12.05.120")
            .Build());

        sluch.Usls.Add(
        new UslBuilder()
            .WithIdServ("USL-3")
            .WithCodeUsl("A09.05.041")
            .Build());

        sluch.Usls.Add(
           new UslBuilder()
               .WithIdServ("USL-2")
               .WithCodeUsl("A04.14.001.005")
               .Build());

        var zak = new ZakSluchBuilder()
            .WithIdsp(28)
            .WithLpu("070561")
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        var error = Assert.Single(result);

        Assert.Equal("003F.07.0139", error.OSHIB);
        Assert.Contains("Для IDSP=28 найденные услуги гепатитного комплекса должны в точности", error.COMMENT);
    }

    [Fact]
    public void Run_WhenUslAndWrongIdsp_ReturnsError()
    {
        // arrange A26.05.019.003", "A09.05.042", "A09.05.041", "A12.05.120

        var sluch = new SluchBuilder()
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithCodeUsl("A26.05.019.003")
                .Build());


        var zak = new ZakSluchBuilder()
            .WithIdsp(29)
            .WithLpu("070561")
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        var error = Assert.Single(result);

        Assert.Equal("003F.07.0139", error.OSHIB);
        Assert.Contains("При наличии услуг гепатитного комплекса значение IDSP должно быть равно 28.", error.COMMENT);
    }

    [Fact]
    public void Run_WhenMatchinDoubleUsls_ReturnsError()
    {
        // arrange 

        var sluch = new SluchBuilder()
            .Build();

        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-1")
                .WithCodeUsl("A26.05.019.003")
                .Build());
        sluch.Usls.Add(
            new UslBuilder()
                .WithIdServ("USL-2")
                .WithCodeUsl("A09.05.042")
                .Build());

        sluch.Usls.Add(
             new UslBuilder()
                 .WithIdServ("USL-2")
                 .WithCodeUsl("A09.05.042")
                 .Build());

        var zak = new ZakSluchBuilder()
            .WithIdsp(28)
            .WithLpu("070561")
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        var error = Assert.Single(result);

        Assert.Equal("003F.07.0139", error.OSHIB);
        Assert.Contains("Для IDSP=28 найденные услуги гепатитного комплекса должны в точности", error.COMMENT);
    }

    [Fact]
    public void Run_WhenIdspNoUsls_ReturnsEmpy()
    {
        // arrange 

        var sluch = new SluchBuilder()
            .Build();

        var zak = new ZakSluchBuilder()
            .WithIdsp(28)
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        Assert.Empty(result);
    }

    [Fact]
    public void Run_WhenIdspNoComplexUsls_ReturnsEmpy()
    {
        // arrange 

        var sluch = new SluchBuilder()
            .Build();

        sluch.Usls.Add(
          new UslBuilder()
              .WithIdServ("USL-2")
              .WithCodeUsl("B03.05.042")
              .Build());

        var zak = new ZakSluchBuilder()
            .WithIdsp(28)
            .Build();

        zak.Sluchs.Add(sluch);
        sluch.ZakSluch = zak;

        var schet = new SchetBuilder()
            .Build();

        schet.ZakSluchs.Add(zak);
        zak.Schet = schet;

        var sut = new M0139UslsGepatitCheck();

        // act
        var result = sut.Run(schet);

        // assert
        Assert.Empty(result);
    }


}

using FLK_TFOMS.FLK.Q22.M003F;
using FLK_TFOMS.Services;
using FLK_TFOMS.TESTS.Builders;
using MIS.Model.Classificators;
using MIS.Model.Classificators.Local;
using System;
using System.Collections.Generic;
using System.Text;

namespace FLK_TFOMS.TESTS.FlkTests;

public class M0141CentrAmkOnkOidUslTests
{
    [Collection("NonParallel Classificators")]
    public class M0138UslAmbTrombTests : IDisposable
    {
        public M0138UslAmbTrombTests()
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
            dict.Get_sPMO_F033.Clear();
        }

        [Fact]
        public void Run_WhenAllCorrect_ReturnsEmpty()
        {
            ResetClassificators();
            // arrange
            var dict = new ClassificatorsDictionary();

            var f033 = new SPMO_F033
            {
                VID_SPMO = "Центр амбулаторной онкологической помощи",
                OID_SPMO = "1.2.643.5.1.13.13.12.2.7.566.0.329342",
                UIDSPMO = "07202601700031048",
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31),

            };
            dict.Get_sPMO_F033.Add(f033);

            var sluch = new SluchBuilder()
                .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
                .AddUsl(new UslBuilder()
                    .WithCodeUsl("A13.29.009.888")
                    .WithLpu("070807")
                    .WithLpuFfoms("07202601700031048"))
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

            var sut = new M0141CentrAmkOnkOidUsl();

            // act
            var result = sut.Run(schet);

            // assert
            Assert.Empty(result);
        }

        [Fact]
        public void Run_WhenBrokenSp_ReturnsError()
        {
            ResetClassificators();
            // arrange
            var dict = new ClassificatorsDictionary();
            var f033 = new SPMO_F033
            {
                VID_SPMO = "Центр амбулаторной онкологической помощи",
                OID_SPMO = "1.2.643.5.1.13.13.12.2.7.566.0.329342",
                UIDSPMO = "07202601700031048",
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31),

            };
            dict.Get_sPMO_F033.Add(f033);

            var sluch = new SluchBuilder()
                .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
                .AddUsl(new UslBuilder()
                    .WithCodeUsl("A13.29.009.888")
                    .WithLpu("070807")
                    .WithLpuFfoms("111111"))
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

            var sut = new M0141CentrAmkOnkOidUsl();

            // act
            var result = sut.Run(schet);

            // assert
            var error = Assert.Single(result);

            Assert.Contains("Улусга A13.29.009.888 для idsp = 29 может оказываться только в Центре амбулаторной онкологической помощи", error.COMMENT);
        }

        [Fact]
        public void Run_WhenAnnotherLpu_ReturnsEmpty()
        {
            ResetClassificators();
            // arrange
            var dict = new ClassificatorsDictionary();
            var f033 = new SPMO_F033
            {
                VID_SPMO = "Центр амбулаторной онкологической помощи",
                OID_SPMO = "1.2.643.5.1.13.13.12.2.7.566.0.329342",
                UIDSPMO = "07202601700031048",
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31),

            };
            dict.Get_sPMO_F033.Add(f033);

            var sluch = new SluchBuilder()
                .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
                .AddUsl(new UslBuilder()
                    .WithCodeUsl("A13.29.009.888")
                    .WithLpu("321321")
                    .WithLpuFfoms("111111"))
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

            var sut = new M0141CentrAmkOnkOidUsl();

            // act
            var result = sut.Run(schet);

            // assert
            Assert.Empty(result);

        }
        [Fact]
        public void Run_WhenAnnotherIdsp_ReturnsEmpty()
        {
            ResetClassificators();
            // arrange
            var dict = new ClassificatorsDictionary();

            var f033 = new SPMO_F033
            {
                VID_SPMO = "Центр амбулаторной онкологической помощи",
                OID_SPMO = "1.2.643.5.1.13.13.12.2.7.566.0.329342",
                UIDSPMO = "07202601700031048",
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31),

            };
            dict.Get_sPMO_F033.Add(f033);

            var sluch = new SluchBuilder()
                .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
                .AddUsl(new UslBuilder()
                    .WithCodeUsl("A13.29.009.888")
                    .WithLpu("070807")
                    .WithLpuFfoms("07202601700031048"))
                .Build();



            var zak = new ZakSluchBuilder()
                .WithFileName("A070001_26041")
                .WithIdsp(1)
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

            var sut = new M0141CentrAmkOnkOidUsl();

            // act
            var result = sut.Run(schet);

            // assert
            Assert.Empty(result);
        }
    }
}
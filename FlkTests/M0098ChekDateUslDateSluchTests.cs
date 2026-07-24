using FLK_TFOMS.FLK.Q22.M003F;
using FLK_TFOMS.TESTS.Builders;
using MIS.Model.Med;
using System;
using System.Collections.Generic;
using System.Text;

namespace FLK_TFOMS.TESTS.FlkTests
{
    public class M0098ChekDateUslDateSluchTests
    {
        private static readonly DateTime CaseStart = new(2026, 6, 1);
        private static readonly DateTime CaseEnd = new(2026, 6, 10);

        [Fact]
        public void Run_ShouldReturnNoErrors_WhenCheckedUslDatesEqualSluchDates()
        {
            var zak = CreateZakSluch();
            var sluch = CreateSluch(CaseStart, CaseEnd);

            sluch.Usls.Add(CreateUsl(
                codeUsl: "A09.05.028",
                dateIn: CaseStart,
                dateOut: CaseEnd));

            zak.Sluchs.Add(sluch);

            var schet = CreateSchet(zak);

            var result = new M0098ChekDateUslDateSluch().Run(schet);

            Assert.Empty(result);
        }

        [Fact]
        public void Run_ShouldCreateTwoErrors_WhenCheckedUslStartAndEndDatesDoNotEqualSluchDates()
        {
            var zak = CreateZakSluch();
            var sluch = CreateSluch(CaseStart, CaseEnd);

            sluch.Usls.Add(CreateUsl(
                codeUsl: "B01.001",
                dateIn: CaseStart.AddDays(1),
                dateOut: CaseEnd.AddDays(-1)));

            zak.Sluchs.Add(sluch);

            var schet = CreateSchet(zak);

            var result = new M0098ChekDateUslDateSluch().Run(schet);

            Assert.Equal(2, result.Count);
            Assert.All(result, flk => Assert.Equal("003K.07.0098", flk.OSHIB));

            Assert.Contains(result, flk =>
                flk.COMMENT.Contains("Дата начала первой учитываемой услуги"));

            Assert.Contains(result, flk =>
                flk.COMMENT.Contains("Дата окончания последней учитываемой услуги"));
        }

        [Fact]
        public void Run_ShouldIgnoreExcludedUsl_WhenIdspIsNot28()
        {
            var zak = CreateZakSluch(idsp: 29);
            var sluch = CreateSluch(CaseStart, CaseEnd);

            sluch.Usls.Add(CreateUsl(
                codeUsl: "A26.06.041.002",
                dateIn: CaseStart.AddDays(1),
                dateOut: CaseEnd.AddDays(-1)));

            zak.Sluchs.Add(sluch);

            var schet = CreateSchet(zak);

            var result = new M0098ChekDateUslDateSluch().Run(schet);

            Assert.Empty(result);
        }

        [Fact]
        public void Run_ShouldCheckExcludedUsl_WhenIdspIs28()
        {
            var zak = CreateZakSluch(idsp: 28);
            var sluch = CreateSluch(CaseStart, CaseEnd);

            sluch.Usls.Add(CreateUsl(
                codeUsl: "A26.06.041.002",
                dateIn: CaseStart.AddDays(1),
                dateOut: CaseEnd.AddDays(-1)));

            zak.Sluchs.Add(sluch);

            var schet = CreateSchet(zak);

            var result = new M0098ChekDateUslDateSluch().Run(schet);

            Assert.Equal(2, result.Count);
            Assert.All(result, flk => Assert.Equal("003K.07.0098", flk.OSHIB));
        }

        [Fact]
        public void Run_ShouldSkipDFile()
        {
            var zak = CreateZakSluch(filename: "D070001_TEST");
            var sluch = CreateSluch(CaseStart, CaseEnd);

            sluch.Usls.Add(CreateUsl(
                codeUsl: "B01.001",
                dateIn: CaseStart.AddDays(1),
                dateOut: CaseEnd.AddDays(-1)));

            zak.Sluchs.Add(sluch);

            var schet = CreateSchet(zak);

            var result = new M0098ChekDateUslDateSluch().Run(schet);

            Assert.Empty(result);
        }

        [Fact]
        public void Run_ShouldFindError_WhenCheckedUslDiffersButIgnoredUslMasksDates()
        {
            var zak = CreateZakSluch(idsp: 29);
            var sluch = CreateSluch(CaseStart, CaseEnd);

            // Эта услуга исключается, потому что IDSP != 28.
            // Она совпадает с датами случая и может замаскировать ошибку,
            // если считать Min/Max по всем услугам.
            sluch.Usls.Add(CreateUsl(
                codeUsl: "A26.06.041.002",
                dateIn: CaseStart,
                dateOut: CaseEnd,
                idserv: "IGNORED"));

            // Эта услуга учитывается и должна дать ошибку.
            sluch.Usls.Add(CreateUsl(
                codeUsl: "B01.001",
                dateIn: CaseStart.AddDays(1),
                dateOut: CaseEnd.AddDays(-1),
                idserv: "CHECKED"));

            zak.Sluchs.Add(sluch);

            var schet = CreateSchet(zak);

            var result = new M0098ChekDateUslDateSluch().Run(schet);

            Assert.Equal(2, result.Count);
            Assert.All(result, flk => Assert.Equal("003K.07.0098", flk.OSHIB));
        }

        private static Schet CreateSchet(params ZakSluch[] zakSluchs)
        {
            var schet = new Schet(
                regionId: 7,
                filename: "M070001_TEST",
                data: DateTime.Today,
                cokato: "07000",
                code: 1,
                year: 2026,
                month: 6,
                nschet: "070001-6-2026",
                dschet: DateTime.Today,
                summav: 0m,
                summap: 0m);

            foreach (var zak in zakSluchs)
            {
                zak.Schet = schet;
                schet.ZakSluchs.Add(zak);

                foreach (var sluch in zak.Sluchs)
                {
                    sluch.ZakSluch = zak;

                    foreach (var usl in sluch.Usls)
                    {
                        usl.Sluch = sluch;
                    }
                }
            }

            return schet;
        }

        private static ZakSluch CreateZakSluch(
            int idsp = 29,
            int uslOk = 3,
            string filename = "M070001_TEST")
        {
            return new ZakSluch(
                nzap: 1,
                idcase: 1001,
                uslok: uslOk,
                vidpom: 13,
                lpu: "070001",
                datez1: CaseStart,
                datez2: CaseEnd,
                idsp: idsp,
                sumv: 0m,
                vpolis: 3,
                w: 1,
                dr: new DateTime(1980, 1, 1),
                novor: "0")
            {
                FILENAME = filename,
                IDCASEL = 1001,
                ID_PAC = "PACIENT_1"
            };
        }

        private static Sluch CreateSluch(DateTime date1, DateTime date2)
        {
            return new Sluch(
                slid: "SL_1",
                nhistory: "HISTORY_1",
                date_1: date1,
                date_2: date2,
                dsonk: 0,
                summ: 0m)
            {
                DS1 = "I10",
                VERS_SPEC = "V021",
                PROFIL = 1
            };
        }

        private static Usl CreateUsl(
            string codeUsl,
            DateTime dateIn,
            DateTime dateOut,
            string idserv = "USL_1")
        {
            return new Usl(
                idserv: idserv,
                lpu: "070001",
                datein: dateIn,
                dateout: dateOut,
                ds: "I10",
                codeusl: codeUsl,
                usl: "Тестовая услуга",
                kolusl: 1m,
                sumusl: 0m);
        }
    }
}

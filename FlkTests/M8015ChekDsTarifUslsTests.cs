using FLK_TFOMS.FLK.Q22.M003F;
using FLK_TFOMS.Services;
using FLK_TFOMS.TESTS.Builders;
using MIS.Model.Classificators.Local;

namespace FLK_TFOMS.TESTS.FlkTests
{
    [Collection("NonParallel Classificators")]
    public class M8015ChekDsTarifUslsTests : IDisposable
    {
        public M8015ChekDsTarifUslsTests()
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
            dict.Get_GroupOfService.Clear();
            dict.Get_UslClinicLocal.Clear();
        }

        [Fact]
        public void Run_WhenNoMatchingGroupOfService_ReturnsTarifError()
        {
            // arrange
            ResetClassificators();

            var sluch = new SluchBuilder()
                .WithSlId("SL-1")
                .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
                .WithDs1("I11.9")
                .WithPrvs(97)
                .WithProfil(158)
                .WithPcel("1.3")
                .WithMop("1")
                .WithSum(1000m)
                .Build();

            sluch.TARIF = 555m;
            sluch.DET = 0;

            sluch.Usls.Add(
                new UslBuilder()
                    .WithIdServ("USL-1")
                    .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
                    .WithDs("I11.9")
                    .WithCodeUsl("A01.01.001")
                    .WithSum(100m)
                    .Build());

            var zak = new ZakSluchBuilder()
                .WithFileName("A070001_26041")
                .WithUslOk(3)
                .WithIdsp(30)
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

            var sut = new M8015ChekDsTarifUsls();

            // act
            var result = sut.Run(schet);

            // assert
            var error = Assert.Single(result);

            Assert.Equal("003F.07.8015", error.OSHIB);
            Assert.Equal("S_L", error.BAS_EL);
            Assert.Equal("TARIF", error.IM_POL);
            Assert.Equal(zak.N_ZAP, error.N_ZAP);
            Assert.Equal(zak.IDCASEL, error.IDCASE);
            Assert.Equal(zak.ID_PAC, error.ID_PAC);
            Assert.Equal(sluch.SL_ID, error.SL_ID);
            Assert.Equal("555", error.CONT_ER);
            Assert.Contains("Неверный тариф диспансерного наблюдения", error.COMMENT);
        }

        [Fact]
        public void Run_WhenMandatoryServiceIsMissing_ReturnsFlk8015()
        {
            // arrange
            ResetClassificators();
            var dict = new ClassificatorsDictionary();

            var date = new DateTime(2026, 4, 10);

            // 1) Группа услуг, которая ДОЛЖНА подойти под случай
            var group = new GroupOfService
            {
                Id = 100,
                Name = "ДН тестовая группа",
                Mops = ["1"],
                PRVSs = [97],
                Pcels = ["1.3"],
                Idsps = [30],
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31)
            };

            group.GroupOfServiceTarifs.Add(new GroupOfServiceTarif
            {
                GroupOfServiceId = group.Id,
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31),
                GrownTarif = 555m
            });

            // MKB можно не добавлять:
            // в коде, если для группы нет подходящих GroupOfServiceMKB, проходит ветка ": 1 == 1"

            dict.Get_GroupOfService.Add(group);

            // 2) Допустимые услуги для этой группы
            // Код 001 присутствует в случае
            dict.Get_UslClinicLocal.Add(new UslClinicLocal
            {
                GroupOfServiseId = group.Id,
                Kod = "A01.01.001",
                Mandatory = false,
                Multiplicity = false,
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31)
            });

            // Код 002 обязателен, но мы его НЕ добавим в случай
            dict.Get_UslClinicLocal.Add(new UslClinicLocal
            {
                GroupOfServiseId = group.Id,
                Kod = "A01.01.002",
                Mandatory = true,
                Multiplicity = false,
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31)
            });

            // 3) Случай, который подходит под фильтр правила
            var sluch = new SluchBuilder()
                .WithSlId("SL-1")
                .WithDates(date, date)
                .WithDs1("I11.9")
                .WithPrvs(97)
                .WithProfil(158)
                .WithPcel("1.3")
                .WithMop("1")
                .WithSum(1000m)
                .Build();

            sluch.TARIF = 555m; // должен совпасть с GrownTarif
            sluch.DET = 0;      // взрослый, значит берётся GrownTarif

            // Две услуги одного и того же допустимого кода:
            // - чтобы не сработала ошибка "минимальное количество услуг < 2"
            // - чтобы не было ошибки "услуга не входит в перечень"
            // - и не было проверки порядка .001/.002, т.к. distinct == 1
            sluch.Usls.Add(
                new UslBuilder()
                    .WithIdServ("USL-1")
                    .WithDates(date, date)
                    .WithDs("I11.9")
                    .WithCodeUsl("A01.01.001")
                    .WithSum(100m)
                    .Build());

            sluch.Usls.Add(
                new UslBuilder()
                    .WithIdServ("USL-2")
                    .WithDates(date.AddDays(1), date.AddDays(1))
                    .WithDs("I11.9")
                    .WithCodeUsl("A01.01.001")
                    .WithSum(100m)
                    .Build());

            var zak = new ZakSluchBuilder()
                .WithFileName("A070001_26041")
                .WithUslOk(3)
                .WithIdsp(30)
                .WithDates(date, date)
                .Build();

            zak.Sluchs.Add(sluch);
            sluch.ZakSluch = zak;

            var schet = new SchetBuilder()
                .WithFileName("A070001_26041")
                .WithPeriod(2026, 4)
                .Build();

            schet.ZakSluchs.Add(zak);
            zak.Schet = schet;

            var sut = new M8015ChekDsTarifUsls();

            // act
            var result = sut.Run(schet);

            // assert
            var error = Assert.Single(result);

            Assert.Equal("003F.07.8015", error.OSHIB);
            Assert.Equal("USL", error.BAS_EL);
            Assert.Equal("CODE_USL", error.IM_POL);
            Assert.Equal(zak.N_ZAP, error.N_ZAP);
            Assert.Equal(zak.IDCASEL, error.IDCASE);
            Assert.Equal(zak.ID_PAC, error.ID_PAC);
            Assert.Equal(sluch.SL_ID, error.SL_ID);
            Assert.Contains("Отсутствует обязательная услуга", error.COMMENT);
            Assert.Contains("A01.01.002", error.COMMENT);
        }
    }
}

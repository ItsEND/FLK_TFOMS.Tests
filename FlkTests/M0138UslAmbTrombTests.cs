using FLK_TFOMS.FLK.Q22.M003F;
using FLK_TFOMS.Services;
using FLK_TFOMS.TESTS.Builders;
using MIS.Model.Classificators.Local;

namespace FLK_TFOMS.TESTS.FlkTests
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
            dict.Get_GroupOfService.Clear();
            dict.Get_UslClinicLocal.Clear();
        }

        /// <summary>
        /// Когда USL_OK = 4 должна быть обязательная услуга. Проверка на неправильную услугу
        /// </summary>
        [Fact]
        public void Run_WhenNoMatchingCodeUsl_ReturnsTarifError()
        {
            ResetClassificators();
            // arrange

            var dict = new ClassificatorsDictionary();

            var date = new DateTime(2026, 4, 10);

            // 1) Группа услуг, которая ДОЛЖНА подойти под случай
            var group = new GroupOfService
            {
                Id = 134,
                Name = "ДН тестовая группа",
                Mops = ["1"],
                PRVSs = [97],
                Pcels = ["1.3"],
                Idsps = [24],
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

            dict.Get_GroupOfService.Add(group);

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
                    .WithCodeUsl("A01.01.001") //неправильная услуга
                    .WithSum(100m)
                    .Build());

            var zak = new ZakSluchBuilder()
                .WithFileName("A070001_26041")
                .WithUslOk(4)
                .WithIdsp(24)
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

            var sut = new M0138UslAmbTromb();

            // act
            var result = sut.Run(schet);

            // assert
            var error = Assert.Single(result);

            Assert.Equal("003F.00.0138", error.OSHIB);
            Assert.Equal("SL", error.BAS_EL);
            Assert.Equal("USL", error.IM_POL);
            Assert.Equal(zak.N_ZAP, error.N_ZAP);
            Assert.Equal(zak.IDCASEL, error.IDCASE);
            Assert.Equal(zak.ID_PAC, error.ID_PAC);
            Assert.Equal(sluch.SL_ID, error.SL_ID);
            Assert.Contains("Для данного тарифа при IDSP=24 отсутствует обязательная услуга тромболизиса. ", error.COMMENT);
        }

        /// <summary>
        /// Нет услуги ошибка
        /// </summary>
        [Fact]
        public void Run_WhenNoCodeUsl_ReturnsUslError()
        {
            ResetClassificators();
            // arrange

            var dict = new ClassificatorsDictionary();

            var date = new DateTime(2026, 4, 10);

            // 1) Группа услуг, которая ДОЛЖНА подойти под случай
            var group = new GroupOfService
            {
                Id = 134,
                Name = "ДН тестовая группа",
                Mops = ["1"],
                PRVSs = [97],
                Pcels = ["1.3"],
                Idsps = [24],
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

            dict.Get_GroupOfService.Add(group);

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
            

            var zak = new ZakSluchBuilder()
                .WithFileName("A070001_26041")
                .WithUslOk(4)
                .WithIdsp(24)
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

            var sut = new M0138UslAmbTromb();

            // act
            var result = sut.Run(schet);

            // assert
            var error = Assert.Single(result);

            Assert.Equal("003F.00.0138", error.OSHIB);
            Assert.Equal("SL", error.BAS_EL);
            Assert.Equal("USL", error.IM_POL);
            Assert.Equal(zak.N_ZAP, error.N_ZAP);
            Assert.Equal(zak.IDCASEL, error.IDCASE);
            Assert.Equal(zak.ID_PAC, error.ID_PAC);
            Assert.Equal(sluch.SL_ID, error.SL_ID);
            Assert.Contains("Для данного тарифа при IDSP=24 отсутствует услуга. ", error.COMMENT);
        }

        /// <summary>
        /// Тариф не тромболизиса, но услуга верная
        /// </summary>
        [Fact]
        public void Run_WhenNoMatchingTarif_ReturnsOk()
        {
            ResetClassificators();
            // arrange

            var dict = new ClassificatorsDictionary();

            var date = new DateTime(2026, 4, 10);

            // 1) Группа услуг, которая ДОЛЖНА подойти под случай
            var group = new GroupOfService
            {
                Id = 134,
                Name = "ДН тестовая группа",
                Mops = ["1"],
                PRVSs = [97],
                Pcels = ["1.3"],
                Idsps = [24],
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31)
            };

            group.GroupOfServiceTarifs.Add(new GroupOfServiceTarif
            {
                GroupOfServiceId = group.Id,
                DATEBEG = new DateTime(2026, 1, 1),
                DATEEND = new DateTime(2026, 12, 31),
                GrownTarif = 555m,
                ChildTarif = 100m
            });

            dict.Get_GroupOfService.Add(group);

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
            sluch.DET = 1;

            sluch.Usls.Add(
                new UslBuilder()
                    .WithIdServ("USL-1")
                    .WithDates(new DateTime(2026, 4, 10), new DateTime(2026, 4, 10))
                    .WithDs("I11.9")
                    .WithCodeUsl("A25.30.036.001")
                    .WithSum(100m)
                    .Build());

            var zak = new ZakSluchBuilder()
                .WithFileName("A070001_26041")
                .WithUslOk(4)
                .WithIdsp(24)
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

            var sut = new M0138UslAmbTromb();

            // act
            var result = sut.Run(schet);

            // assert
            Assert.Empty(result);
        }
    }
}

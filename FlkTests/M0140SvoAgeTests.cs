using FLK_TFOMS.FLK.Q22.M003F;
using FLK_TFOMS.TESTS.Builders;


namespace FLK_TFOMS.TESTS.FlkTests
{
    public class M0140SvoAgeTests
    {
        [Theory]
        [InlineData("2026-01-01", "2008-01-02")] // 17 лет 364 дня
        [InlineData("2026-05-10", "2008-05-11")] // еще нет 18
        [InlineData("2026-12-31", "2009-01-01")] // 17 лет
        [InlineData("2026-04-15", "2010-04-16")] // 15 лет 364 дня
        [InlineData("2026-04-15", "2020-04-15")] // 6 лет
        [InlineData("2026-04-23", "2008-04-24")] // < 18, не хватило 1 дня
        public void Run_WhenDetAndSVO_ReturnsError(DateTime date, DateTime age)
        {
            // arrange
            var zak = new ZakSluchBuilder()
                .WithDates(date, date)
                .Build();

            zak.FILENAME = "T123456";
            zak.SOC = "035";
            zak.DR = age;


            var schet = new SchetBuilder().Build();
            schet.ZakSluchs.Add(zak);
            zak.Schet = schet;

            var sut = new M0140SvoAge();

            // act
            var result = sut.Run(schet);

            // assert
            var flk = Assert.Single(result);

            Assert.Contains("Ребенок не может быть ветераном СВО", flk.COMMENT);
        }

        [Theory]
        [InlineData("2026-01-01", "2008-01-02")] // 17 лет 364 дня
        [InlineData("2026-05-10", "2008-05-11")] // еще нет 18
        [InlineData("2026-12-31", "2009-01-01")] // 17 лет
        [InlineData("2026-04-15", "2010-04-16")] // 15 лет 364 дня
        [InlineData("2026-04-15", "2020-04-15")] // 6 лет
        [InlineData("2026-04-23", "2008-04-24")] // < 18, не хватило 1 дня
        public void Run_WhenDetAndSVOInv_ReturnsError(DateTime date, DateTime age)
        {
            // arrange
            var zak = new ZakSluchBuilder()
                .WithDates(date, date)
                .Build();

            zak.FILENAME = "T123456";
            zak.SOC = "813";
            zak.DR = age;


            var schet = new SchetBuilder().Build();
            schet.ZakSluchs.Add(zak);
            zak.Schet = schet;

            var sut = new M0140SvoAge();

            // act
            var result = sut.Run(schet);

            // assert
            var flk = Assert.Single(result);

            Assert.Contains("Ребенок не может быть ветераном СВО", flk.COMMENT);
        }

        [Theory]
        [InlineData("2026-04-23", "2008-04-23")] // ровно 18, НЕ подходит под < 18
        [InlineData("2026-04-23", "2008-04-22")] // уже 18+, НЕ подходит
        public void Run_WhenGrownAndSVO_ReturnsEmpty(DateTime date, DateTime age)
        {
            // arrange
            var zak = new ZakSluchBuilder()
                .WithDates(date, date)
                .Build();

            zak.FILENAME = "T123456";
            zak.SOC = "035";
            zak.DR = age;


            var schet = new SchetBuilder().Build();
            schet.ZakSluchs.Add(zak);
            zak.Schet = schet;

            var sut = new M0140SvoAge();

            // act
            var result = sut.Run(schet);

            // assert
            Assert.Empty(result);
        }


        [Theory]
        [InlineData("2026-04-23", "2008-04-23")] // ровно 18, НЕ подходит под < 18
        [InlineData("2026-04-23", "2008-04-22")] // уже 18+, НЕ подходит
        public void Run_WhenGrownAndSVOInv_ReturnsEmpty(DateTime date, DateTime age)
        {
            // arrange
            var zak = new ZakSluchBuilder()
                .WithDates(date, date)
                .Build();

            zak.FILENAME = "T123456";
            zak.SOC = "813";
            zak.DR = age;


            var schet = new SchetBuilder().Build();
            schet.ZakSluchs.Add(zak);
            zak.Schet = schet;

            var sut = new M0140SvoAge();

            // act
            var result = sut.Run(schet);

            // assert
            Assert.Empty(result);
        }
    }
}

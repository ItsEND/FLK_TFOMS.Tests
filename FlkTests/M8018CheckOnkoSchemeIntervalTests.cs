//using FLK_TFOMS.FLK.Q22.M003F;
//using FLK_TFOMS.Services;
//using FLK_TFOMS.TESTS.Builders;
//using MIS.Model.Classificators.Local;
//using MIS.Model.Med;

//namespace FLK_TFOMS.TESTS.FlkTests;

//[Collection("NonParallel Classificators")]
//public sealed class M8018CheckOnkoSchemeIntervalTests
//{
//    private const string SchemeCode = "sh0024";

//    private const string DefaultEnp = "1234567890123456";

//    private const string Fam = "Иванов";

//    private const string Im = "Иван";

//    private const string Ot = "Иванович";

//    private static readonly DateTime Dr = new(1990, 1, 1);

//    [Fact]
//    public void Run_WhenFileDoesNotStartWithC_ReturnsNoErrors()
//    {
//        // arrange
//        var previous = BuildHistoricalCase(
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,7,14");

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3),
//            fileName: "A070001_26041");

//        var sut = CreateSut(previous);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenHistoricalCaseIsNotFound_ReturnsNoErrors()
//    {
//        // arrange
//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3));

//        var sut = CreateSut();

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenSeveralRulesAreViolated_ReturnsOnlyOneError()
//    {
//        // arrange
//        var previous = BuildHistoricalCase(
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 5),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,7,14");

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3));

//        var sut = CreateSut(previous);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8018", error.OSHIB);
//        Assert.Equal("S_L", error.BAS_EL);
//        Assert.Equal("DATE_1", error.IM_POL);

//        Assert.Equal(current.Zak.N_ZAP, error.N_ZAP);
//        Assert.Equal(current.Zak.IDCASEL, error.IDCASE);
//        Assert.Equal(current.Zak.ID_PAC, error.ID_PAC);
//        Assert.Equal(current.Sluch.SL_ID, error.SL_ID);

//        Assert.Equal("03.04.2026", error.CONT_ER);

//        Assert.Contains(
//            "Выявлено фактическое пересечение периодов лечения",
//            error.COMMENT);

//        Assert.Contains(
//            "Предыдущая схема: sh0024",
//            error.COMMENT);

//        Assert.Contains(
//            "Предыдущий IDCASE: 900001",
//            error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenGapIsLessThanMinimum_ReturnsMinimumGapError()
//    {
//        // arrange
//        var previous = BuildHistoricalCase(
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            cycleDays: 21,
//            minAllowedGapDays: 7,

//            // Смещение 5 добавлено намеренно:
//            // строгая проверка смещений должна пройти,
//            // а ошибка должна возникнуть именно по минимальному интервалу.
//            allowedOffsetsCsv: "0,5,7,14");

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 6),
//            date2: new DateTime(2026, 4, 6));

//        var sut = CreateSut(previous);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8018", error.OSHIB);

//        Assert.Contains(
//            "начался раньше минимально разрешённого срока",
//            error.COMMENT);

//        Assert.Contains(
//            "Минимальный разрешённый интервал: 7",
//            error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenOffsetInsideCycleIsNotAllowed_ReturnsOffsetError()
//    {
//        // arrange
//        var previous = BuildHistoricalCase(
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,7,14");

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 11),
//            date2: new DateTime(2026, 4, 11));

//        var sut = CreateSut(previous);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8018", error.OSHIB);

//        Assert.Contains(
//            "Интервал внутри цикла не соответствует разрешённым дням введения",
//            error.COMMENT);

//        Assert.Contains(
//            "Допустимые смещения внутри цикла: 0,7,14",
//            error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenOffsetIsAllowed_ReturnsNoErrors()
//    {
//        // arrange
//        var previous = BuildHistoricalCase(
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,7,14");

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 8),
//            date2: new DateTime(2026, 4, 8));

//        var sut = CreateSut(previous);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenCycleIsCompleted_ReturnsNoErrors()
//    {
//        // arrange
//        var previous = BuildHistoricalCase(
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,7,14");

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 22),
//            date2: new DateTime(2026, 4, 22));

//        var sut = CreateSut(previous);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenEnpIsAbsentInHistoryButFioDrMatches_FindsPreviousCase()
//    {
//        // arrange
//        var previous = BuildHistoricalCase(
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,5,7,14",

//            // Историческая запись не содержит ЕНП.
//            // Должен сработать резервный поиск по ФИО и дате рождения.
//            enp: string.Empty);

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 6),
//            date2: new DateTime(2026, 4, 6),
//            enp: DefaultEnp);

//        var sut = CreateSut(previous);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8018", error.OSHIB);

//        Assert.Contains("начался раньше минимально разрешённого срока", error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenSeveralHistoricalCasesExist_UsesLatestPreviousCase()
//    {
//        // arrange
//        var oldCase = BuildHistoricalCase(
//            idCasel: 900001,
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,5,7,14");

//        var latestCase = BuildHistoricalCase(
//            idCasel: 900002,
//            date1: new DateTime(2026, 4, 10),
//            date2: new DateTime(2026, 4, 10),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,5,7,14");

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 15),
//            date2: new DateTime(2026, 4, 15));

//        var sut = CreateSut(oldCase, latestCase);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Contains(
//            "Предыдущий IDCASE: 900002",
//            error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenCritDoesNotMatchKnownScheme_ReturnsNoErrors()
//    {
//        // arrange
//        var previous = BuildHistoricalCase(
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            cycleDays: 21,
//            minAllowedGapDays: 7,
//            allowedOffsetsCsv: "0,7,14");

//        var current = BuildCurrentCase(
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3),
//            schemeCode: "unknown-scheme");

//        var sut = CreateSut(previous);

//        // act
//        var result = sut.Run(current.Schet);

//        // assert
//        Assert.Empty(result);
//    }



//    private static M8020CheckOnkoSchemeIntervalReestr CreateSut(params OnkoSchemeFlkCase[] historicalCases)
//    {
//        var lookup = new OnkoSchemeFlkLookup(historicalCases);

//        return new M8018CheckOnkoSchemeInterval(lookup);
//    }

//    private static CurrentCase BuildCurrentCase(
//        DateTime date1,
//        DateTime date2,
//        string fileName = "C070001_26041",
//        string? enp = DefaultEnp,
//        string schemeCode = SchemeCode)
//    {
//        var sluch = new SluchBuilder()
//            .WithId(200)
//            .WithSlId("SL-CURRENT")
//            .WithDates(date1, date2)
//            .WithKsg(
//                new KsgBuilder()
//                    .WithId(300)
//                    .WithNKsg("st19.001")
//                    .WithCrits(schemeCode))
//            .Build();

//        var zak = new ZakSluchBuilder()
//            .WithId(100)
//            .WithIdCase(
//                idcase: 100001,
//                idcasel: 100001)
//            .WithFileName(fileName)
//            .WithDates(date1, date2)
//            .WithPatient(
//                fam: Fam,
//                im: Im,
//                ot: Ot,
//                dr: Dr,
//                enp: enp)
//            .AddSluch(sluch)
//            .Build();

//        var schet = new SchetBuilder()
//            .WithId(10)
//            .WithFileName(fileName)
//            .WithPeriod(2026, 4)
//            .AddZakSluch(zak)
//            .Build();

//        return new CurrentCase(schet, zak, sluch);
//    }

//    private static OnkoSchemeFlkCase BuildHistoricalCase(DateTime date1, DateTime date2, int? cycleDays, int? minAllowedGapDays, string allowedOffsetsCsv, long idCasel = 900001, string enp = DefaultEnp, string schemeCode = SchemeCode, string? compareKey = null)
//    {
//        return new OnkoSchemeFlkCase
//        {
//            Id = 1,
//            Pid = 1,

//            FioDrKey = OnkoSchemeFlkKeyNormalizer.BuildFioDrKey(Fam, Im, Ot, Dr),

//            Fam = Fam,
//            Im = Im,
//            Ot = Ot,
//            Dr = Dr,

//            Enp = enp,

//            Lpu = "070001",

//            IdCasel = idCasel,

//            ZakSluchId = 500,
//            SluchId = 600,

//            Date_1 = date1,
//            Date_2 = date2,

//            N_KSG = "st19.001",

//            SchemeCode = schemeCode,

//            SchemeMnn = "Тестовое МНН",

//            SchemeDescription = "Тестовая схема противоопухолевой лекарственной терапии",

//            CompareKey = compareKey ?? schemeCode,

//            CycleDays = cycleDays,

//            MinAllowedGapDays = minAllowedGapDays,

//            AllowedOffsetsCsv = allowedOffsetsCsv,

//            RuleKind = "STRICT_WITHIN_CYCLE",

//            SnapshotDate = new DateTime(2026, 4, 20)
//        };
//    }

//    private sealed record CurrentCase(Schet Schet, ZakSluch Zak, Sluch Sluch);
//}
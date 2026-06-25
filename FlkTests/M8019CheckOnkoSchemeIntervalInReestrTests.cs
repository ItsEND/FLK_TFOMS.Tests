//using FLK_TFOMS.FLK.Q22.M003F;
//using FLK_TFOMS.Services;
//using FLK_TFOMS.TESTS.Builders;
//using MIS.Model.Classificators.Local;
//using MIS.Model.Med;

//namespace FLK_TFOMS.TESTS.FlkTests;

//[Collection("NonParallel Classificators")]
//public sealed class M8020CheckOnkoSchemeIntervalInReestrTests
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
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            fileName: "A070001_26041");

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3),
//            fileName: "A070001_26041");

//        var schet = BuildSchet("A070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenOnlyOneCaseInRegistry_ReturnsNoErrors()
//    {
//        // arrange
//        var onlyCase = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1));

//        var schet = BuildSchet("C070001_26041", onlyCase);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenCasesOverlapInsideRegistry_ReturnsOverlapError()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 5));

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3));

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8019", error.OSHIB);
//        Assert.Equal("S_L", error.BAS_EL);
//        Assert.Equal("DATE_1", error.IM_POL);

//        Assert.Equal(second.N_ZAP, error.N_ZAP);
//        Assert.Equal(second.IDCASEL, error.IDCASE);
//        Assert.Equal(second.ID_PAC, error.ID_PAC);
//        Assert.Equal("SL-2", error.SL_ID);
//        Assert.Equal("03.04.2026", error.CONT_ER);

//        Assert.Contains("Выявлено фактическое пересечение периодов лечения", error.COMMENT);
//        Assert.Contains("Предыдущая схема: sh0024", error.COMMENT);
//        Assert.Contains("Предыдущий IDCASE: 100001", error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenSeveralRulesAreViolated_ReturnsOnlyOneError()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 5));

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3));

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8019", error.OSHIB);
//        Assert.Contains("Выявлено фактическое пересечение периодов лечения", error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenGapIsLessThanMinimum_ReturnsMinimumGapError()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1));

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 6),
//            date2: new DateTime(2026, 4, 6));

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,

//                // Смещение 5 специально разрешено,
//                // чтобы ошибка была именно по минимальному интервалу.
//                allowedOffsetsCsv: "0,5,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8019", error.OSHIB);
//        Assert.Contains("начался раньше минимально разрешённого срока", error.COMMENT);
//        Assert.Contains("Минимальный разрешённый интервал: 7", error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenOffsetInsideCycleIsNotAllowed_ReturnsOffsetError()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1));

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 11),
//            date2: new DateTime(2026, 4, 11));

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8019", error.OSHIB);
//        Assert.Contains("Интервал внутри цикла между случаями одного реестра", error.COMMENT);
//        Assert.Contains("Допустимые смещения внутри цикла: 0,7,14", error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenOffsetIsAllowed_ReturnsNoErrors()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1));

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 8),
//            date2: new DateTime(2026, 4, 8));

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenCycleIsCompleted_ReturnsNoErrors()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1));

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 22),
//            date2: new DateTime(2026, 4, 22));

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenPreviousCaseHasNoEnpButFioDrMatches_ReturnsError()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            enp: null);

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 6),
//            date2: new DateTime(2026, 4, 6),
//            enp: DefaultEnp);

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,5,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8019", error.OSHIB);
//        Assert.Contains("начался раньше минимально разрешённого срока", error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenDifferentPatientsInsideRegistry_ReturnsNoErrors()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            fam: "Иванов",
//            im: "Иван",
//            ot: "Иванович",
//            dr: new DateTime(1990, 1, 1),
//            enp: "1234567890123456");

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3),
//            fam: "Петров",
//            im: "Петр",
//            ot: "Петрович",
//            dr: new DateTime(1985, 5, 5),
//            enp: "9999999999999999");

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        Assert.Empty(result);
//    }

//    [Fact]
//    public void Run_WhenSeveralPreviousCasesExist_UsesLatestPreviousCase()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1));

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 10),
//            date2: new DateTime(2026, 4, 10));

//        var third = BuildZak(
//            nzap: 3,
//            idcase: 100003,
//            slId: "SL-3",
//            date1: new DateTime(2026, 4, 15),
//            date2: new DateTime(2026, 4, 15));

//        var schet = BuildSchet("C070001_26041", first, second, third);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,

//                // 9 дней между 01.04 и 10.04 разрешаем,
//                // чтобы ошибка возникла только между 10.04 и 15.04.
//                allowedOffsetsCsv: "0,5,7,9,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8019", error.OSHIB);
//        Assert.Contains("Предыдущий IDCASE: 100002", error.COMMENT);
//        Assert.Equal(third.N_ZAP, error.N_ZAP);
//        Assert.Equal(third.IDCASEL, error.IDCASE);
//    }

//    [Fact]
//    public void Run_WhenSchemesAreInSameCompareGroup_ReturnsError()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            schemeCode: "sh0024");

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 6),
//            date2: new DateTime(2026, 4, 6),
//            schemeCode: "sh0025");

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            // sh0024 индексируется как сопоставимая схема для sh0025.
//            BuildRule(
//                schemeCode: "sh0024",
//                compareKey: "sh0025",
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,5,7,14"),

//            BuildRule(
//                schemeCode: "sh0025",
//                compareKey: "sh0025",
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,5,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        var error = Assert.Single(result);

//        Assert.Equal("003F.07.8019", error.OSHIB);
//        Assert.Contains("Предыдущая схема: sh0024", error.COMMENT);
//        Assert.Contains("Предыдущий IDCASE: 100001", error.COMMENT);
//    }

//    [Fact]
//    public void Run_WhenCritIsUnknown_ReturnsNoErrors()
//    {
//        // arrange
//        var first = BuildZak(
//            nzap: 1,
//            idcase: 100001,
//            slId: "SL-1",
//            date1: new DateTime(2026, 4, 1),
//            date2: new DateTime(2026, 4, 1),
//            schemeCode: "unknown-scheme");

//        var second = BuildZak(
//            nzap: 2,
//            idcase: 100002,
//            slId: "SL-2",
//            date1: new DateTime(2026, 4, 3),
//            date2: new DateTime(2026, 4, 3),
//            schemeCode: "unknown-scheme");

//        var schet = BuildSchet("C070001_26041", first, second);

//        var sut = CreateSut(
//            BuildRule(
//                schemeCode: SchemeCode,
//                compareKey: SchemeCode,
//                cycleDays: 21,
//                minAllowedGapDays: 7,
//                allowedOffsetsCsv: "0,7,14"));

//        // act
//        var result = sut.Run(schet);

//        // assert
//        Assert.Empty(result);
//    }

//    private static M8020CheckOnkoSchemeIntervalReestr CreateSut(
//        params OnkoSchemeInterval[] rules)
//    {
        

//        return new M8020CheckOnkoSchemeIntervalReestr(lookup);
//    }

//    private static Schet BuildSchet(
//        string fileName,
//        params ZakSluch[] zaks)
//    {
//        var builder = new SchetBuilder()
//            .WithId(10)
//            .WithFileName(fileName)
//            .WithPeriod(2026, 4);

//        foreach (var zak in zaks)
//        {
//            builder.AddZakSluch(zak);
//        }

//        return builder.Build();
//    }

//    private static ZakSluch BuildZak(
//        int nzap,
//        long idcase,
//        string slId,
//        DateTime date1,
//        DateTime date2,
//        string fileName = "C070001_26041",
//        string schemeCode = SchemeCode,
//        string fam = Fam,
//        string im = Im,
//        string? ot = Ot,
//        DateTime? dr = null,
//        string? enp = DefaultEnp)
//    {
//        var sluch = new SluchBuilder()
//            .WithId(nzap * 100)
//            .WithSlId(slId)
//            .WithDates(date1, date2)
//            .WithKsg(
//                new KsgBuilder()
//                    .WithId(nzap * 1000)
//                    .WithNKsg("st19.001")
//                    .WithCrits(schemeCode))
//            .Build();

//        var zak = new ZakSluchBuilder()
//            .WithId(nzap * 10)
//            .WithIdCase(
//                idcase: (int)idcase,
//                idcasel: idcase)
//            .WithFileName(fileName)
//            .WithDates(date1, date2)
//            .WithPatient(
//                fam: fam,
//                im: im,
//                ot: ot,
//                dr: dr ?? Dr,
//                enp: enp)
//            .AddSluch(sluch)
//            .Build();

//        zak.N_ZAP = nzap;
//        zak.ID_PAC = $"PAC-{nzap:000}";

//        return zak;
//    }

//    private static OnkoSchemeFlkCase BuildRule(
//        string schemeCode,
//        string compareKey,
//        int? cycleDays,
//        int? minAllowedGapDays,
//        string allowedOffsetsCsv)
//    {
//        return new OnkoSchemeFlkCase
//        {
//            Id = 1,
//            Pid = null,

//            FioDrKey =
//                OnkoSchemeFlkKeyNormalizer.BuildFioDrKey(
//                    Fam,
//                    Im,
//                    Ot,
//                    Dr),

//            Fam = Fam,
//            Im = Im,
//            Ot = Ot,
//            Dr = Dr,

//            Enp = DefaultEnp,

//            Lpu = "070001",
//            IdCasel = 900001,
//            ZakSluchId = 500,
//            SluchId = 600,

//            Date_1 = new DateTime(2026, 1, 1),
//            Date_2 = new DateTime(2026, 1, 1),

//            N_KSG = "st19.001",

//            SchemeCode = schemeCode,
//            SchemeMnn = "Тестовое МНН",
//            SchemeDescription = "Тестовая схема",

//            CompareKey = compareKey,

//            CycleDays = cycleDays,
//            MinAllowedGapDays = minAllowedGapDays,
//            AllowedOffsetsCsv = allowedOffsetsCsv,
//            RuleKind = "STRICT_WITHIN_CYCLE",

//            SnapshotDate = new DateTime(2026, 4, 20)
//        };
//    }
//}
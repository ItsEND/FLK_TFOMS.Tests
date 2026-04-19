using MIS.Model.Classificators.Local;

namespace FLK_TFOMS.Tests.Builders;

public sealed class KsgKsDsBuilder
{
    private readonly KsgKsDs _item;

    public KsgKsDsBuilder()
    {
        _item = new KsgKsDs
        {
            Id = 1,
            Ksg = "st36.001",
            NaimKsg = "Тестовая КСГ",
            KOEF_Z = 1m,
            KOEF_UP = 1m,
            KOEF_D = 1m,
            KOEF_DZP = null,
            KodTarif = "TARIF-001",
            TypeKsg = 1,
            DurationGrownupBeg = 1,
            DurationGrownupEnd = 10,
            DurationChildrenBeg = 1,
            DurationChildrenEnd = 10,
            HospitalType = 1,
            Hir = 0,
            ProfilGroup = null,
            Surgical = false,
            ChemoTherapy = false,
            RadiationTherapy = false,
            ChemoRadiationTherapy = false,
            Reab = false,
            Onk = false,
            Level = null,
            DATEBEG = new DateTime(2026, 1, 1),
            DATEEND = null
        };
    }

    public KsgKsDsBuilder WithId(int id)
    {
        _item.Id = id;
        return this;
    }

    public KsgKsDsBuilder WithKsg(string ksg)
    {
        _item.Ksg = ksg;
        return this;
    }

    public KsgKsDsBuilder WithName(string name)
    {
        _item.NaimKsg = name;
        return this;
    }

    public KsgKsDsBuilder WithKodTarif(string kodTarif)
    {
        _item.KodTarif = kodTarif;
        return this;
    }

    public KsgKsDsBuilder WithTypeKsg(int typeKsg)
    {
        _item.TypeKsg = typeKsg;
        return this;
    }

    public KsgKsDsBuilder WithHospitalType(int hospitalType)
    {
        _item.HospitalType = hospitalType;
        return this;
    }

    public KsgKsDsBuilder WithHir(int hir)
    {
        _item.Hir = hir;
        return this;
    }

    public KsgKsDsBuilder WithProfilGroup(int? profilGroup)
    {
        _item.ProfilGroup = profilGroup;
        return this;
    }

    public KsgKsDsBuilder WithLevel(int? level)
    {
        _item.Level = level;
        return this;
    }

    public KsgKsDsBuilder WithCoefficients(
        decimal? koefZ = null,
        decimal? koefUp = null,
        decimal? koefD = null,
        decimal? koefDzp = null)
    {
        _item.KOEF_Z = koefZ;
        _item.KOEF_UP = koefUp;
        _item.KOEF_D = koefD;
        _item.KOEF_DZP = koefDzp;
        return this;
    }

    public KsgKsDsBuilder WithAdultDuration(int? beg, int? end)
    {
        _item.DurationGrownupBeg = beg;
        _item.DurationGrownupEnd = end;
        return this;
    }

    public KsgKsDsBuilder WithChildrenDuration(int? beg, int? end)
    {
        _item.DurationChildrenBeg = beg;
        _item.DurationChildrenEnd = end;
        return this;
    }

    public KsgKsDsBuilder WithFlags(
        bool surgical = false,
        bool chemoTherapy = false,
        bool radiationTherapy = false,
        bool chemoRadiationTherapy = false,
        bool reab = false,
        bool? onk = false)
    {
        _item.Surgical = surgical;
        _item.ChemoTherapy = chemoTherapy;
        _item.RadiationTherapy = radiationTherapy;
        _item.ChemoRadiationTherapy = chemoRadiationTherapy;
        _item.Reab = reab;
        _item.Onk = onk;
        return this;
    }

    public KsgKsDsBuilder WithDateRange(DateTime dateBeg, DateTime? dateEnd = null)
    {
        _item.DATEBEG = dateBeg;
        _item.DATEEND = dateEnd;
        return this;
    }

    public KsgKsDsBuilder BuildSelf(Action<KsgKsDs> setup)
    {
        setup(_item);
        return this;
    }

    public KsgKsDs Build() => _item;
}
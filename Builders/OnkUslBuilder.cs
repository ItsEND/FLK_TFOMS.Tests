using FLK_TFOMS.Tests.Builders;
using MIS.Model.Med;
using MIS.Model.Med.ValueObjects;

namespace FLK_TFOMS.TESTS.Builders;

public sealed class OnkUslBuilder
{
    private readonly OnkUsl _onkUsl;

    public OnkUslBuilder()
    {
        _onkUsl = new OnkUsl(usltip: 1)
        {
            HIR_TIP = null,
            LEK_TIP_L = null,
            LEK_TIP_V = null,
            PPTR = null,
            LUCH_TIP = null
        };
    }

    public OnkUslBuilder WithId(int id)
    {
        _onkUsl.Id = id;
        return this;
    }

    public OnkUslBuilder WithUslTip(int uslTip)
    {
        _onkUsl.USL_TIP = uslTip;
        return this;
    }

    public OnkUslBuilder WithHirTip(int? hirTip)
    {
        _onkUsl.HIR_TIP = hirTip;
        return this;
    }

    public OnkUslBuilder WithLekTipL(int? lekTipL)
    {
        _onkUsl.LEK_TIP_L = lekTipL;
        return this;
    }

    public OnkUslBuilder WithLekTipV(int? lekTipV)
    {
        _onkUsl.LEK_TIP_V = lekTipV;
        return this;
    }

    public OnkUslBuilder WithPptr(int? pptr)
    {
        _onkUsl.PPTR = pptr;
        return this;
    }

    public OnkUslBuilder WithLuchTip(int? luchTip)
    {
        _onkUsl.LUCH_TIP = luchTip;
        return this;
    }

    public OnkUslBuilder WithOnkSl(OnkSl onkSl)
    {
        _onkUsl.OnkSl = onkSl;
        _onkUsl.OnkSlId = onkSl.Id;
        onkSl.OnkUsls.Add(_onkUsl);
        return this;
    }

    public OnkUslBuilder WithLekPrs(params LekPr[] lekPrs)
    {
        _onkUsl.LekPrs = lekPrs is { Length: > 0 } ? new List<LekPr>(lekPrs) : null;
        return this;
    }

    public OnkUslBuilder AddLEkPr(LEkPr lEkPr)
    {
        _onkUsl.LEkPrs.Add(lEkPr);
        lEkPr.OnkUsl = _onkUsl;
        lEkPr.OnkUslId = _onkUsl.Id;
        return this;
    }

    public OnkUslBuilder BuildSelf(Action<OnkUsl> setup)
    {
        setup(_onkUsl);
        return this;
    }

    public OnkUslBuilder AddLEkPr(LEkPrBuilder builder) => AddLEkPr(builder.Build());

    public OnkUsl Build() => _onkUsl;
}
